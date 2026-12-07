using Core.Model;
using Core.Model.Stats;
using Core.Utils;
using FixedPointy;
using UnityEngine;
using XNode;
using Zenject;

namespace Core.VSEngine.Nodes.Stats
{
	
	[CreateNodeMenu(VSNodeMenuNames.STATS_MENU+"/Get Stat Value", order = VSNodeMenuNames.IMPORTANT)]
	[NodeWidth(300)]
	public sealed class GetStatValueNode : SimpleValueNode<Fix>
	{
		[Inject] private readonly StatsSystem StatsSystem = null!;
		
		[Input(ShowBackingValue.Unconnected, ConnectionType.Override), SerializeField]
		private EntId Owner;

		[SerializeField] private StatConfig Stat;
		[SerializeField] private bool Depleted = false;
		
		public override OperationResult<object> GetValue(string portName)
		{
			OperationResult<EntId> ownerResolved = Resolve<EntId>(nameof(Owner));
			if (ownerResolved.IsFailure)
			{
				return OperationResult<object>.Failure($"Failed to resolve Owner for GetStatValueNode {name} in graph {graph.name}: {ownerResolved.Exception}");
			}


			EntId ownerID = ownerResolved.Result;
			Fix statValue = Depleted ? 
								StatsSystem.GetStatDepletedValue(ownerID, Stat)
								: StatsSystem.GetStatValue(ownerID, Stat);
			return SUCCESS_RETURN<object>(statValue);
		}
	}
}