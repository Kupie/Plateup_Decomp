using System;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200013C RID: 316
	public class CreditsMainMenu : MainMenuSubmenu
	{
		// Token: 0x06000385 RID: 901 RVA: 0x0000F0F8 File Offset: 0x0000D2F8
		public CreditsMainMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00002676 File Offset: 0x00000876
		public override bool RequiresBackingPanel
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000F102 File Offset: 0x0000D302
		public override void Setup(int player_id)
		{
			this.New<CreditsElement>(true);
			this.AddActionButton(base.Localisation["MAIN_MENU_BACK"], MainMenuAction.Back, ElementStyle.MainMenuBack);
		}
	}
}
