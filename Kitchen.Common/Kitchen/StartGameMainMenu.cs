using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200014C RID: 332
	public abstract class StartGameMainMenu : MainMenuSubmenu
	{
		// Token: 0x060003C8 RID: 968 RVA: 0x000101A8 File Offset: 0x0000E3A8
		protected StartGameMainMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x000101C4 File Offset: 0x0000E3C4
		public override void Setup(int player_id)
		{
			this.PlayerID = player_id;
			ProfileStore.Main.Load();
			List<ProfileIdentifier> list = ProfileStore.Main.AvailableProfiles();
			list.Add(this.AddNewPlaceholder);
			this.CreateNewProfileIndex = list.Count - 1;
			List<string> list2 = list.Select((ProfileIdentifier p) => p.ToString()).ToList<string>();
			list2[this.CreateNewProfileIndex] = base.Localisation["NEW_PROFILE"];
			this.Profiles = new Option<ProfileIdentifier>(list, (Session.RetainedPlayers.Count > 0) ? Session.RetainedPlayers[0].PlayerProfile : list[0], list2, (ProfileIdentifier p1, ProfileIdentifier p2) => (float)((p1 == p2) ? 0 : 1));
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000102A0 File Offset: 0x0000E4A0
		protected void AddProfileSelector()
		{
			this.AddLabel(base.Localisation["MENU_LABEL_PROFILE_CHOICE"]);
			this.AddInfo(base.Localisation["MENU_PROFILE_DESCRIPTION"]);
			SelectElement selectElement = this.AddSelect<ProfileIdentifier>(this.Profiles);
			selectElement.OnOptionHighlighted += this.SelectProfile;
			selectElement.OnOptionChosen += this.AttemptCreateProfile;
			this.SelectProfile(this.Profiles.Chosen);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001031C File Offset: 0x0000E51C
		private void AttemptCreateProfile(int i)
		{
			if (i == this.CreateNewProfileIndex)
			{
				base.RequestSubMenu(typeof(TextEntryMainMenu), true, false);
				TextInputView.RequestTextInput(base.Localisation["NEW_PROFILE_PROMPT"], "", 20, new Action<TextInputView.TextInputState, string>(this.CreateProfile));
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001036C File Offset: 0x0000E56C
		private void SelectProfile(int i)
		{
			if (i != this.CreateNewProfileIndex)
			{
				this.SelectProfile(this.Profiles.GetOption(i));
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0001038C File Offset: 0x0000E58C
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

		// Token: 0x060003CE RID: 974 RVA: 0x000103C8 File Offset: 0x0000E5C8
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

		// Token: 0x0400037E RID: 894
		protected int PlayerID;

		// Token: 0x0400037F RID: 895
		protected Option<ProfileIdentifier> Profiles;

		// Token: 0x04000380 RID: 896
		protected int CreateNewProfileIndex;

		// Token: 0x04000381 RID: 897
		private ProfileIdentifier AddNewPlaceholder = (ProfileIdentifier)"ADD_NEW";
	}
}
