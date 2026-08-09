using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000AF RID: 175
	[CreateAssetMenu(fileName = "Seasonal Layout", menuName = "Kitchen/Seasonal Decoration Layout", order = 3)]
	public class SeasonalDecorationLayout : GameDataObject
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x000091F0 File Offset: 0x000073F0
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x04000387 RID: 903
		public Season SeasonActive;

		// Token: 0x04000388 RID: 904
		public List<SeasonalDecorationLayout.Decoration> Decorations = new List<SeasonalDecorationLayout.Decoration>();

		// Token: 0x04000389 RID: 905
		public List<SeasonalDecorationLayout.DecorOverride> DecorOverrides = new List<SeasonalDecorationLayout.DecorOverride>();

		// Token: 0x02000124 RID: 292
		public struct Decoration
		{
			// Token: 0x040004FC RID: 1276
			public Appliance Appliance;

			// Token: 0x040004FD RID: 1277
			public Vector3 Position;

			// Token: 0x040004FE RID: 1278
			public Vector3 Facing;
		}

		// Token: 0x02000125 RID: 293
		public struct DecorOverride
		{
			// Token: 0x040004FF RID: 1279
			public int RoomID;

			// Token: 0x04000500 RID: 1280
			public Decor Decor;
		}
	}
}
