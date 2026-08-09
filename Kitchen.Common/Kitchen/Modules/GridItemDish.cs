using System;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200062D RID: 1581
	[Serializable]
	public struct GridItemDish : IGridItem
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06001392 RID: 5010 RVA: 0x00050122 File Offset: 0x0004E322
		public int SnapshotKey
		{
			get
			{
				return this.Dish.ID;
			}
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0005012F File Offset: 0x0004E32F
		public Texture2D GetSnapshot()
		{
			return PrefabSnapshot.GetSnapshot(this.Dish.IconPrefab, false);
		}

		// Token: 0x0400107C RID: 4220
		public Dish Dish;
	}
}
