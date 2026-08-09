using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200025B RID: 603
	[UpdateInGroup(typeof(CustomerSchedulingGroup))]
	[UpdateAfter(typeof(CreateCustomerSchedule))]
	public class SplitCustomerGroups : RestaurantSystem
	{
		// Token: 0x06000735 RID: 1845 RVA: 0x0002386A File Offset: 0x00021A6A
		protected override void Initialise()
		{
			base.Initialise();
			this.ScheduledCustomers = base.GetEntityQuery(new ComponentType[] { typeof(CScheduledCustomer) });
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0002389C File Offset: 0x00021A9C
		protected override void OnUpdate()
		{
			if (!base.Has<SRequireSchedulingUpdate>())
			{
				return;
			}
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickSoloDining))
			{
				return;
			}
			using (NativeArray<Entity> nativeArray = this.ScheduledCustomers.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					CScheduledCustomer cscheduledCustomer;
					if (base.Require<CScheduledCustomer>(entity, out cscheduledCustomer) && cscheduledCustomer.GroupSize != 1)
					{
						int groupSize = cscheduledCustomer.GroupSize;
						cscheduledCustomer.GroupSize = 1;
						for (int i = 0; i < groupSize; i++)
						{
							Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CScheduledCustomer) });
							base.EntityManager.AddComponentData<CScheduledCustomer>(entity2, cscheduledCustomer);
							CCustomerType ccustomerType;
							if (base.Require<CCustomerType>(entity, out ccustomerType))
							{
								base.EntityManager.AddComponentData<CCustomerType>(entity2, ccustomerType);
							}
							CExtraScheduledCustomer cextraScheduledCustomer;
							if (base.Require<CExtraScheduledCustomer>(entity, out cextraScheduledCustomer))
							{
								base.EntityManager.AddComponentData<CExtraScheduledCustomer>(entity2, cextraScheduledCustomer);
							}
						}
						base.EntityManager.DestroyEntity(entity);
					}
				}
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040005C5 RID: 1477
		private EntityQuery ScheduledCustomers;
	}
}
