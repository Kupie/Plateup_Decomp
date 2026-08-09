using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000277 RID: 631
	public class DetermineMaxTableSize : RestaurantSystem
	{
		// Token: 0x06000787 RID: 1927 RVA: 0x00025666 File Offset: 0x00023866
		protected override void Initialise()
		{
			base.Initialise();
			this.TableSets = base.GetEntityQuery(new ComponentType[] { typeof(CTableSet) });
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00025698 File Offset: 0x00023898
		protected override void OnUpdate()
		{
			NativeArray<CTableSet> nativeArray = this.TableSets.ToComponentDataArray<CTableSet>(Allocator.Temp);
			int num = 0;
			foreach (CTableSet ctableSet in nativeArray)
			{
				if (!ctableSet.IsWaitingTable && ctableSet.ChairCount > num)
				{
					num = ctableSet.ChairCount;
				}
			}
			this._SingletonEntityQuery_SLargestTableSize_62.SetSingleton<SLargestTableSize>(new SLargestTableSize
			{
				LargestTableSize = num
			});
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00025770 File Offset: 0x00023970
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SLargestTableSize_62 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SLargestTableSize>() });
		}

		// Token: 0x04000635 RID: 1589
		private EntityQuery TableSets;

		// Token: 0x04000636 RID: 1590
		private EntityQuery _SingletonEntityQuery_SLargestTableSize_62;
	}
}
