using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000473 RID: 1139
	public class SnapshotTexture
	{
		// Token: 0x06000C89 RID: 3209 RVA: 0x00038FD4 File Offset: 0x000371D4
		public SnapshotTexture(Texture2D texture, float xscale, float yscale)
		{
			this.Snapshot = texture;
			this.XScale = xscale;
			this.YScale = yscale;
			this.Pixels = texture.GetPixels();
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00039000 File Offset: 0x00037200
		public ValueTuple<int, int> GetCoord(float x, float y)
		{
			return new ValueTuple<int, int>((int)((0.5f + x / this.XScale / 2f) * (float)this.Snapshot.width), (int)((0.5f + y / this.YScale / 2f) * (float)this.Snapshot.height));
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00039058 File Offset: 0x00037258
		public Color Get(float x, float y)
		{
			ValueTuple<int, int> coord = this.GetCoord(x, y);
			int item = coord.Item1;
			int item2 = coord.Item2;
			if (item < 0 || item >= this.Snapshot.width || item2 < 0 || item2 >= this.Snapshot.height)
			{
				return Color.black;
			}
			return this.Pixels[item + this.Snapshot.width * item2];
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x000390C0 File Offset: 0x000372C0
		public float Test(float x, float y)
		{
			ValueTuple<int, int> coord = this.GetCoord(x, y);
			int item = coord.Item1;
			int item2 = coord.Item2;
			if (item < 0 || item >= this.Snapshot.width || item2 < 0 || item2 >= this.Snapshot.height)
			{
				return 0f;
			}
			return this.Pixels[item + this.Snapshot.width * item2].r;
		}

		// Token: 0x04000BD4 RID: 3028
		public Texture2D Snapshot;

		// Token: 0x04000BD5 RID: 3029
		public float XScale;

		// Token: 0x04000BD6 RID: 3030
		public float YScale;

		// Token: 0x04000BD7 RID: 3031
		public Color[] Pixels;
	}
}
