using System;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001EE RID: 494
	public class ControlsMenu : ProfileEditorSubmenu
	{
		// Token: 0x06000651 RID: 1617 RVA: 0x0001A044 File Offset: 0x00018244
		public ControlsMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001A050 File Offset: 0x00018250
		public override void Setup(int player_id)
		{
			this.RebindElement = ModuleDirectory.Add<ControlRebindElement>(this.Container, default(Vector2));
			this.RebindElement.Setup(player_id, false, false, this.ModuleList);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["MENU_BACK_SETTINGS"], delegate(int i)
			{
				base.RequestAction(ProfileMenuAction.Back);
			}, 0, 0.75f, 0.2f);
		}

		// Token: 0x04000564 RID: 1380
		private ControlRebindElement RebindElement;
	}
}
