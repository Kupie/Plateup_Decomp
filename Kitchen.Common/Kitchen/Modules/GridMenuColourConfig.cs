using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000625 RID: 1573
	[CreateAssetMenu(fileName = "GridMenuColourConfig", menuName = "Kitchen/GridMenu/Colour")]
	public class GridMenuColourConfig : GridMenuConfig
	{
		// Token: 0x0600137F RID: 4991 RVA: 0x0004FF06 File Offset: 0x0004E106
		public override GridMenu Instantiate(Transform container, int player, bool has_back)
		{
			return new ColourGridMenu(this.Colours, container, player, has_back);
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x0004FF18 File Offset: 0x0004E118
		private void PopulateWithWheel(Color base_colour, int count = 32)
		{
			this.Colours.Clear();
			float num;
			float num2;
			float num3;
			Color.RGBToHSV(base_colour, out num, out num2, out num3);
			for (int i = 0; i < count; i++)
			{
				this.Colours.Add(Color.HSVToRGB((float)i / (float)count, num2, num3));
			}
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x0004FF60 File Offset: 0x0004E160
		private void PopulateWithManyWheels(List<Color> base_colours, int count = 7)
		{
			this.Colours.Clear();
			foreach (Color color in base_colours)
			{
				float num;
				float num2;
				float num3;
				Color.RGBToHSV(color, out num, out num2, out num3);
				for (int i = 0; i < count; i++)
				{
					this.Colours.Add(Color.HSVToRGB((float)i / (float)count, num2, num3));
				}
				this.Colours.Add(Color.black);
			}
		}

		// Token: 0x04001073 RID: 4211
		public List<Color> Colours;
	}
}
