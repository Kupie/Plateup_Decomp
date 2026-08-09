using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000B1 RID: 177
	[CreateAssetMenu(fileName = "Shop", menuName = "Kitchen/Shop Profile")]
	public class Shop : GameDataObject
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x00009210 File Offset: 0x00007410
		protected override void InitialiseDefaults()
		{
			this.Stock = new List<Appliance>();
			this.Decors = new List<Decor>();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00009228 File Offset: 0x00007428
		public override void SetupForGame()
		{
			if (this.Stock == null)
			{
				this.Stock = new List<Appliance>();
			}
			if (this.Decors == null)
			{
				this.Decors = new List<Decor>();
			}
		}

		// Token: 0x0400038F RID: 911
		public List<Appliance> Stock;

		// Token: 0x04000390 RID: 912
		public List<Decor> Decors;

		// Token: 0x04000391 RID: 913
		public ShopType Type;

		// Token: 0x04000392 RID: 914
		public int ItemsForSaleCount = 3;

		// Token: 0x04000393 RID: 915
		public int WallpapersForSaleCount = 6;
	}
}
