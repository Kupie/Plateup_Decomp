using System;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000144 RID: 324
	public abstract class MainMenuSubmenu : Menu<MenuAction>
	{
		// Token: 0x060003A4 RID: 932 RVA: 0x0000F8DA File Offset: 0x0000DADA
		protected MainMenuSubmenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}
	}
}
