using System;
using Kitchen.Modules;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200014E RID: 334
	public class StartMainMenu : MainMenuSubmenu
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x0000F0F8 File Offset: 0x0000D2F8
		public StartMainMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00002676 File Offset: 0x00000876
		public override bool RequiresBackingPanel
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x000104B4 File Offset: 0x0000E6B4
		public override void Setup(int player_id)
		{
			ProfileStore.Main.Load();
			this.AddSubmenuButton(base.Localisation["MAIN_MENU_OFFLINE_PLAY"], typeof(SingleplayerMainMenu), false);
			this.AddSubmenuButton(base.Localisation["MAIN_MENU_ONLINE_PLAY"], typeof(MultiplayerLoadingMenu), false).SetSelectable(!PlatformSettings.IsDemoMode, false);
			this.AddSubmenuButton(base.Localisation["MAIN_MENU_OPTIONS"], typeof(OptionsMenu<MenuAction>), false);
			if (PlatformSettings.SupportsExternalLinks)
			{
				this.New<SpacerElement>(true);
				this.AddActionButton(base.Localisation["MAIN_MENU_WIKI"], MainMenuAction.Wiki);
				this.AddActionButton(base.Localisation["MAIN_MENU_DISCORD"], MainMenuAction.Discord);
			}
			if (PlatformSettings.AllowQuit)
			{
				this.New<SpacerElement>(true);
				this.New<SpacerElement>(true);
				this.AddActionButton(base.Localisation["MAIN_MENU_QUIT"], MainMenuAction.Quit, ElementStyle.MainMenuBack);
			}
		}

		// Token: 0x04000385 RID: 901
		private const bool UseMainMenuEditorSkip = false;
	}
}
