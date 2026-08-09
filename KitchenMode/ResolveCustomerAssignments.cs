using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200044E RID: 1102
	[UpdateInGroup(typeof(CustomerAssignmentGroup), OrderLast = true)]
	public class ResolveCustomerAssignments : GameSystemBase
	{
		// Token: 0x06000C2A RID: 3114 RVA: 0x00032B44 File Offset: 0x00030D44
		protected override void Initialise()
		{
			base.Initialise();
			this.Groups = base.GetEntityQuery(new ComponentType[] { typeof(CWaitingGroup) });
			this.HostStands = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CApplianceHostStand),
				typeof(CPathable)
			});
			this.Locations = base.GetEntityQuery(new ComponentType[] { typeof(CAvailableAssignment) });
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x00032BE5 File Offset: 0x00030DE5
		public override void PostInitialisation()
		{
			base.PostInitialisation();
			this.GroupSystemCache = new SystemReferenceCache<IWaitingGroupSystem>(base.World);
			this.AssignmentSystemCache = new SystemReferenceCache<IAssignmentSystem>(base.World);
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00032C10 File Offset: 0x00030E10
		protected override void OnUpdate()
		{
			using (NativeArray<CAvailableAssignment> nativeArray = this.Locations.ToComponentDataArray<CAvailableAssignment>(Allocator.Temp))
			{
				using (NativeArray<CWaitingGroup> nativeArray2 = this.Groups.ToComponentDataArray<CWaitingGroup>(Allocator.Temp))
				{
					nativeArray2.Sort(default(GroupComparer));
					nativeArray.Sort(default(LocationComparer));
					EntityContext entityContext = new EntityContext(base.EntityManager);
					bool flag = !this.HostStands.IsEmpty;
					bool flag2 = false;
					foreach (bool flag3 in this._TrueFalse)
					{
						foreach (CWaitingGroup cwaitingGroup in nativeArray2)
						{
							if (flag2)
							{
								break;
							}
							foreach (CAvailableAssignment cavailableAssignment in nativeArray)
							{
								if ((!flag || cavailableAssignment.State != GroupState.FullTable || cwaitingGroup.IsUrgent || !(cwaitingGroup.ForceLocation == default(Entity))) && (!flag3 || (cavailableAssignment.PrioritiseExactSize && cwaitingGroup.MemberCount == cavailableAssignment.MaxCapacity)) && cavailableAssignment.CanFit(cwaitingGroup) && cwaitingGroup.WillMoveTo(cavailableAssignment))
								{
									this.MakeAssignment(cavailableAssignment, cwaitingGroup, entityContext);
									flag2 = true;
									break;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x00032E24 File Offset: 0x00031024
		protected void MakeAssignment(CAvailableAssignment assignment, CWaitingGroup group, EntityContext ctx)
		{
			if (group.State == GroupState.Queue)
			{
				Entity entity = ctx.CreateEntity();
				ctx.Set<UpdateQueuePatience.CQueuePatienceBoost>(entity, new UpdateQueuePatience.CQueuePatienceBoost
				{
					Seconds = base.Data.Difficulty.QueuePatienceBoost
				});
			}
			IAssignmentSystem assignmentSystem;
			if (!this.AssignmentSystemCache.Get(assignment.System, out assignmentSystem))
			{
				return;
			}
			IWaitingGroupSystem waitingGroupSystem;
			if (!this.GroupSystemCache.Get(group.System, out waitingGroupSystem))
			{
				return;
			}
			if (base.Has<CQueuePosition>(group))
			{
				ctx.Remove<CQueuePosition>(group);
			}
			if (base.Has<CGroupAtWaitingTable>(group))
			{
				ctx.Remove<CGroupAtWaitingTable>(group);
			}
			if (base.Has<CGroupWaitingForTable>(group))
			{
				ctx.Remove<CGroupWaitingForTable>(group);
			}
			CAssignedTable cassignedTable;
			if (base.Require<CAssignedTable>(group, out cassignedTable))
			{
				ctx.Remove<COccupiedByGroup>(cassignedTable);
				ctx.Remove<CAssignedTable>(group);
			}
			CAssignedStand cassignedStand;
			if (base.Require<CAssignedStand>(group, out cassignedStand))
			{
				ctx.Remove<COccupiedByGroup>(cassignedStand);
				ctx.Remove<CAssignedStand>(group);
			}
			CAssignedMenu cassignedMenu;
			if (base.Require<CAssignedMenu>(group, out cassignedMenu))
			{
				ctx.Destroy(cassignedMenu);
				ctx.Remove<CAssignedMenu>(group);
			}
			if (assignment.State == GroupState.FullTable)
			{
				ctx.Remove<CGroupQueue>(group);
			}
			waitingGroupSystem.Accept(assignment, group, ctx);
			assignmentSystem.Accept(assignment, group, ctx);
			ctx.Add<CGroupStateChanged>(group);
			ctx.Add<CUpdateGroupInstruction>(group);
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B7B RID: 2939
		private EntityQuery Locations;

		// Token: 0x04000B7C RID: 2940
		private EntityQuery Groups;

		// Token: 0x04000B7D RID: 2941
		private EntityQuery HostStands;

		// Token: 0x04000B7E RID: 2942
		private SystemReferenceCache<IWaitingGroupSystem> GroupSystemCache;

		// Token: 0x04000B7F RID: 2943
		private SystemReferenceCache<IAssignmentSystem> AssignmentSystemCache;

		// Token: 0x04000B80 RID: 2944
		private readonly List<bool> _TrueFalse = new List<bool> { true, false };
	}
}
