using System;
using MessagePack;

namespace Kitchen.Layouts.Features
{
	// Token: 0x0200003B RID: 59
	[MessagePackObject(false)]
	[Serializable]
	public class Feature
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00005D7B File Offset: 0x00003F7B
		public Feature(LayoutPosition tile1, LayoutPosition tile2, FeatureType type)
		{
			this.Tile1 = tile1;
			this.Tile2 = tile2;
			this.Type = type;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005D98 File Offset: 0x00003F98
		public Feature(Feature copy)
		{
			this.Tile1 = copy.Tile1;
			this.Tile2 = copy.Tile2;
			this.Type = copy.Type;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005DC4 File Offset: 0x00003FC4
		public Feature()
		{
		}

		// Token: 0x04000083 RID: 131
		[Key(0)]
		public LayoutPosition Tile1;

		// Token: 0x04000084 RID: 132
		[Key(1)]
		public LayoutPosition Tile2;

		// Token: 0x04000085 RID: 133
		[Key(2)]
		public FeatureType Type;
	}
}
