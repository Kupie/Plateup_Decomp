using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000442 RID: 1090
	public class OpenHostStands : AssignmentSystem
	{
		// Token: 0x06000C10 RID: 3088 RVA: 0x0003232C File Offset: 0x0003052C
		protected override void Initialise()
		{
			base.Initialise();
			this.HostStandsQuery = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CApplianceHostStand),
				typeof(CHostStandQueueLocation),
				typeof(CPathable)
			}).None(new ComponentType[] { typeof(COccupiedByGroup) }) });
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x000323CC File Offset: 0x000305CC
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.HostStandsQuery.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					if (!base.HasComponent<COccupiedByGroup>(entity))
					{
						base.NewAssignment(new CAvailableAssignment
						{
							Entity = entity,
							MaxCapacity = -1,
							State = GroupState.HostStand
						});
					}
				}
			}
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0003246C File Offset: 0x0003066C
		public override void Accept(CAvailableAssignment assignment, CWaitingGroup group, EntityContext ctx)
		{
			ctx.Set<COccupiedByGroup>(assignment.Entity, new COccupiedByGroup
			{
				Group = group
			});
			ctx.Set<CAssignedStand>(group, new CAssignedStand
			{
				Stand = assignment.Entity
			});
			ctx.Add<CGroupWaitingForTable>(group);
			ctx.Set<CPatience>(group, base.GetComponent<CCustomerSettings>(group).NewPhase(PatienceReason.Seating));
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00032324 File Offset: 0x00030524
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B64 RID: 2916
		private EntityQuery HostStandsQuery;
	}
}
