using System;
using System.Collections.Generic;
using System.Linq;
using Controllers;
using Kitchen.Modules;
using Kitchen.NetworkSupport;
using Platforms;
using Platforms.PlatformDebugConfigurations;
using Sirenix.Utilities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000172 RID: 370
	public abstract class BaseGameplayLaunchMenu : Menu<MenuAction>
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x00012DF2 File Offset: 0x00010FF2
		protected BaseGameplayLaunchMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00012E0C File Offset: 0x0001100C
		protected bool ShowJoinViaCode
		{
			get
			{
				return (PlatformSettings.AllowJoinCodes || DebugConfig.Generic.ForceAllowJoinCodes) && NetworkServices.HasAvailableJoinCodePlatform();
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00012E28 File Offset: 0x00011028
		protected virtual bool ShowCopyJoinCode
		{
			get
			{
				return this.ShowJoinViaCode && !Session.GetInvite().AsJoinCode().IsNullOrWhitespace();
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00012E54 File Offset: 0x00011054
		protected bool CanStartHasProfileSelected
		{
			get
			{
				ProfileIdentifier profileIdentifier;
				return !PlatformSettings.UseAdvancedProfilesMode || this.Profiles == null || (this.Profiles.TryGetChosen(out profileIdentifier) && profileIdentifier != default(ProfileIdentifier) && profileIdentifier != this.AddNewPlaceholder);
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00012EA0 File Offset: 0x000110A0
		public override void Setup(int player_id)
		{
			this.PlayerID = player_id;
			ProfileStore.Main.Load();
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00012EB4 File Offset: 0x000110B4
		public override void Update()
		{
			base.Update();
			if (this.StartGame != null)
			{
				this.StartGame.SetSelectable(this.CanStartHasProfileSelected, false);
			}
			if (this.JoinViaCodeButton != null)
			{
				this.JoinViaCodeButton.SetSelectable(this.ShowJoinViaCode, false);
			}
			if (this.CopyJoinCodeButton != null)
			{
				this.CopyJoinCodeButton.SetSelectable(this.ShowCopyJoinCode, false);
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00012F28 File Offset: 0x00011128
		protected void AutoStart(int player_id, bool use_networking)
		{
			PlayerProfile playerProfile = ProfileAccessor.EnsureProfile(InputSourceIdentifier.Default.GetPlatformUser(player_id));
			Session.RetainedPlayers.Clear();
			Session.RetainedPlayers.Add(new RetainedPlayer
			{
				PlayerProfile = playerProfile.Identifier,
				InputPlayerID = player_id
			});
			base.RequestAction(new MenuAction(use_networking ? MainMenuAction.StartMultiplayer : MainMenuAction.StartSingleplayer, true));
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00012F8B File Offset: 0x0001118B
		protected virtual void Redraw(bool jump_to_joincode = false, bool jump_to_invite = false)
		{
			this.Redraw(false, false);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00012F98 File Offset: 0x00011198
		protected void SetupProfileOption()
		{
			List<ProfileIdentifier> list = ProfileStore.Main.AvailableProfiles();
			list.Add(this.AddNewPlaceholder);
			this.CreateNewProfileIndex = list.Count - 1;
			List<string> list2 = list.Select((ProfileIdentifier p) => p.ToString()).ToList<string>();
			list2[this.CreateNewProfileIndex] = base.Localisation["NEW_PROFILE"];
			this.Profiles = new Option<ProfileIdentifier>(list, (Session.RetainedPlayers.Count > 0) ? Session.RetainedPlayers[0].PlayerProfile : list[0], list2, (ProfileIdentifier p1, ProfileIdentifier p2) => (float)((p1 == p2) ? 0 : 1));
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00013064 File Offset: 0x00011264
		protected void DrawNetworkPermissions(int hide_player_id = -1)
		{
			if (PlatformSettings.AllowNonInviteOnlyGames)
			{
				Option<NetworkPermissions> option = new Option<NetworkPermissions>(new List<NetworkPermissions>
				{
					NetworkPermissions.Private,
					NetworkPermissions.InviteOnly,
					NetworkPermissions.Open
				}, NetworkHelpers.CurrentNetworkPermissions, new List<string>
				{
					base.Localisation.Name(NetworkPermissions.Private),
					base.Localisation.Name(NetworkPermissions.InviteOnly),
					base.Localisation.Name(NetworkPermissions.Open)
				}, null);
				option.OnChanged += delegate(object _, NetworkPermissions f)
				{
					NetworkHelpers.CurrentNetworkPermissions = f;
				};
				this.AddLabel(base.Localisation["MENU_LABEL_NETWORK_CHOICE"]);
				this.AddSelect<NetworkPermissions>(option);
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00013120 File Offset: 0x00011320
		protected void DrawInviteUI(bool select)
		{
			List<string> opts = new List<string>();
			if (PlatformSettings.IsWindowsStore)
			{
				opts.Add("Xbox");
			}
			if (PlatformSettings.IsSteam)
			{
				opts.Add("Steam");
			}
			if (PlatformSettings.IsEpic)
			{
				opts.Add("Epic");
			}
			bool isPC = PlatformSettings.IsPC;
			if (Platform.Current.DiscordEnabled || isPC)
			{
				opts.Add("Discord");
			}
			if (opts.Count > 1)
			{
				this.AddLabel(base.Localisation["MENU_OPEN_INVITE_OVERLAY"]);
				SelectElement selectElement = this.AddSelectChooseable(opts.Select((string o) => base.<DrawInviteUI>g__get_label|0(o)).ToList<string>(), delegate(int i)
				{
					if (i < 0 || i > opts.Count)
					{
						this.RequestAction(PauseMenuAction.OpenInvitePanel);
					}
					else if (opts[i] == "Discord")
					{
						this.RequestAction(PauseMenuAction.OpenInvitePanelDiscord);
					}
					else
					{
						this.RequestAction(PauseMenuAction.OpenInvitePanel);
					}
					this.Redraw(false, true);
				}, 0);
				if (select)
				{
					this.ModuleList.Select(selectElement);
					return;
				}
			}
			else
			{
				ButtonElement buttonElement = this.AddActionButton(base.Localisation["MENU_OPEN_INVITE_OVERLAY"], PauseMenuAction.OpenInvitePanel);
				if (select)
				{
					this.ModuleList.Select(buttonElement);
				}
				if (Platform.Current.DiscordEnabled)
				{
					this.AddActionButton(base.Localisation["MENU_OPEN_INVITE_OVERLAY_DISCORD"], PauseMenuAction.OpenInvitePanelDiscord);
				}
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001326C File Offset: 0x0001146C
		protected void DrawJoinCodeUI()
		{
			string text = (DebugConfig.Generic.ForceAllowJoinCodes ? "DBG " : "");
			this.JoinViaCodeButton = this.AddButton(text + base.Localisation["PROMPT_JOIN_WITH_LOBBY_CODE"], delegate(int _)
			{
				TextInputView.RequestTextInput(base.Localisation["PROMPT_JOIN_WITH_LOBBY_CODE"], "", NetworkServices.GetMaxJoinCodeLength(), new Action<TextInputView.TextInputState, string>(this.JoinFromTextInput));
			}, 0, 1f, 0.2f);
			this.JoinViaCodeButton.SetSelectable(false, false);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000132D8 File Offset: 0x000114D8
		protected void AddCopyJoinCodeButton(bool select)
		{
			this.CopyJoinCodeButton = this.AddButton(base.Localisation["MENU_COPY_LOBBY_CODE"], delegate(int _)
			{
				NetworkHelpers.CurrentNetworkPermissions = NetworkPermissions.Open;
				GUIUtility.systemCopyBuffer = Session.GetInvite().AsJoinCode();
				this.Redraw(true, false);
			}, 0, 1f, 0.2f);
			if (select)
			{
				this.CopyJoinCodeButton.SetSelectable(true, false);
				this.ModuleList.Select(this.CopyJoinCodeButton);
				return;
			}
			this.CopyJoinCodeButton.SetSelectable(false, false);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00013347 File Offset: 0x00011547
		private void JoinFromTextInput(TextInputView.TextInputState result, string text)
		{
			if (result == TextInputView.TextInputState.TextEntryCancelled || string.IsNullOrEmpty(text))
			{
				return;
			}
			this.JoinTarget(text);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00013360 File Offset: 0x00011560
		private async void JoinTarget(string text)
		{
			text = text.ToUpper();
			INetworkTarget networkTarget = await NetworkServices.CreateTargetFromJoinCode(JoinCode.CreateFromRemote(text));
			if (networkTarget != null)
			{
				Session.JoinGame(networkTarget, true);
			}
			else
			{
				Debug.LogWarning("Attempted to join unknown join code " + text);
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00013399 File Offset: 0x00011599
		protected void DrawStartButton(MenuAction start_action)
		{
			this.StartGame = this.AddActionButton(base.Localisation["MAIN_MENU_START"], start_action);
			this.Profiles.OnChanged += delegate(object _, ProfileIdentifier p)
			{
				if (PlatformSettings.UseAdvancedProfilesMode)
				{
					return;
				}
				if (this.StartGame == null)
				{
					return;
				}
				this.StartGame.SetSelectable(p != default(ProfileIdentifier) && p != this.AddNewPlaceholder, false);
			};
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000133D0 File Offset: 0x000115D0
		protected void AddProfileSelector()
		{
			this.AddLabel(base.Localisation["MENU_LABEL_PROFILE_CHOICE"]);
			this.AddInfo(base.Localisation["MENU_PROFILE_DESCRIPTION"]);
			SelectElement selectElement = this.AddSelect<ProfileIdentifier>(this.Profiles);
			selectElement.OnOptionHighlighted += this.SelectProfile;
			selectElement.OnOptionChosen += this.AttemptCreateProfile;
			this.SelectProfile(this.Profiles.Chosen);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001344C File Offset: 0x0001164C
		private void AttemptCreateProfile(int i)
		{
			if (i == this.CreateNewProfileIndex)
			{
				base.RequestSubMenu(typeof(TextEntryMainMenu), true, false);
				TextInputView.RequestTextInput(base.Localisation["NEW_PROFILE_PROMPT"], "", 20, new Action<TextInputView.TextInputState, string>(this.CreateProfile));
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001349C File Offset: 0x0001169C
		private void SelectProfile(int i)
		{
			if (i != this.CreateNewProfileIndex)
			{
				this.SelectProfile(this.Profiles.GetOption(i));
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000134BC File Offset: 0x000116BC
		protected void SelectProfile(ProfileIdentifier profile_identifier)
		{
			Session.RetainedPlayers = new List<RetainedPlayer>
			{
				new RetainedPlayer
				{
					PlayerProfile = profile_identifier,
					InputPlayerID = this.PlayerID
				}
			};
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x000134F8 File Offset: 0x000116F8
		private void CreateProfile(TextInputView.TextInputState result, string name)
		{
			ProfileIdentifier profileIdentifier = (ProfileIdentifier)name;
			bool flag = false;
			if (result == TextInputView.TextInputState.TextEntryComplete)
			{
				PlayerProfile @default = PlayerProfile.Default;
				@default.RequiresTutorial = true;
				if (ProfileAccessor.CreateProfile(profileIdentifier, @default))
				{
					Session.RetainedPlayers = new List<RetainedPlayer>
					{
						new RetainedPlayer
						{
							PlayerProfile = profileIdentifier,
							InputPlayerID = this.PlayerID
						}
					};
					flag = true;
				}
				else
				{
					Debug.LogWarning("Failed to create a profile");
				}
			}
			if (flag)
			{
				base.RequestSubMenu(base.GetType(), true, false);
				return;
			}
			if (result != TextInputView.TextInputState.TextEntryCancelled)
			{
				TextInputView.RequestTextInput(base.Localisation["INPUT_TITLE_NEW_PROFILE"], profileIdentifier, 20, new Action<TextInputView.TextInputState, string>(this.CreateProfile));
				return;
			}
			base.RequestSubMenu(base.GetType(), true, false);
		}

		// Token: 0x040003F6 RID: 1014
		protected int PlayerID;

		// Token: 0x040003F7 RID: 1015
		protected Option<ProfileIdentifier> Profiles;

		// Token: 0x040003F8 RID: 1016
		protected int CreateNewProfileIndex;

		// Token: 0x040003F9 RID: 1017
		protected ProfileIdentifier AddNewPlaceholder = (ProfileIdentifier)"ADD_NEW";

		// Token: 0x040003FA RID: 1018
		protected ButtonElement StartGame;

		// Token: 0x040003FB RID: 1019
		protected ButtonElement JoinViaCodeButton;

		// Token: 0x040003FC RID: 1020
		protected ButtonElement CopyJoinCodeButton;
	}
}
