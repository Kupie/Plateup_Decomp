using System;
using System.Collections.Generic;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000032 RID: 50
	[Node.CreateNodeMenuAttribute("Source/New From Texture")]
	public class NewFromTexture : LayoutModule
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00005454 File Offset: 0x00003654
		protected override LayoutBlueprint Generate()
		{
			LayoutBlueprint @new = LayoutBlueprint.New;
			this.ActOn(@new);
			return @new;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005470 File Offset: 0x00003670
		public override void ActOn(LayoutBlueprint blueprint)
		{
			blueprint.Features.Clear();
			blueprint.Tiles.Clear();
			Color[] pixels = this.SourceTexture.GetPixels();
			for (int i = 0; i < this.SourceTexture.width; i++)
			{
				for (int j = 0; j < this.SourceTexture.height; j++)
				{
					Color color = pixels[i + j * this.SourceTexture.width];
					bool flag = false;
					foreach (NewFromTexture.ColorRoom colorRoom in this.Map)
					{
						if (colorRoom.Color == color)
						{
							blueprint[i, j] = colorRoom.Room;
							flag = true;
						}
					}
					if (!flag)
					{
						this.Map.Add(new NewFromTexture.ColorRoom
						{
							Color = color,
							Room = Room.New
						});
					}
				}
			}
		}

		// Token: 0x04000070 RID: 112
		public Texture2D SourceTexture;

		// Token: 0x04000071 RID: 113
		public List<NewFromTexture.ColorRoom> Map;

		// Token: 0x0200006B RID: 107
		[Serializable]
		public struct ColorRoom
		{
			// Token: 0x040000F7 RID: 247
			public Color Color;

			// Token: 0x040000F8 RID: 248
			public Room Room;
		}
	}
}
