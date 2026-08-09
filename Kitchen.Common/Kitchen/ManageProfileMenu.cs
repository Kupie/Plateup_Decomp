using System;
using Controllers;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001F2 RID: 498
	public class ManageProfileMenu : ProfileEditorSubmenu
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x0001A044 File Offset: 0x00018244
		public ManageProfileMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001A29C File Offset: 0x0001849C
		public override void Setup(int player_id)
		{
			ButtonElement buttonElement = this.AddSubmenuButton(base.Localisation["PROFILE_REBIND"], typeof(ControlsMenu), false);
			if (!InputSourceIdentifier.DefaultInputSource.CanPerformRebinding(player_id))
			{
				buttonElement.SetSelectable(false, false);
			}
			this.AddSubmenuButton(base.Localisation["PROFILE_CHANGE"], typeof(SelectProfileMenu), false);
			this.AddSubmenuButton(base.Localisation["PROFILE_DELETE"], typeof(DeleteProfileMenu), false);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["CANCEL_PROFILE"], delegate(int i)
			{
				base.RequestAction(ProfileMenuAction.Back);
			}, 0, 0.75f, 0.2f);
		}
	}
}
