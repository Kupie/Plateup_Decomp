using System;
using KitchenData;

namespace Kitchen
{
	// Token: 0x020001FF RID: 511
	public struct ItemMergeCacheKey
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x0001B58B File Offset: 0x0001978B
		public ItemMergeCacheKey(int item1_id, int item2_id, ItemList item1_components, ItemList item2_components, MergeCondition c1, MergeCondition c2)
		{
			this.Item1Id = item1_id;
			this.Item2Id = item2_id;
			this.Item1Components = item1_components;
			this.Item2Components = item2_components;
			this.C1 = c1;
			this.C2 = c2;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0001B5BC File Offset: 0x000197BC
		public override bool Equals(object obj)
		{
			if (obj is ItemMergeCacheKey)
			{
				ItemMergeCacheKey itemMergeCacheKey = (ItemMergeCacheKey)obj;
				return this.Equals(itemMergeCacheKey);
			}
			return false;
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0001B5E4 File Offset: 0x000197E4
		public bool Equals(ItemMergeCacheKey other)
		{
			return this.Item1Id == other.Item1Id && this.Item2Id == other.Item2Id && this.Item1Components.Equals(other.Item1Components) && this.Item2Components.Equals(other.Item2Components) && this.C1 == other.C1 && this.C2 == other.C2;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0001B668 File Offset: 0x00019868
		public override int GetHashCode()
		{
			return (((((((((this.Item1Id * 397) ^ this.Item2Id) * 397) ^ this.Item1Components.GetHashCode()) * 397) ^ this.Item2Components.GetHashCode()) * 397) ^ (int)this.C1) * 397) ^ (int)this.C2;
		}

		// Token: 0x0400057A RID: 1402
		public int Item1Id;

		// Token: 0x0400057B RID: 1403
		public int Item2Id;

		// Token: 0x0400057C RID: 1404
		public ItemList Item1Components;

		// Token: 0x0400057D RID: 1405
		public ItemList Item2Components;

		// Token: 0x0400057E RID: 1406
		public MergeCondition C1;

		// Token: 0x0400057F RID: 1407
		public MergeCondition C2;
	}
}
