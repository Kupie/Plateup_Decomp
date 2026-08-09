using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200062E RID: 1582
	[CreateAssetMenu(fileName = "Navigation Menu", menuName = "Kitchen/GridMenu/Navigation")]
	public class GridMenuNavigationConfig : GridMenuConfig
	{
		// Token: 0x06001394 RID: 5012 RVA: 0x00050142 File Offset: 0x0004E342
		public override GridMenu Instantiate(Transform container, int player, bool has_back)
		{
			return new NavigationGridMenu(this.Links, container, player, has_back);
		}

		// Token: 0x0400107D RID: 4221
		public List<GridMenuConfig> Links;
	}
}
