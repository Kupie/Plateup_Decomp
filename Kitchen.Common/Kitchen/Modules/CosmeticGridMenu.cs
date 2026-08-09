using System;
using System.Collections.Generic;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000630 RID: 1584
	public class CosmeticGridMenu : GridMenu<PlayerCosmetic>
	{
		// Token: 0x06001398 RID: 5016 RVA: 0x0005016A File Offset: 0x0004E36A
		public CosmeticGridMenu(List<PlayerCosmetic> cosmetics, Transform container, int player, bool has_back)
			: base(cosmetics, container, player, has_back)
		{
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x00050177 File Offset: 0x0004E377
		protected override void SetupElement(PlayerCosmetic item, GridMenuElement element)
		{
			element.Set(item);
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x00050180 File Offset: 0x0004E380
		protected override void OnSelect(PlayerCosmetic cosmetic)
		{
			if (this.Player != 0 && cosmetic != null)
			{
				ProfileAccessor.SetCosmetic(this.Player, cosmetic);
			}
		}
	}
}
