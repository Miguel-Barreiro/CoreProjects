#nullable enable

using System.Collections.Generic;
using System.Text;
using Core.Model;
using Core.Model.Stats;
using Core.Utils;
using FixedPointy;
using UnityEngine;
using XNode;
using Zenject;

namespace Core.VSEngine.Nodes.TestNodes
{
    /// <summary>
    /// Debug node: logs an entity's class (concrete C# type), its tags and the values of the configured main stats.
    /// </summary>
    [Node.CreateNodeMenu(VSNodeMenuNames.TEST_MENU + "/Debug Entity", order = VSNodeMenuNames.IMPORTANT)]
    [Node.NodeTint(VSNodeMenuNames.DEBUG_NODES_TINT)]
    [Node.NodeWidth(300)]
    public sealed class DebugEntityNode : BasicFlowNode
    {
        [Inject] private readonly EntitiesContainer EntitiesContainer = null!;
        [Inject] private readonly StatsSystem StatsSystem = null!;

        [SerializeField]
        private bool Pause = false;

        [SerializeField]
        [TextArea(2, 10)]
        private string Header = "";

        [Node.Input(Node.ShowBackingValue.Never, Node.ConnectionType.Override, Node.TypeConstraint.Strict), SerializeField]
        private EntId Target;

        [SerializeField, Tooltip("Stats to print for the entity (current value / depleted value).")]
        private List<StatConfig> MainStats = new();

        [SerializeField]
        private bool PrintTags = true;

        public override OperationResult<object> GetValue(string portName)
        {
            return OperationResult<object>.Failure($"{name} [{GetType().Name}] in {graph.name} should not have any value output ports");
        }

        protected override void Action()
        {
            
#if UNITY_EDITOR
            if (Pause)
            {
                Debug.Log("PAUSE");
                Debug.DebugBreak();
            }
#endif

            OperationResult<EntId> entityResolved = Resolve<EntId>(nameof(Target));
            if (entityResolved.IsFailure)
            {
                Debug.Log($"VS {name}: [{Header}]: entity could not be resolved in graph {graph.name}: {entityResolved.Exception}");
                return;
            }

            EntId entId = entityResolved.Result;
            Debug.Log(BuildReport(entId));
        }

        private string BuildReport(EntId entId)
        {
            StringBuilder sb = new();
            sb.Append($"VS {name}: [{Header}] {entId}");

            if (!entId.IsValid())
                return sb.Append(" — invalid entity").ToString();

            Entity? entity = EntitiesContainer.GetEntity(entId);
            sb.Append(entity == null
                ? " class: <not found in EntitiesContainer>"
                : $" class: {entity.GetType().Name}");

            if (PrintTags && entity != null)
                sb.Append($" tags: 0x{EntitiesContainer.GetTags(entId):X}");

            foreach (StatConfig stat in MainStats)
            {
                if (stat == null)
                    continue;

                Fix value = StatsSystem.GetStatValue(entId, stat);
                Fix depleted = StatsSystem.GetStatDepletedValue(entId, stat);
                sb.Append($"\n  {stat.name}: {depleted} / {value}");
            }

            return sb.ToString();
        }
    }
}
