using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000624 RID: 1572
	public class ColourGridMenu : GridMenu<Color>
	{
		// Token: 0x06001376 RID: 4982 RVA: 0x0004FE68 File Offset: 0x0004E068
		public ColourGridMenu(List<Color> colours, Transform container, int player, bool has_back)
			: base(colours, container, player, has_back)
		{
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x0004FE75 File Offset: 0x0004E075
		protected override int RowLength
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x000399F7 File Offset: 0x00037BF7
		protected override int ColumnLength
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x0004FE79 File Offset: 0x0004E079
		protected override float ElementWidth
		{
			get
			{
				return 0.2f;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600137A RID: 4986 RVA: 0x0004FE80 File Offset: 0x0004E080
		protected override float ElementHeight
		{
			get
			{
				return 0.25f;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x0004FE87 File Offset: 0x0004E087
		protected override float Padding
		{
			get
			{
				return 0.01f;
			}
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x0004FE8E File Offset: 0x0004E08E
		protected override GridMenuElement GetPrefab()
		{
			return ModuleDirectory.Main.GetPrefab<GridMenuMiniElement>();
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x0004FE9C File Offset: 0x0004E09C
		protected override void SetupElement(Color item, GridMenuElement element)
		{
			GridMenuMiniElement gridMenuMiniElement = element as GridMenuMiniElement;
			if (gridMenuMiniElement != null)
			{
				if (item == Color.black)
				{
					gridMenuMiniElement.SetSelectable(false, false);
					gridMenuMiniElement.SetVisible(false);
					return;
				}
				gridMenuMiniElement.Set(item);
			}
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0004FED7 File Offset: 0x0004E0D7
		protected override void OnSelect(Color colour)
		{
			if (this.Player != 0 && colour.a > 0.1f)
			{
				ProfileAccessor.SetColour(this.Player, colour);
				this.Panel.SetColour(colour);
			}
		}
	}
}
