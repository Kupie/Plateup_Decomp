using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000243 RID: 579
	[UpdateAfter(typeof(CreateCustomerSchedule))]
	[UpdateInGroup(typeof(CustomerSchedulingGroup))]
	[UpdateAfter(typeof(SplitCustomerGroups))]
	public class CustomerGroupsMaxSize : RestaurantSystem
	{
		// Token: 0x060006F4 RID: 1780 RVA: 0x000226E0 File Offset: 0x000208E0
		protected override void Initialise()
		{
			base.Initialise();
			this.ScheduledCustomers = base.GetEntityQuery(new ComponentType[] { typeof(CScheduledCustomer) });
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00022710 File Offset: 0x00020910
		protected override void OnUpdate()
		{
			if (!base.Has<SRequireSchedulingUpdate>())
			{
				return;
			}
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickMaxDiningGroups))
			{
				return;
			}
			SLargestTableSize slargestTableSize;
			if (!base.Require<SLargestTableSize>(out slargestTableSize))
			{
				return;
			}
			using (NativeArray<Entity> nativeArray = this.ScheduledCustomers.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					CScheduledCustomer cscheduledCustomer;
					if (base.Require<CScheduledCustomer>(entity, out cscheduledCustomer) && cscheduledCustomer.GroupSize != slargestTableSize.LargestTableSize)
					{
						cscheduledCustomer.GroupSize = slargestTableSize.LargestTableSize;
						base.Set<CScheduledCustomer>(entity, cscheduledCustomer);
					}
				}
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000589 RID: 1417
		private EntityQuery ScheduledCustomers;
	}
}
