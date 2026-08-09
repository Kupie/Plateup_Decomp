using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.Modules;
using Kitchen.NetworkSupport;
using KitchenData;
using Platforms;
using Sirenix.Utilities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200017C RID: 380
	public class MultiplayerLoadingMenu : Menu<MenuAction>
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001405E File Offset: 0x0001225E
		protected HasAvailableNetworkState CanStartHasAvailableNetwork
		{
			get
			{
				return NetworkServices.HasAvailableNetwork;
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00014065 File Offset: 0x00012265
		public MultiplayerLoadingMenu(Transform container, ModuleList module_list, Type destination_menu)
			: base(container, module_list)
		{
			this.DestinationMenu = destination_menu;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00014084 File Offset: 0x00012284
		public override void Setup(int player_id)
		{
			this.StartTime = DateTime.Now;
			foreach (INetworkService networkService in NetworkServices.Available)
			{
				networkService.ShouldConnect = true;
			}
			this.ActiveUser = InputSourceIdentifier.Default.GetPlatformUser(player_id);
			if (!Session.NetworkedPlayState.IsNetworked())
			{
				this.UpdateUserList();
				Platform.Current.CanUseMultiplayer(this.Users, true);
			}
			this.HasFailed = false;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0001411C File Offset: 0x0001231C
		public override void Update()
		{
			base.Update();
			if (this.IsDrawn)
			{
				this.UpdateLoadingScreen(false);
				return;
			}
			if (DateTime.Now - this.StartTime > TimeSpan.FromMilliseconds(100.0))
			{
				this.IsDrawn = true;
				this.DrawLoadingScreen();
				return;
			}
			this.UpdateLoadingScreen(true);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00014179 File Offset: 0x00012379
		protected void UpdateUserList()
		{
			this.Users.Clear();
			this.Users.AddRange(Players.Main.LocalUsers);
			this.Users.Add(this.ActiveUser);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x000141AD File Offset: 0x000123AD
		protected void DrawLoadingScreen()
		{
			this.ModuleList.Clear();
			this.LoadingScreenLabel = this.AddInfoText(GameData.Main.GlobalLocalisation["MENU_CONNECTING"]);
			this.LoadingScreenSpinner = this.AddSpinner();
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000141E8 File Offset: 0x000123E8
		protected void UpdateLoadingScreen(bool only_react_on_success = false)
		{
			this.UpdateUserList();
			Platform.MultiplayerAccessResult multiplayerAccessResult = Platform.Current.CanUseMultiplayer(this.Users, false);
			if (Session.NetworkedPlayState.IsNetworked())
			{
				multiplayerAccessResult = Platform.MultiplayerAccessResult.Success;
			}
			if (multiplayerAccessResult == Platform.MultiplayerAccessResult.Checking)
			{
				return;
			}
			if (multiplayerAccessResult != Platform.MultiplayerAccessResult.Success)
			{
				if (!only_react_on_success)
				{
					this.HasFailed = true;
					if (multiplayerAccessResult == Platform.MultiplayerAccessResult.PromptedError)
					{
						base.RequestPreviousMenu();
						return;
					}
					base.RequestErrorDisplay(GameData.Main.GlobalLocalisation["MULTIPLAYER_GENERIC_ERROR"]);
				}
				return;
			}
			if (this.CanStartHasAvailableNetwork == HasAvailableNetworkState.NoNetworkServicesAvailable)
			{
				if (!only_react_on_success)
				{
					this.HasFailed = true;
					base.RequestErrorDisplay(GameData.Main.GlobalLocalisation["MULTIPLAYER_GENERIC_ERROR"]);
				}
				return;
			}
			if (this.CanStartHasAvailableNetwork != HasAvailableNetworkState.Success)
			{
				return;
			}
			base.RequestSubMenu(this.DestinationMenu, false, true);
		}

		// Token: 0x04000419 RID: 1049
		public Type DestinationMenu;

		// Token: 0x0400041A RID: 1050
		protected bool IsDrawn;

		// Token: 0x0400041B RID: 1051
		protected LabelElement LoadingScreenLabel;

		// Token: 0x0400041C RID: 1052
		protected SpinnerElement LoadingScreenSpinner;

		// Token: 0x0400041D RID: 1053
		private bool HasFailed;

		// Token: 0x0400041E RID: 1054
		protected DateTime StartTime;

		// Token: 0x0400041F RID: 1055
		public PlatformUser ActiveUser;

		// Token: 0x04000420 RID: 1056
		public HashSet<PlatformUser> Users = new HashSet<PlatformUser>();
	}
}
