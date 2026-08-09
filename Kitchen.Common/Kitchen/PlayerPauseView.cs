using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.Modules;
using Kitchen.NetworkSupport;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200016B RID: 363
	public class PlayerPauseView : LocalMenuView<MenuAction>
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool LowPriorityInputConsumer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001242C File Offset: 0x0001062C
		protected override void SetupMenus()
		{
			if (this.Rebind == null)
			{
				this.Rebind = ModuleDirectory.Add<ControlRebindElement>(this.Container.transform, default(Vector2));
				this.Rebind.Position = new Vector2(-5f, 0f);
			}
			this.AddMenu(typeof(MainMenu), new MainMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(MultiplayerMenu), new MultiplayerMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(CardListMenu), new CardListMenu(this.ButtonContainer, this.ModuleList, this.UICamera));
			this.AddMenu(typeof(AchievementListMenu), new AchievementListMenu(this.ButtonContainer, this.ModuleList, this.UICamera));
			this.AddMenu(typeof(RecipeMenu), new RecipeMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(OptionsMenu<MenuAction>), new OptionsMenu<MenuAction>(this.ButtonContainer, this.ModuleList, false, false));
			this.AddMenu(typeof(QuitConfirmMenu), new QuitConfirmMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(MultiplayerLoadingMenu), new MultiplayerLoadingMenu(this.ButtonContainer, this.ModuleList, typeof(MultiplayerMenu)));
			this.AddMenu(typeof(DebuggingMainMenu), new DebuggingMainMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(ErrorMenu<MenuAction>), new ErrorMenu<MenuAction>(this.ButtonContainer, this.ModuleList));
			this.SetMenu(typeof(MainMenu), false, false);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000125F4 File Offset: 0x000107F4
		protected override void SetMenu(Type menu_type, bool skip_stack = false, bool remove_current_from_stack = false)
		{
			base.SetMenu(menu_type, skip_stack, remove_current_from_stack);
			Menu<MenuAction> menu;
			if (this.Menus.TryGetValue(menu_type, out menu))
			{
				this.Rebind.SetVisible(!menu.HideOtherElements);
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001262E File Offset: 0x0001082E
		public override void Hide()
		{
			this.IsDismissed = true;
			this.Container.SetActive(false);
			if (InputSourceIdentifier.DefaultInputSource != null)
			{
				InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.GlobalLock);
			}
			this.ActivePlayer = 0;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00012664 File Offset: 0x00010864
		public override InputConsumerState TakeInput(int player_id, InputState state)
		{
			if (base.HasPlayer)
			{
				InputSourceIdentifier.DefaultInputSource.DisconnectedPlayers(this.TmpDisconnectedPlayers);
				if (this.TmpDisconnectedPlayers.Contains(this.ActivePlayer))
				{
					this.Hide();
					return InputConsumerState.Terminated;
				}
				if (player_id != this.ActivePlayer)
				{
					return InputConsumerState.NotConsumed;
				}
				this.HandleInputState(state);
				if (!this.IsDismissed)
				{
					return InputConsumerState.Consumed;
				}
				return InputConsumerState.Terminated;
			}
			else
			{
				if (state.MenuTrigger == ButtonState.Pressed)
				{
					this.CreateForPlayer(player_id);
					this.SetPlayer(player_id);
					return InputConsumerState.Consumed;
				}
				return InputConsumerState.NotConsumed;
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000126DC File Offset: 0x000108DC
		protected override void SetPlayer(int player)
		{
			base.SetPlayer(player);
			this.Rebind.Setup(player, true, true, null);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x000126F4 File Offset: 0x000108F4
		protected void HandleInputState(InputState state)
		{
			if (this.ModuleList.HandleInteraction(state))
			{
				return;
			}
			if (this.HasReleasedTrigger)
			{
				if (state.MenuCancel == ButtonState.Pressed)
				{
					this.PerformAction(PauseMenuAction.Back);
					return;
				}
				if (state.IsCancellingMenu)
				{
					this.PerformAction(PauseMenuAction.CloseMenu);
					return;
				}
			}
			else
			{
				this.HasReleasedTrigger = true;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001274C File Offset: 0x0001094C
		protected override void PerformAction(MenuAction action = default(MenuAction))
		{
			switch (action.PauseAction)
			{
			case PauseMenuAction.CloseMenu:
				this.Hide();
				return;
			case PauseMenuAction.Back:
				this.GoBack();
				return;
			case PauseMenuAction.DisconnectPlayer:
				InputSourceIdentifier.DefaultInputSource.MakeRequest(this.ActivePlayer, GameStateRequest.Disconnect);
				this.Hide();
				return;
			case PauseMenuAction.Quit:
				Session.SoftExit();
				return;
			case PauseMenuAction.AbandonRestaurant:
				InputSourceIdentifier.DefaultInputSource.MakeRequest(this.ActivePlayer, GameStateRequest.QuitSection);
				this.Hide();
				return;
			case PauseMenuAction.OpenInvitePanel:
			{
				if (NetworkHelpers.CurrentNetworkPermissions == NetworkPermissions.Private)
				{
					NetworkHelpers.CurrentNetworkPermissions = NetworkPermissions.InviteOnly;
				}
				NetworkInviteData invite = Session.GetInvite();
				if (invite.AvailableSlots > 0)
				{
					Platform.Current.OpenInviteUI(invite);
					return;
				}
				break;
			}
			case PauseMenuAction.SwitchToNotNetworked:
				Session.SwitchToLocalOnlySession();
				this.Hide();
				return;
			case PauseMenuAction.PracticeMode:
				InputSourceIdentifier.DefaultInputSource.MakeRequest(this.ActivePlayer, GameStateRequest.StartPractice);
				this.Hide();
				return;
			case PauseMenuAction.QuitToLobby:
				InputSourceIdentifier.DefaultInputSource.MakeRequest(this.ActivePlayer, GameStateRequest.QuitToLobby);
				this.Hide();
				return;
			case PauseMenuAction.StartMultiplayerSession:
				break;
			case PauseMenuAction.Redraw:
				base.Redraw();
				break;
			case PauseMenuAction.OpenInvitePanelDiscord:
				if (!Platform.Current.DiscordEnabled)
				{
					Application.OpenURL(PlatformSettings.DiscordDownloadPage);
					return;
				}
				if (NetworkHelpers.CurrentNetworkPermissions == NetworkPermissions.Private)
				{
					NetworkHelpers.CurrentNetworkPermissions = NetworkPermissions.InviteOnly;
				}
				Platform.Current.OpenDiscordInvite();
				return;
			default:
				return;
			}
		}

		// Token: 0x040003E7 RID: 999
		public Camera UICamera;

		// Token: 0x040003E8 RID: 1000
		private ControlRebindElement Rebind;

		// Token: 0x040003E9 RID: 1001
		protected bool HasReleasedTrigger;

		// Token: 0x040003EA RID: 1002
		private List<int> TmpDisconnectedPlayers = new List<int>();
	}
}
