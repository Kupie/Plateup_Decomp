using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000451 RID: 1105
	public class CustomersAtWaitingTables : WaitingGroupSystem
	{
		// Token: 0x06000C34 RID: 3124 RVA: 0x00033678 File Offset: 0x00031878
		protected override void Initialise()
		{
			base.Initialise();
			this.QueueGroupsQuery = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CCustomerGroup),
				typeof(CGroupPhaseQueue),
				typeof(CPatience)
			}).Any(new ComponentType[]
			{
				typeof(CGroupGoingToTable),
				typeof(CGroupAtWaitingTable)
			}).None(new ComponentType[] { typeof(CAssignedMenu) }) });
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00033750 File Offset: 0x00031950
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.QueueGroupsQuery.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					CPatience cpatience;
					DynamicBuffer<CGroupMember> dynamicBuffer;
					if (base.Require<CPatience>(entity, out cpatience) && base.RequireBuffer<CGroupMember>(entity, out dynamicBuffer))
					{
						base.NewGroup(new CWaitingGroup
						{
							Group = entity,
							MemberCount = dynamicBuffer.Length,
							State = GroupState.WaitingTable,
							IsUrgent = (cpatience.RemainingTime < 0.1f),
							PatienceRemaining = cpatience.RemainingTime
						});
					}
				}
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0003382C File Offset: 0x00031A2C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B88 RID: 2952
		private EntityQuery QueueGroupsQuery;
	}
}
