using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001F0 RID: 496
	public class LoadProfileMenu : ProfileEditorSubmenu
	{
		// Token: 0x06000659 RID: 1625 RVA: 0x0001A044 File Offset: 0x00018244
		public LoadProfileMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0001A194 File Offset: 0x00018394
		public override void Setup(int player_id)
		{
			List<ProfileIdentifier> list = ProfileStore.Main.AvailableProfiles();
			this.Profiles = new Option<ProfileIdentifier>(list, default(ProfileIdentifier), list.Select((ProfileIdentifier p) => p.ToString()).ToList<string>(), null);
			this.AddSelect<ProfileIdentifier>(this.Profiles).OnOptionChosen += this.SelectProfile;
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["CANCEL_PROFILE"], delegate(int i)
			{
				base.RequestAction(ProfileMenuAction.Back);
			}, 0, 0.75f, 0.2f);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001A23F File Offset: 0x0001843F
		private void SelectProfile(int i)
		{
			this.SelectProfile(this.Profiles.GetOption(i));
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001A253 File Offset: 0x00018453
		private void SelectProfile(ProfileIdentifier p)
		{
			if (this.PlayerID != 0 && ProfileStore.Main.AvailableProfiles().Contains(p))
			{
				Players.Main.SetActiveProfile(this.PlayerID, p);
				base.RequestAction(ProfileMenuAction.Back);
				return;
			}
			base.RequestAction(ProfileMenuAction.Back);
		}

		// Token: 0x04000565 RID: 1381
		private Option<ProfileIdentifier> Profiles;
	}
}
