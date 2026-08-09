using System;
using System.Collections.Generic;
using System.Linq;
using Controllers;
using Kitchen.Modules;
using Kitchen.NetworkSupport;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000166 RID: 358
	public class MultiplayerMenu : BaseGameplayLaunchMenu
	{
		// Token: 0x06000461 RID: 1121 RVA: 0x00010086 File Offset: 0x0000E286
		public MultiplayerMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00011F79 File Offset: 0x00010179
		public override void TearDown()
		{
			this.ModuleList.Clear();
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00011F86 File Offset: 0x00010186
		public override void Setup(int player_id)
		{
			this.Redraw(-1, false, false, false);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00011F92 File Offset: 0x00010192
		protected override void Redraw(bool jump_to_joincode = false, bool jump_to_invite = false)
		{
			this.Redraw(-1, false, jump_to_joincode, jump_to_invite);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00011FA0 File Offset: 0x000101A0
		private void Redraw(int hide_player_id = -1, bool select_crossplay = false, bool jump_to_joincode = false, bool jump_to_invite = false)
		{
			this.ModuleList.Clear();
			Session.SwitchToOnlineSession();
			bool flag = Session.NetworkedPlayState.IsOwnGame();
			bool flag2 = false;
			foreach (INetworkService networkService in NetworkServices.Available)
			{
				flag2 |= networkService.ShouldConnect;
			}
			if (flag2)
			{
				this.DrawPlayerList(-1);
				if (flag && PlatformSettings.AllowNonInviteOnlyGames)
				{
					base.DrawNetworkPermissions(-1);
				}
				base.DrawInviteUI(jump_to_invite);
				if (flag && base.ShowJoinViaCode)
				{
					base.AddCopyJoinCodeButton(jump_to_joincode);
				}
				this.New<SpacerElement>(true);
				if (base.ShowJoinViaCode)
				{
					base.DrawJoinCodeUI();
				}
				this.New<SpacerElement>(true);
				this.DrawCrossplayEnable(select_crossplay);
				this.AddButton(base.Localisation["MENU_DISCONNECT"], delegate(int i)
				{
					base.RequestAction(PauseMenuAction.SwitchToNotNetworked);
				}, 0, 1f, 0.2f);
			}
			else
			{
				this.DrawPlayerList(-1);
				base.DrawJoinCodeUI();
			}
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["MENU_BACK_SETTINGS"], delegate(int i)
			{
				base.RequestAction(PauseMenuAction.Back);
			}, 0, 1f, 0.2f);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x000120E4 File Offset: 0x000102E4
		private void DrawCrossplayEnable(bool select_crossplay)
		{
			if (PlatformSettings.NeedsCrossplayOptIn)
			{
				string text = (NetworkServices.HasCrossplayEnabled ? "MENU_DISABLE_PC_CROSSPLAY" : "MENU_ENABLE_PC_CROSSPLAY");
				ButtonElement buttonElement = this.AddButton(base.Localisation[text], delegate(int i)
				{
					NetworkServices.HasCrossplayEnabled = !NetworkServices.HasCrossplayEnabled;
					this.Redraw(-1, true, false, false);
				}, 0, 1f, 0.2f);
				if (select_crossplay)
				{
					this.ModuleList.Select(buttonElement);
				}
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00012148 File Offset: 0x00010348
		private void DrawPlayerList(int hide_player_id = -1)
		{
			this.AddLabel(base.Localisation["MENU_LABEL_PLAYERS"]);
			List<PlayerInfo> list = Players.Main.All();
			foreach (KeyValuePair<SourceIdentifier, InfoManagerPeerDetail> keyValuePair in Players.Main.PeerData)
			{
				if (!keyValuePair.Value.HasPlayers)
				{
					this.DrawPeerRow(keyValuePair.Value.MainName, keyValuePair.Key);
				}
			}
			foreach (PlayerInfo playerInfo in list.OrderBy((PlayerInfo p) => p.Index))
			{
				this.DrawPlayerRow(playerInfo);
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00012240 File Offset: 0x00010440
		protected PlayerRowElement DrawPeerRow(string user_name, SourceIdentifier source_identifier = default(SourceIdentifier))
		{
			return this.AddPeerRow(user_name, delegate(int i)
			{
				if (source_identifier != default(SourceIdentifier) && source_identifier != InputSourceIdentifier.Identifier)
				{
					Session.KickRequests.Add(source_identifier);
				}
				this.Redraw(-1, false, false, false);
			}, 0, 1f, 0.2f);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00012280 File Offset: 0x00010480
		protected PlayerRowElement DrawPlayerRow(PlayerInfo player)
		{
			string text = (PlatformSettings.OnlyUseSingleNames ? player.Profile.Name : player.Username);
			return this.AddPlayerRow(text, player, delegate(int i)
			{
				if (player.IsLocalUser)
				{
					return;
				}
				Session.KickRequests.Add(player.Identifier);
				InputSourceIdentifier.DefaultInputSource.MakeRequest(player.ID, GameStateRequest.Disconnect);
				this.Redraw(player.ID, false, false, false);
			}, delegate(int i)
			{
				this.RemoveInput(player.ID);
			}, 0, 1f, 0.2f);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000122F6 File Offset: 0x000104F6
		protected void RemoveInput(int id)
		{
			InputSourceIdentifier.DefaultInputSource.MakeRequest(id, GameStateRequest.Disconnect);
			this.ModuleList.Clear();
			this.Redraw(id, false, false, false);
		}
	}
}
