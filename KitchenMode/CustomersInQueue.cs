using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000452 RID: 1106
	public class CustomersInQueue : WaitingGroupSystem
	{
		// Token: 0x06000C38 RID: 3128 RVA: 0x00033834 File Offset: 0x00031A34
		protected override void Initialise()
		{
			base.Initialise();
			this.QueueGroupsQuery = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CCustomerGroup),
				typeof(CGroupPhaseQueue),
				typeof(CPatience),
				typeof(CQueuePosition)
			}).None(new ComponentType[] { typeof(CAssignedMenu) }) });
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x000338EC File Offset: 0x00031AEC
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.QueueGroupsQuery.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					DynamicBuffer<CGroupMember> dynamicBuffer;
					CQueuePosition cqueuePosition;
					if (base.RequireBuffer<CGroupMember>(entity, out dynamicBuffer) && base.Require<CQueuePosition>(entity, out cqueuePosition))
					{
						bool flag = false;
						if (base.Has<SQueueMarker>())
						{
							CPatience cpatience;
							flag = base.Require<CPatience>(this._SingletonEntityQuery_SQueueMarker_6.GetSingletonEntity(), out cpatience) && cpatience.StartTime != 0f && cpatience.RemainingTime < 0.1f;
						}
						base.NewGroup(new CWaitingGroup
						{
							Group = entity,
							MemberCount = dynamicBuffer.Length,
							State = GroupState.Queue,
							IsUrgent = flag,
							PatienceRemaining = (float)cqueuePosition.QueuePosition
						});
					}
				}
			}
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x00033A90 File Offset: 0x00031C90
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SQueueMarker_6 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SQueueMarker>() });
		}

		// Token: 0x04000B89 RID: 2953
		private EntityQuery QueueGroupsQuery;

		// Token: 0x04000B8A RID: 2954
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SQueueMarker_6;
	}
}
