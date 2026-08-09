using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000631 RID: 1585
	public class GenericGridMenu : GridMenu<IGridItem>
	{
		// Token: 0x0600139B RID: 5019 RVA: 0x0005019F File Offset: 0x0004E39F
		public GenericGridMenu(List<IGridItem> cosmetics, Transform container, int player, bool has_back)
			: base(cosmetics, container, player, has_back)
		{
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x000501AC File Offset: 0x0004E3AC
		protected override void SetupElement(IGridItem item, GridMenuElement element)
		{
			element.Set(item);
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x000501B8 File Offset: 0x0004E3B8
		protected override void OnSelect(IGridItem item)
		{
			if (item is GridItemNavigation)
			{
				GridItemNavigation gridItemNavigation = (GridItemNavigation)item;
				if (gridItemNavigation.Config != null)
				{
					base.RequestNewMenu(gridItemNavigation.Config);
					return;
				}
			}
			else if (item is GridItemCosmetic)
			{
				GridItemCosmetic gridItemCosmetic = (GridItemCosmetic)item;
				if (this.Player != 0 && gridItemCosmetic.Cosmetic != null)
				{
					ProfileAccessor.SetCosmetic(this.Player, gridItemCosmetic.Cosmetic);
					return;
				}
			}
			else if (item is GridItemDish)
			{
				GridItemDish gridItemDish = (GridItemDish)item;
				base.Request(gridItemDish.Dish);
			}
		}
	}
}
