using Core.Model;
using Core.Model.Stats;
using Core.Utils;
using FixedPointy;
using UnityEngine;
using Zenject;

namespace Core.VSEngine.Nodes.Stats
{
	[CreateNodeMenu(VSNodeMenuNames.STATS_MENU+"/Set Stat Value", order = VSNodeMenuNames.IMPORTANT)]
	public sealed class SetStatValueNode : BaseStatNode
	{
		
		[SerializeField] private bool SetDepletedValue = false;
		
		[Input(ShowBackingValue.Never, ConnectionType.Override), SerializeField]
		private Fix NewValue;
		
		protected override void Action()
		{
			OperationResult<EntId> ownerResolved = Resolve<EntId>(nameof(Owner));
			if (ownerResolved.IsFailure)
			{
				Debug.LogError($"Failed to resolve Owner for SetStatValueNode({name}) in graph {graph.name}: {ownerResolved.Exception}");
				return;
			}

			EntId ownerID = ownerResolved.Result;

			if(SetDepletedValue)
				StatsSystem.SetDepletedValue(ownerID, Stat, NewValue);
			else
				StatsSystem.SetBaseValue(ownerID, Stat, NewValue);
		}
		
		public override OperationResult<object> GetValue(string portName)
		{
			return	INVALID_EXECUTION<object>($"SetStatValueNode {name} in graph {graph.name} does not have any output ports.");
		}
	}

	[NodeTint(VSNodeMenuNames.STAT_NODES_TINT)]
	public abstract class BaseStatNode : BasicFlowNode 
	{
		[Input(ShowBackingValue.Never, ConnectionType.Override, TypeConstraint.Strict), SerializeField]
		protected EntId Owner;
		
		[Input(ShowBackingValue.Never, ConnectionType.Override, TypeConstraint.Strict), SerializeField]
		protected StatConfig Stat;
		
		[Inject] protected readonly StatsSystem StatsSystem = null!;
		
	}
}