using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200063A RID: 1594
	public class NavigationGridMenu : GridMenu<GridMenuConfig>
	{
		// Token: 0x060013CB RID: 5067 RVA: 0x00050A6F File Offset: 0x0004EC6F
		public NavigationGridMenu(List<GridMenuConfig> items, Transform container, int player, bool has_back)
			: base(items, container, player, has_back)
		{
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00050A7C File Offset: 0x0004EC7C
		protected override void SetupElement(GridMenuConfig item, GridMenuElement element)
		{
			element.Set(item.Icon);
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00050A8A File Offset: 0x0004EC8A
		protected override void OnSelect(GridMenuConfig item)
		{
			base.RequestNewMenu(item);
		}
	}
}
