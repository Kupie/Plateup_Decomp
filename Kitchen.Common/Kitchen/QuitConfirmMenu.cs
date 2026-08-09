using System;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200016C RID: 364
	public class QuitConfirmMenu : Menu<MenuAction>
	{
		// Token: 0x0600047F RID: 1151 RVA: 0x0000F8DA File Offset: 0x0000DADA
		public QuitConfirmMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001288C File Offset: 0x00010A8C
		public override void Setup(int player_id)
		{
			this.AddButton(base.Localisation["MENU_QUIT"], delegate(int i)
			{
				base.RequestAction(PauseMenuAction.Quit);
			}, 0, 1f, 0.2f);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["MENU_BACK_SETTINGS"], delegate(int i)
			{
				base.RequestAction(PauseMenuAction.Back);
			}, 0, 1f, 0.2f);
		}
	}
}
