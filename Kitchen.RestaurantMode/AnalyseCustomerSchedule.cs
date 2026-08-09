using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000005 RID: 5
	public class AnalyseCustomerSchedule : RestaurantSystem
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020AF File Offset: 0x000002AF
		protected override void Initialise()
		{
			base.Initialise();
			this.ScheduledCustomers = base.GetEntityQuery(new ComponentType[] { typeof(CScheduledCustomer) });
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020E0 File Offset: 0x000002E0
		protected override void OnUpdate()
		{
			SScheduleAnalysis sscheduleAnalysis = default(SScheduleAnalysis);
			using (NativeArray<Entity> nativeArray = this.ScheduledCustomers.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<CScheduledCustomer> nativeArray2 = this.ScheduledCustomers.ToComponentDataArray<CScheduledCustomer>(Allocator.Temp))
				{
					sscheduleAnalysis.MinGroupSize = 999;
					for (int i = 0; i < nativeArray2.Length; i++)
					{
						Entity entity = nativeArray[i];
						CScheduledCustomer cscheduledCustomer = nativeArray2[i];
						sscheduleAnalysis.MinGroupSize = Mathf.Min(sscheduleAnalysis.MinGroupSize, cscheduledCustomer.GroupSize);
						sscheduleAnalysis.MaxGroupSize = Mathf.Max(sscheduleAnalysis.MaxGroupSize, cscheduledCustomer.GroupSize);
						sscheduleAnalysis.TotalGroups++;
						sscheduleAnalysis.TotalExtraGroups += (base.Has<CExtraScheduledCustomer>(entity) ? 1 : 0);
					}
					base.Set<SScheduleAnalysis>(sscheduleAnalysis);
				}
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000007 RID: 7
		private EntityQuery ScheduledCustomers;
	}
}
