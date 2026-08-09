using System;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200014F RID: 335
	public class TextEntryMainMenu : Menu<MenuAction>
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x0000F8DA File Offset: 0x0000DADA
		public TextEntryMainMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void Setup(int player_id)
		{
		}
	}
}
