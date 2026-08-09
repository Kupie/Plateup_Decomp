using System;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001F3 RID: 499
	public class SelectProfileMenu : ProfileEditorSubmenu
	{
		// Token: 0x06000664 RID: 1636 RVA: 0x0001A044 File Offset: 0x00018244
		public SelectProfileMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001A35C File Offset: 0x0001855C
		public override void Setup(int player_id)
		{
			bool flag = ProfileStore.Main.AvailableProfiles().Count > 0;
			this.AddButton(base.Localisation["NEW_PROFILE"], delegate(int i)
			{
				this.OpenNewProfile();
			}, 0, 1f, 0.2f);
			this.AddSubmenuButton(base.Localisation["LOAD_PROFILE"], typeof(LoadProfileMenu), false).SetSelectable(flag, false);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["CANCEL_PROFILE"], delegate(int i)
			{
				base.RequestAction(ProfileMenuAction.Back);
			}, 0, 0.75f, 0.2f);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001A408 File Offset: 0x00018608
		private void OpenNewProfile()
		{
			TextInputView.RequestTextInput(base.Localisation["NEW_PROFILE_PROMPT"], "", 20, new Action<TextInputView.TextInputState, string>(this.CreateProfile));
			base.RequestAction(ProfileMenuAction.Close);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001A43C File Offset: 0x0001863C
		private void CreateProfile(TextInputView.TextInputState result, string name)
		{
			if (this.PlayerID == 0)
			{
				return;
			}
			ProfileIdentifier profileIdentifier = ((name == "") ? ProfileIdentifier.Default : ((ProfileIdentifier)name));
			if (result == TextInputView.TextInputState.TextEntryComplete)
			{
				if (!ProfileAccessor.CreateAndActivateProfile(this.PlayerID, profileIdentifier))
				{
					Debug.LogWarning("Tried to create profile with duplicate name");
					return;
				}
				base.RequestAction(ProfileMenuAction.Close);
			}
		}
	}
}
