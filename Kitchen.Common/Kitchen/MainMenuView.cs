using System;
using System.Collections;
using System.Collections.Generic;
using Controllers;
using JetBrains.Annotations;
using Kitchen.Modules;
using Kitchen.NetworkSupport;
using Platforms;
using TMPro;
using UnityEngine;
using WebSocketSharp;

namespace Kitchen
{
	// Token: 0x02000148 RID: 328
	public class MainMenuView : LocalMenuView<MenuAction>
	{
		// Token: 0x060003A9 RID: 937 RVA: 0x0000F931 File Offset: 0x0000DB31
		public override void Start()
		{
			LocalInputSourceConsumers.Register(this, false);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000F93A File Offset: 0x0000DB3A
		public override void OnDestroy()
		{
			global::UnityEngine.Object.Destroy(this.Background.gameObject);
			LocalInputSourceConsumers.Remove(this);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000F954 File Offset: 0x0000DB54
		protected override void Update()
		{
			base.Update();
			if (Session.NetworkedPlayState != NetworkedPlayState.NotInGame)
			{
				this.Hide();
				return;
			}
			if (this.State != MainMenuState.ErrorScreen || this.PendingErrorText == null)
			{
				return;
			}
			this.ErrorText.text = this.PendingErrorText;
			this.PendingErrorText = null;
			this.ErrorScreen.SetActive(true);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000F9AB File Offset: 0x0000DBAB
		public void BeginError(string text)
		{
			this.State = MainMenuState.ErrorScreen;
			this.PendingErrorText = text;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000F9BB File Offset: 0x0000DBBB
		public void BeginSplash()
		{
			this.State = MainMenuState.SplashScreen;
			this.SplashScreen.SetActive(true);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000F9D0 File Offset: 0x0000DBD0
		public void OpenMultiplayerMenu()
		{
			if (this.ErrorScreen != null)
			{
				this.ErrorScreen.SetActive(false);
			}
			if (this.SplashScreen != null)
			{
				this.SplashScreen.SetActive(false);
			}
			this.CreateForPlayer(-1);
			this.State = MainMenuState.Menu;
			this.SetMenu(typeof(MultiplayerMainMenu), false, false);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000FA34 File Offset: 0x0000DC34
		protected override void SetupMenus()
		{
			this.Panel.gameObject.SetActive(false);
			this.Menus.Clear();
			this.AddMenu(typeof(StartMainMenu), new StartMainMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(SingleplayerMainMenu), new SingleplayerMainMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(MultiplayerMainMenu), new MultiplayerMainMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(TextEntryMainMenu), new TextEntryMainMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(OptionsMenu<MenuAction>), new OptionsMenu<MenuAction>(this.ButtonContainer, this.ModuleList, true, true));
			this.AddMenu(typeof(CreditsMainMenu), new CreditsMainMenu(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(ErrorMenu<MenuAction>), new ErrorMenu<MenuAction>(this.ButtonContainer, this.ModuleList));
			this.AddMenu(typeof(MultiplayerLoadingMenu), new MultiplayerLoadingMenu(this.ButtonContainer, this.ModuleList, typeof(MultiplayerMainMenu)));
			this.AddMenu(typeof(DebuggingMainMenu), new DebuggingMainMenu(this.ButtonContainer, this.ModuleList));
			foreach (KeyValuePair<Type, Menu<MenuAction>> keyValuePair in this.Menus)
			{
				keyValuePair.Value.Style = ElementStyle.MainMenu;
			}
			this.SetMenu(typeof(StartMainMenu), false, false);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000FBF0 File Offset: 0x0000DDF0
		public override InputConsumerState TakeInput(int player_id, InputState state)
		{
			if (!state.IsAnyButtonHeldOrPressed)
			{
				return InputConsumerState.NotConsumed;
			}
			if (this.IsDismissed)
			{
				LocalInputSourceConsumers.Remove(this);
				return InputConsumerState.NotConsumed;
			}
			this.SetInteractingUser(player_id);
			switch (this.State)
			{
			case MainMenuState.SplashScreen:
				this.SplashScreen.SetActive(false);
				this.State = MainMenuState.Menu;
				this.CreateForPlayer(player_id);
				break;
			case MainMenuState.ErrorScreen:
				Session.SoftExit();
				break;
			case MainMenuState.Menu:
				this.ModuleList.HandleInteraction(state);
				if (state.MenuCancel == ButtonState.Pressed)
				{
					this.PerformAction(MainMenuAction.Back);
				}
				break;
			default:
				return InputConsumerState.NotConsumed;
			}
			return InputConsumerState.Consumed;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000FC88 File Offset: 0x0000DE88
		private void SetInteractingUser(int player_id)
		{
			if (this.ActivePlayer != player_id)
			{
				this.ActivePlayer = player_id;
				string displayName = Platform.Current.GetDisplayName(InputSourceIdentifier.Default.GetPlatformUser(this.ActivePlayer));
				if (!displayName.IsNullOrEmpty())
				{
					this.UsernameDisplayText.text = displayName;
					base.StartCoroutine(this.FadeInUsername());
				}
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000FCE1 File Offset: 0x0000DEE1
		private IEnumerator FadeInUsername()
		{
			this.UsernameDisplayCanvasGroup.alpha = 0f;
			this.UsernameDisplayCanvasGroup.gameObject.SetActive(true);
			yield return new WaitForSeconds(1f);
			while (this.UsernameDisplayCanvasGroup.alpha < 1f)
			{
				this.UsernameDisplayCanvasGroup.alpha += Time.deltaTime;
				yield return null;
			}
			this.UsernameDisplayCanvasGroup.alpha = 1f;
			yield break;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000FCF0 File Offset: 0x0000DEF0
		protected override void PerformAction(MenuAction action = default(MenuAction))
		{
			MainMenuAction action2 = action.Action;
			if (action.SkipAnimation)
			{
				this.TransitionToMenu = null;
			}
			if (this.PostAnimationAction.Action != MainMenuAction.Null || this.TransitionToMenu != null)
			{
				return;
			}
			switch (action2)
			{
			case MainMenuAction.Quit:
				Session.SoftExit();
				this.Hide();
				return;
			case MainMenuAction.Back:
				this.GoBack();
				return;
			case MainMenuAction.ClearNetworkError:
				this.GoBack();
				return;
			case MainMenuAction.Wiki:
				Application.OpenURL(PlatformSettings.WikiLandingPage);
				return;
			case MainMenuAction.Discord:
				Application.OpenURL(PlatformSettings.DiscordLandingPage);
				return;
			}
			this.PostAnimationAction = action;
			if (this.Animator != null)
			{
				this.Animator.SetBool(MainMenuView.FadeOut, true);
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000FDAC File Offset: 0x0000DFAC
		protected override void GoBack()
		{
			if (this.ActiveMenuStack.Count > 1)
			{
				base.GoBack();
				return;
			}
			if (this.ActiveMenuStack.Peek() == typeof(StartMainMenu))
			{
				return;
			}
			Type type = this.ActiveMenuStack.Pop();
			Menu<MenuAction> menu;
			if (this.Menus.TryGetValue(type, out menu))
			{
				menu.TearDown();
			}
			if (InputSourceIdentifier.DefaultInputSource != null)
			{
				InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.GlobalLock);
			}
			this.CreateForPlayer(this.ActivePlayer);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000FE30 File Offset: 0x0000E030
		protected override void SetMenu(Type menu_type, bool skip_stack = false, bool remove_current = false)
		{
			if (this.TransitionToMenu != null)
			{
				this.TransitionToMenu = menu_type;
				return;
			}
			if (this.Animator != null)
			{
				this.Animator.SetTrigger(MainMenuView.Transition);
			}
			this.TransitionToMenu = menu_type;
			this.TransitionSkipStack = skip_stack;
			this.TransitionRemoveSelfFromStack = remove_current;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0000FE86 File Offset: 0x0000E086
		[UsedImplicitly]
		protected void PerformSetMenuPostTransition()
		{
			if (this.Animator != null)
			{
				this.Animator.ResetTrigger(MainMenuView.Transition);
			}
			base.SetMenu(this.TransitionToMenu, this.TransitionSkipStack, this.TransitionRemoveSelfFromStack);
			this.TransitionToMenu = null;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0000FEC8 File Offset: 0x0000E0C8
		[UsedImplicitly]
		protected void PerformActionPostAnimation()
		{
			this.Background.gameObject.SetActive(false);
			switch (this.PostAnimationAction.Action)
			{
			case MainMenuAction.StartSingleplayer:
				NetworkHelpers.CurrentNetworkPermissions = NetworkPermissions.Private;
				Session.CreateGame(false, false);
				this.Hide();
				break;
			case MainMenuAction.Quit:
				Session.SoftExit();
				this.Hide();
				break;
			case MainMenuAction.StartMultiplayer:
				if (!PlatformSettings.AllowNonInviteOnlyGames && NetworkHelpers.CurrentNetworkPermissions == NetworkPermissions.Private)
				{
					NetworkHelpers.CurrentNetworkPermissions = NetworkPermissions.InviteOnly;
				}
				Session.CreateGame(true, false);
				this.Hide();
				break;
			case MainMenuAction.JoinMultiplayer:
				Session.JoinGame(this.PostAnimationAction.Target, true);
				break;
			}
			this.PostAnimationAction = default(MenuAction);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000FF6F File Offset: 0x0000E16F
		protected override void SetPanelTarget(IModule target)
		{
			this.Panel.SetTarget(null);
		}

		// Token: 0x0400036C RID: 876
		[SerializeField]
		[Header("References")]
		private GameObject ErrorScreen;

		// Token: 0x0400036D RID: 877
		[SerializeField]
		private TextMeshPro ErrorText;

		// Token: 0x0400036E RID: 878
		private string PendingErrorText;

		// Token: 0x0400036F RID: 879
		[SerializeField]
		private GameObject SplashScreen;

		// Token: 0x04000370 RID: 880
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000371 RID: 881
		[SerializeField]
		private MenuBackgroundItemScroller Background;

		// Token: 0x04000372 RID: 882
		[SerializeField]
		private CanvasGroup UsernameDisplayCanvasGroup;

		// Token: 0x04000373 RID: 883
		[SerializeField]
		private TMP_Text UsernameDisplayText;

		// Token: 0x04000374 RID: 884
		[Header("State")]
		private MainMenuState State;

		// Token: 0x04000375 RID: 885
		private MenuAction PostAnimationAction;

		// Token: 0x04000376 RID: 886
		private Type TransitionToMenu;

		// Token: 0x04000377 RID: 887
		private bool TransitionSkipStack;

		// Token: 0x04000378 RID: 888
		private bool TransitionRemoveSelfFromStack;

		// Token: 0x04000379 RID: 889
		private static readonly int FadeOut = Animator.StringToHash("FadeOut");

		// Token: 0x0400037A RID: 890
		private static readonly int Transition = Animator.StringToHash("Transition");
	}
}
