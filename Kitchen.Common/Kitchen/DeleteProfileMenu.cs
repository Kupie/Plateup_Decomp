using System;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001EF RID: 495
	public class DeleteProfileMenu : ProfileEditorSubmenu
	{
		// Token: 0x06000654 RID: 1620 RVA: 0x0001A044 File Offset: 0x00018244
		public DeleteProfileMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001A0CC File Offset: 0x000182CC
		public override void Setup(int player_id)
		{
			this.AddButton(base.Localisation["PROFILE_CONFIRM_DELETE"], delegate(int i)
			{
				this.DeleteMyProfile();
			}, 0, 1f, 0.2f);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["CANCEL_PROFILE"], delegate(int i)
			{
				base.RequestAction(ProfileMenuAction.Back);
			}, 0, 0.75f, 0.2f);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0001A140 File Offset: 0x00018340
		private void DeleteMyProfile()
		{
			ProfileIdentifier profileIdentifier;
			if (!Players.Main.TryGetActiveProfile(this.PlayerID, out profileIdentifier))
			{
				return;
			}
			ProfileStore.Main.Delete(profileIdentifier);
			Players.Main.SetActiveProfile(this.PlayerID, ProfileIdentifier.Default);
			base.RequestAction(ProfileMenuAction.Back);
		}
	}
}
