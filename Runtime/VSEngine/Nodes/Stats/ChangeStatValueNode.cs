using Core.Model;
using Core.Utils;
using FixedPointy;
using UnityEngine;

namespace Core.VSEngine.Nodes.Stats
{
	[CreateNodeMenu(VSNodeMenuNames.STATS_MENU+"/Change Stat Value", order = VSNodeMenuNames.IMPORTANT)]
	public class ChangeStatValueNode : BaseStatNode
	{
		[SerializeField] private bool SetDepletedValue = false;
		
		[Input(ShowBackingValue.Never, ConnectionType.Override), SerializeField]
		private Fix DeltaValue;

		
		[Output(typeConstraint = TypeConstraint.Strict, connectionType = ConnectionType.Override, backingValue = ShowBackingValue.Never), SerializeField]
		private Fix NewValue;
		
		protected override void Action()
		{
			OperationResult<EntId> ownerResolved = Resolve<EntId>(nameof(Owner));
			if (ownerResolved.IsFailure)
			{
				Debug.LogError($"Failed to resolve Owner for ChangeStatValueNode({name}) in graph {graph.name}: {ownerResolved.Exception}");
				return;
			}
			EntId ownerID = ownerResolved.Result;
			
			OperationResult<Fix> delta = Resolve<Fix>(nameof(DeltaValue));
			if(delta.IsFailure)
			{
				Debug.LogError($"Failed to resolve DeltaValue for ChangeStatValueNode {name} in graph {graph.name}: {delta.Exception}");
				return;
			}

			if(SetDepletedValue)
				StatsSystem.ChangeDepletedValue(ownerID, Stat, delta.Result);
			else
			{
				Fix statValue = StatsSystem.GetStatValue(ownerID, Stat);
				StatsSystem.SetBaseValue(ownerID, Stat, statValue + delta.Result);
			}

		}
		public override OperationResult<object> GetValue(string portName)
		{
			OperationResult<EntId> ownerResolved = Resolve<EntId>(nameof(Owner));
			if (ownerResolved.IsFailure)
			{
				return INVALID_EXECUTION_MESSAGE<object>($"Failed to resolve {nameof(Owner)} for ChangeStatValueNode({name})");
			}
			EntId ownerID = ownerResolved.Result;
			
			if (SetDepletedValue)
			{
				return SUCCESS_RETURN<object>(StatsSystem.GetStatDepletedValue(ownerID, Stat));
			} else
			{
				return SUCCESS_RETURN<object>(StatsSystem.GetStatValue(ownerID, Stat));
			}
		}
	}
}