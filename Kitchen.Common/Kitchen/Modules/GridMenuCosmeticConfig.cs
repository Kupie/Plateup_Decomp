using System;
using System.Collections.Generic;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000627 RID: 1575
	[CreateAssetMenu(fileName = "GridMenuCosmeticConfig", menuName = "Kitchen/GridMenu/Cosmetic")]
	public class GridMenuCosmeticConfig : GridMenuConfig
	{
		// Token: 0x06001385 RID: 4997 RVA: 0x0004FFFC File Offset: 0x0004E1FC
		public override GridMenu Instantiate(Transform container, int player, bool has_back)
		{
			return new CosmeticGridMenu(this.Cosmetics, container, player, has_back);
		}

		// Token: 0x04001075 RID: 4213
		public List<PlayerCosmetic> Cosmetics;

		// Token: 0x04001076 RID: 4214
		public int DLC;
	}
}
