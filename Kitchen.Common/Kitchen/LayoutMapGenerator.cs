using System;
using System.Runtime.CompilerServices;
using Kitchen.Layouts;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000302 RID: 770
	public static class LayoutMapGenerator
	{
		// Token: 0x0600094D RID: 2381 RVA: 0x00028EBC File Offset: 0x000270BC
		public static Texture2D GenerateFor(LayoutBlueprint blueprint, bool setShaderGlobal = true)
		{
			int num = 32;
			Bounds bounds = blueprint.GetBounds();
			LayoutMapGenerator.<>c__DisplayClass0_0 CS$<>8__locals1;
			CS$<>8__locals1.offset_x = (int)bounds.center.x - num / 2;
			CS$<>8__locals1.offset_y = (int)bounds.center.y - num / 2;
			CS$<>8__locals1.width = num;
			int num2 = num;
			Texture2D texture2D = new Texture2D(CS$<>8__locals1.width, num2)
			{
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};
			Color[] pixels = texture2D.GetPixels();
			for (int i = CS$<>8__locals1.offset_x; i < CS$<>8__locals1.offset_x + CS$<>8__locals1.width; i++)
			{
				for (int j = CS$<>8__locals1.offset_y; j < CS$<>8__locals1.offset_y + num2; j++)
				{
					Room room = blueprint[new Vector2((float)i, (float)j)];
					if (LayoutHelpers.IsInside(room))
					{
						pixels[LayoutMapGenerator.<GenerateFor>g__pixel|0_0(i, j, ref CS$<>8__locals1)] = new Color((float)room.ID * 0.05f + 0.025f, 0f, (float)room.Type * 0.05f + 0.025f);
					}
					else
					{
						pixels[LayoutMapGenerator.<GenerateFor>g__pixel|0_0(i, j, ref CS$<>8__locals1)] = new Color(0f, 1f, (float)room.Type * 0.05f + 0.025f);
					}
				}
			}
			texture2D.SetPixels(pixels);
			texture2D.Apply();
			if (setShaderGlobal)
			{
				Shader.SetGlobalTexture("_RoomLayout", texture2D);
			}
			return texture2D;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00029038 File Offset: 0x00027238
		[CompilerGenerated]
		internal static int <GenerateFor>g__pixel|0_0(int x, int y, ref LayoutMapGenerator.<>c__DisplayClass0_0 A_2)
		{
			return (y - A_2.offset_y) * A_2.width + (x - A_2.offset_x);
		}
	}
}
