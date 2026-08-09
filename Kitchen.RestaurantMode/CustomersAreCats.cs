using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000244 RID: 580
	[UpdateInGroup(typeof(CustomerSchedulingGroup))]
	[UpdateAfter(typeof(CreateCustomerSchedule))]
	public class CustomersAreCats : RestaurantSystem
	{
		// Token: 0x060006F8 RID: 1784 RVA: 0x000227D4 File Offset: 0x000209D4
		protected override void Initialise()
		{
			base.Initialise();
			this.ScheduledCustomers = base.GetEntityQuery(new ComponentType[] { typeof(CScheduledCustomer) });
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00022804 File Offset: 0x00020A04
		protected override void OnUpdate()
		{
			if (!base.Has<SRequireSchedulingUpdate>())
			{
				return;
			}
			if (!base.HasStatus(RestaurantStatus.HalloweenTreatCustomersAreCats))
			{
				return;
			}
			using (NativeArray<Entity> nativeArray = this.ScheduledCustomers.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					CScheduledCustomer cscheduledCustomer;
					if (base.Require<CScheduledCustomer>(entity, out cscheduledCustomer) && !cscheduledCustomer.IsCat)
					{
						cscheduledCustomer.IsCat = true;
						base.Set<CScheduledCustomer>(entity, cscheduledCustomer);
					}
				}
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400058A RID: 1418
		private EntityQuery ScheduledCustomers;
	}
}
