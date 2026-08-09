using System;
using System.Collections.Generic;
using Kitchen.Layouts.Features;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000030 RID: 48
	[Node.CreateNodeMenuAttribute("Source/Features From Texture")]
	public class FeaturesFromTexture : LayoutModule
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x000050C0 File Offset: 0x000032C0
		public override void ActOn(LayoutBlueprint blueprint)
		{
			List<ValueTuple<int, int>> list = new List<ValueTuple<int, int>>
			{
				new ValueTuple<int, int>(1, 0),
				new ValueTuple<int, int>(0, 1)
			};
			Color[] pixels = this.SourceTexture.GetPixels();
			for (int i = 0; i < this.SourceTexture.width; i++)
			{
				for (int j = 0; j < this.SourceTexture.height; j++)
				{
					Color color = pixels[i + j * this.SourceTexture.width];
					if (color.a > 0f)
					{
						foreach (ValueTuple<int, int> valueTuple in list)
						{
							if (i + valueTuple.Item1 >= 0 && i + valueTuple.Item1 < this.SourceTexture.width && j + valueTuple.Item2 >= 0 && j + valueTuple.Item2 < this.SourceTexture.height)
							{
								Color color2 = pixels[i + valueTuple.Item1 + (j + valueTuple.Item2) * this.SourceTexture.width];
								if (!(color != color2) && blueprint[i, j].ID != blueprint[i + valueTuple.Item1, j + valueTuple.Item2].ID)
								{
									bool flag = false;
									foreach (FeaturesFromTexture.ColorFeature colorFeature in this.Map)
									{
										if (colorFeature.Color == color)
										{
											blueprint.Features.Add(new Feature(new LayoutPosition(i, j), new LayoutPosition(i + valueTuple.Item1, j + valueTuple.Item2), colorFeature.Feature));
											flag = true;
										}
									}
									if (!flag)
									{
										this.Map.Add(new FeaturesFromTexture.ColorFeature
										{
											Color = color,
											Feature = FeatureType.Generic
										});
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0400006D RID: 109
		public Texture2D SourceTexture;

		// Token: 0x0400006E RID: 110
		public List<FeaturesFromTexture.ColorFeature> Map;

		// Token: 0x0200006A RID: 106
		[Serializable]
		public struct ColorFeature
		{
			// Token: 0x040000F5 RID: 245
			public Color Color;

			// Token: 0x040000F6 RID: 246
			public FeatureType Feature;
		}
	}
}
