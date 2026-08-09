using System;
using System.Collections.Generic;
using System.Linq;
using Platforms;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000628 RID: 1576
	[CreateAssetMenu(fileName = "GridMenuGenericConfig", menuName = "Kitchen/GridMenu/Generic")]
	public class GridMenuGenericConfig : GridMenuConfig
	{
		// Token: 0x06001387 RID: 4999 RVA: 0x0005000C File Offset: 0x0004E20C
		public override GridMenu Instantiate(Transform container, int player, bool has_back)
		{
			int dlc_id = 0;
			return new GenericGridMenu(this.Items.Where(delegate(IGridItem x)
			{
				if (x is GridItemNavigation)
				{
					GridItemNavigation gridItemNavigation = (GridItemNavigation)x;
					GridMenuCosmeticConfig gridMenuCosmeticConfig = gridItemNavigation.Config as GridMenuCosmeticConfig;
					if (gridMenuCosmeticConfig != null)
					{
						if (gridMenuCosmeticConfig.DLC == 0)
						{
							return true;
						}
						dlc_id = gridMenuCosmeticConfig.DLC;
					}
					else
					{
						GridMenuGenericConfig gridMenuGenericConfig = gridItemNavigation.Config as GridMenuGenericConfig;
						if (gridMenuGenericConfig != null)
						{
							if (gridMenuGenericConfig.DLC == 0)
							{
								return true;
							}
							dlc_id = gridMenuGenericConfig.DLC;
						}
					}
					return dlc_id == 0 || Platform.Current.HasDLC(dlc_id);
				}
				return true;
			}).ToList<IGridItem>(), container, player, has_back);
		}

		// Token: 0x04001077 RID: 4215
		public List<IGridItem> Items;

		// Token: 0x04001078 RID: 4216
		public int DLC;
	}
}
