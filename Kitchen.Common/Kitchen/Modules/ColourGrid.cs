using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000621 RID: 1569
	public class ColourGrid : ModuleGrid
	{
		// Token: 0x14000017 RID: 23
		// (add) Token: 0x0600136B RID: 4971 RVA: 0x0004FC78 File Offset: 0x0004DE78
		// (remove) Token: 0x0600136C RID: 4972 RVA: 0x0004FCB0 File Offset: 0x0004DEB0
		public event Action<Color> OnColourSelect = delegate
		{
		};

		// Token: 0x0600136D RID: 4973 RVA: 0x0004FCE8 File Offset: 0x0004DEE8
		private static void BuildColours()
		{
			for (int i = 0; i < 20; i++)
			{
				ColourGrid._Colours.Add(Color.HSVToRGB(0.05f * (float)i, 0.75f, 0.75f));
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x0004FD23 File Offset: 0x0004DF23
		public static List<Color> Colours
		{
			get
			{
				if (ColourGrid._Colours == null || ColourGrid._Colours.Count == 0)
				{
					ColourGrid.BuildColours();
				}
				return ColourGrid._Colours;
			}
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x0004FD44 File Offset: 0x0004DF44
		public ColourGrid(Transform parent)
		{
			this.Padding = 0.2f;
			this.RowLength = 10;
			this.ColumnLength = 5;
			this.XSpacing = 0.2f;
			this.YSpacing = 0.2f;
			ColourSelectorElement prefab = ModuleDirectory.Main.GetPrefab<ColourSelectorElement>();
			using (List<Color>.Enumerator enumerator = ColourGrid.Colours.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Color c = enumerator.Current;
					ColourSelectorElement colourSelectorElement = global::UnityEngine.Object.Instantiate<ColourSelectorElement>(prefab, parent, true);
					colourSelectorElement.SetColour(c);
					colourSelectorElement.OnActivate += delegate
					{
						this.OnColourSelect(c);
					};
					base.AddModule(colourSelectorElement);
				}
			}
		}

		// Token: 0x0400106D RID: 4205
		public const int ColourWheelSteps = 20;

		// Token: 0x0400106E RID: 4206
		private static readonly List<Color> _Colours = new List<Color>();
	}
}
