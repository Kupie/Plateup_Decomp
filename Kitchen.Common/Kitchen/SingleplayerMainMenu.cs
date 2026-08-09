using System;
using Kitchen.Modules;
using Kitchen.NetworkSupport;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200014B RID: 331
	public class SingleplayerMainMenu : BaseGameplayLaunchMenu
	{
		// Token: 0x060003C6 RID: 966 RVA: 0x00010086 File Offset: 0x0000E286
		public SingleplayerMainMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00010138 File Offset: 0x0000E338
		public override void Setup(int player_id)
		{
			base.Setup(player_id);
			base.SetupProfileOption();
			NetworkHelpers.CurrentNetworkPermissions = NetworkPermissions.Private;
			if (PlatformSettings.UseAdvancedProfilesMode)
			{
				base.AddProfileSelector();
				base.DrawStartButton(MainMenuAction.StartSingleplayer);
				this.New<SpacerElement>(true);
				this.New<SpacerElement>(true);
				this.AddActionButton(base.Localisation["MAIN_MENU_BACK"], MainMenuAction.Back, ElementStyle.MainMenuBack);
				return;
			}
			base.AutoStart(player_id, false);
		}
	}
}
