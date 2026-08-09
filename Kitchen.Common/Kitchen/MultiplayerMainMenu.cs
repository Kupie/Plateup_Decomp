using System;
using Kitchen.Modules;
using Kitchen.NetworkSupport;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200014A RID: 330
	public class MultiplayerMainMenu : BaseGameplayLaunchMenu
	{
		// Token: 0x060003C1 RID: 961 RVA: 0x00010086 File Offset: 0x0000E286
		public MultiplayerMainMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00002676 File Offset: 0x00000876
		protected override bool ShowCopyJoinCode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00010090 File Offset: 0x0000E290
		public override void Setup(int player_id)
		{
			base.Setup(player_id);
			base.SetupProfileOption();
			if (!PlatformSettings.UseAdvancedProfilesMode && !PlatformSettings.AllowNonInviteOnlyGames && !base.ShowJoinViaCode)
			{
				NetworkHelpers.CurrentNetworkPermissions = NetworkPermissions.Open;
				base.AutoStart(player_id, true);
				return;
			}
			NetworkHelpers.CurrentNetworkPermissions = NetworkPermissions.Private;
			if (PlatformSettings.UseAdvancedProfilesMode)
			{
				base.AddProfileSelector();
			}
			if (PlatformSettings.AllowNonInviteOnlyGames)
			{
				base.DrawNetworkPermissions(-1);
			}
			if (PlatformSettings.AllowJoinCodes)
			{
				base.DrawJoinCodeUI();
			}
			this.DrawHostUI();
			this.AddActionButton(base.Localisation["MAIN_MENU_BACK"], MainMenuAction.Back, ElementStyle.MainMenuBack);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00010121 File Offset: 0x0000E321
		private void DrawProfileUI()
		{
			base.AddProfileSelector();
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00010129 File Offset: 0x0000E329
		private void DrawHostUI()
		{
			base.DrawStartButton(MainMenuAction.StartMultiplayer);
		}
	}
}
