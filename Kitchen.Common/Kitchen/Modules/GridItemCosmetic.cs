using System;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200062C RID: 1580
	[Serializable]
	public struct GridItemCosmetic : IGridItem
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x000500FE File Offset: 0x0004E2FE
		public int SnapshotKey
		{
			get
			{
				return this.Cosmetic.ID;
			}
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x0005010B File Offset: 0x0004E30B
		public Texture2D GetSnapshot()
		{
			return PrefabSnapshot.GetCosmeticSnapshot(this.Cosmetic, 512, 512);
		}

		// Token: 0x0400107B RID: 4219
		public PlayerCosmetic Cosmetic;
	}
}
