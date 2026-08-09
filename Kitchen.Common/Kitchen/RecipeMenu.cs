using System;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200016D RID: 365
	public class RecipeMenu : Menu<MenuAction>
	{
		// Token: 0x06000483 RID: 1155 RVA: 0x0000F8DA File Offset: 0x0000DADA
		public RecipeMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x0001290B File Offset: 0x00010B0B
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x00012913 File Offset: 0x00010B13
		public override bool RequiresBackingPanel { get; protected set; }

		// Token: 0x06000486 RID: 1158 RVA: 0x0001291C File Offset: 0x00010B1C
		public override void Setup(int player_id)
		{
			RecipeViewElement recipeViewElement = ModuleDirectory.Add<RecipeViewElement>(this.Container, new Vector2(0f, 0f));
			recipeViewElement.SetPlayer(player_id);
			this.ModuleList.AddModule(recipeViewElement, recipeViewElement.transform.localPosition.ToFlat());
		}
	}
}
