using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000680 RID: 1664
	public struct SGlobalStatusList : IComponentData
	{
		// Token: 0x060012FB RID: 4859 RVA: 0x00051CD2 File Offset: 0x0004FED2
		public bool Has(RestaurantStatus status)
		{
			return this.StatusList.Contains((int)status);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x00051CE0 File Offset: 0x0004FEE0
		public void Add(RestaurantStatus status)
		{
			if (this.Has(status))
			{
				return;
			}
			this.StatusList.Add((int)status);
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x00051CF8 File Offset: 0x0004FEF8
		public void Remove(RestaurantStatus status)
		{
			this.StatusList.Remove((int)status);
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00051D08 File Offset: 0x0004FF08
		public SGlobalStatusList(SGlobalStatus old_status)
		{
			this.Theme = old_status.Theme;
			this.StatusList = default(DataObjectList);
			for (int i = 0; i < 32; i++)
			{
				if (((1 << i) & (int)old_status.Status) != 0)
				{
					this.StatusList.Add(1 << i);
				}
			}
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x00051D5A File Offset: 0x0004FF5A
		public override int GetHashCode()
		{
			return (int)((this.Theme * (DecorationType)397) ^ (DecorationType)this.StatusList.GetHashCode());
		}

		// Token: 0x040012B9 RID: 4793
		public DataObjectList StatusList;

		// Token: 0x040012BA RID: 4794
		public DecorationType Theme;
	}
}
