using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000638 RID: 1592
	public abstract class GridMenu<TItem> : GridMenu
	{
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x000399F7 File Offset: 0x00037BF7
		protected virtual int RowLength
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		protected virtual int ColumnLength
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x0005086E File Offset: 0x0004EA6E
		protected int MaxPerGroup
		{
			get
			{
				return this.RowLength * this.ColumnLength;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x0005087D File Offset: 0x0004EA7D
		protected virtual float ElementWidth
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x0005087D File Offset: 0x0004EA7D
		protected virtual float ElementHeight
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x00050884 File Offset: 0x0004EA84
		protected virtual float Padding
		{
			get
			{
				return 0.1f;
			}
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0005088B File Offset: 0x0004EA8B
		protected virtual GridMenuElement GetPrefab()
		{
			return ModuleDirectory.Main.GetPrefab<GridMenuElement>();
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x00050897 File Offset: 0x0004EA97
		public GridMenu(List<TItem> items, Transform container, int player, bool has_back)
		{
			this.Container = container;
			this.Player = player;
			this.Panel = global::UnityEngine.Object.Instantiate<PanelElement>(ModuleDirectory.Main.GetPrefab<PanelElement>(), container, false);
			this.CreateElements(items, has_back);
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x000508D0 File Offset: 0x0004EAD0
		protected virtual void CreateElements(List<TItem> list, bool has_back)
		{
			GridMenuElement prefab = this.GetPrefab();
			this.Grid = new ModuleGrid
			{
				RowLength = this.RowLength,
				ColumnLength = this.ColumnLength,
				XSpacing = this.ElementWidth,
				YSpacing = this.ElementHeight,
				Padding = this.Padding
			};
			int num = this.MaxPerGroup - (has_back ? 1 : 0);
			if (has_back)
			{
				GridMenuElement gridMenuElement = global::UnityEngine.Object.Instantiate<GridMenuElement>(prefab, this.Container, false);
				gridMenuElement.OnActivate += base.RequestGoBack;
				gridMenuElement.SetAsBack();
				this.Grid.AddModule(gridMenuElement);
			}
			int num2 = 0;
			using (List<TItem>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TItem item = enumerator.Current;
					GridMenuElement gridMenuElement2 = global::UnityEngine.Object.Instantiate<GridMenuElement>(prefab, this.Container, false);
					this.SetupElement(item, gridMenuElement2);
					gridMenuElement2.OnActivate += delegate
					{
						this.OnSelect(item);
					};
					this.Grid.AddModule(gridMenuElement2);
					if (++num2 >= num)
					{
						break;
					}
				}
				goto IL_0146;
			}
			IL_011D:
			GridMenuElement gridMenuElement3 = global::UnityEngine.Object.Instantiate<GridMenuElement>(prefab, this.Container, false);
			gridMenuElement3.SetSelectable(false, false);
			this.Grid.AddModule(gridMenuElement3);
			num2++;
			IL_0146:
			if (num2 >= num)
			{
				this.Panel.SetTarget(this.Grid);
				this.Panel.SetColour(this.Player);
				return;
			}
			goto IL_011D;
		}

		// Token: 0x060013C7 RID: 5063
		protected abstract void SetupElement(TItem item, GridMenuElement element);

		// Token: 0x060013C8 RID: 5064
		protected abstract void OnSelect(TItem item);
	}
}
