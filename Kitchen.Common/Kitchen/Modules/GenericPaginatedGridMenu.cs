using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000632 RID: 1586
	public class GenericPaginatedGridMenu : GenericGridMenu
	{
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600139E RID: 5022 RVA: 0x00046B47 File Offset: 0x00044D47
		protected override int RowLength
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600139F RID: 5023 RVA: 0x000031ED File Offset: 0x000013ED
		protected override int ColumnLength
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x00050247 File Offset: 0x0004E447
		public GenericPaginatedGridMenu(List<IGridItem> items, Transform container, int player, bool has_back)
			: base(items, container, player, has_back)
		{
			this.Items = items;
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x0005025C File Offset: 0x0004E45C
		protected void ChangePage(int offset)
		{
			this.CurrentIndex += offset;
			this.CurrentIndex = Mathf.Clamp(this.CurrentIndex, 0, this.Items.Count - 1);
			this.CreateElements(this.Items, false);
			ValueTuple<int, bool, bool, int> indices = this.GetIndices();
			bool item = indices.Item2;
			bool item2 = indices.Item3;
			if (this.Grid.Modules.Count > 0)
			{
				if (offset > 0 && !item2)
				{
					this.Grid.Select(this.Grid.Modules[this.Grid.Modules.Count - 1].Module);
					return;
				}
				if (offset < 0 && !item)
				{
					this.Grid.Select(this.Grid.Modules[0].Module);
				}
			}
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x00050330 File Offset: 0x0004E530
		[return: TupleElementNames(new string[] { "total", "is_first", "is_back", "final" })]
		protected ValueTuple<int, bool, bool, int> GetIndices()
		{
			int num = base.MaxPerGroup - 2;
			bool flag = this.CurrentIndex == 0;
			bool flag2 = this.Items.Count < this.CurrentIndex + num;
			int num2 = Mathf.Min(this.Items.Count, this.CurrentIndex + num);
			return new ValueTuple<int, bool, bool, int>(num, flag, flag2, num2);
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x00050388 File Offset: 0x0004E588
		protected override void CreateElements(List<IGridItem> list, bool has_back)
		{
			this.Items = list;
			GridMenuElement prefab = this.GetPrefab();
			ModuleGrid grid = this.Grid;
			if (grid != null)
			{
				grid.Destroy();
			}
			this.Grid = new ModuleGrid
			{
				RowLength = this.RowLength,
				ColumnLength = this.ColumnLength,
				XSpacing = this.ElementWidth,
				YSpacing = this.ElementHeight,
				Padding = this.Padding
			};
			ValueTuple<int, bool, bool, int> indices = this.GetIndices();
			int total_icons = indices.Item1;
			bool item4 = indices.Item2;
			bool item2 = indices.Item3;
			int item3 = indices.Item4;
			GridMenuElement gridMenuElement = global::UnityEngine.Object.Instantiate<GridMenuElement>(prefab, this.Container, false);
			if (!item4)
			{
				gridMenuElement.OnActivate += delegate
				{
					this.ChangePage(-total_icons);
				};
			}
			gridMenuElement.SetAsBack();
			gridMenuElement.SetVisible(!item4);
			gridMenuElement.SetSelectable(!item4, false);
			this.Grid.AddModule(gridMenuElement);
			int i = 0;
			for (int j = this.CurrentIndex; j < item3; j++)
			{
				IGridItem item = list[j];
				GridMenuElement gridMenuElement2 = global::UnityEngine.Object.Instantiate<GridMenuElement>(prefab, this.Container, false);
				this.SetupElement(item, gridMenuElement2);
				gridMenuElement2.OnActivate += delegate
				{
					this.OnSelect(item);
				};
				this.Grid.AddModule(gridMenuElement2);
				i++;
			}
			while (i < total_icons)
			{
				GridMenuElement gridMenuElement3 = global::UnityEngine.Object.Instantiate<GridMenuElement>(prefab, this.Container, false);
				gridMenuElement3.SetSelectable(false, false);
				this.Grid.AddModule(gridMenuElement3);
				i++;
			}
			GridMenuElement gridMenuElement4 = global::UnityEngine.Object.Instantiate<GridMenuElement>(prefab, this.Container, false);
			if (!item2)
			{
				gridMenuElement4.OnActivate += delegate
				{
					this.ChangePage(total_icons);
				};
			}
			gridMenuElement4.SetAsNext();
			gridMenuElement4.SetVisible(!item2);
			gridMenuElement4.SetSelectable(!item2, false);
			this.Grid.AddModule(gridMenuElement4);
			this.Panel.SetTarget(this.Grid);
			this.Panel.SetColour(this.Player);
		}

		// Token: 0x0400107E RID: 4222
		public int CurrentIndex;

		// Token: 0x0400107F RID: 4223
		public List<IGridItem> Items;
	}
}
