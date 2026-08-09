using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200008D RID: 141
	[CreateAssetMenu(fileName = "ItemGroup", menuName = "Kitchen/Item Group", order = 4)]
	public class ItemGroup : Item
	{
		// Token: 0x06000154 RID: 340 RVA: 0x00007AE9 File Offset: 0x00005CE9
		protected override void InitialiseDefaults()
		{
			base.InitialiseDefaults();
			this.DerivedSets = new List<ItemGroup.ItemSet>();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00007AFC File Offset: 0x00005CFC
		public override void SetupForGame()
		{
			base.SetupForGame();
			if (this.Sets == null)
			{
				this.Sets = new List<ItemGroup.ItemSet>();
			}
			this.DerivedSets = new List<ItemGroup.ItemSet>(this.Sets);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00007B28 File Offset: 0x00005D28
		private void PopulateRewards()
		{
			foreach (ItemGroup.ItemSet itemSet in this.DerivedSets)
			{
				using (List<Item>.Enumerator enumerator2 = itemSet.Items.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Item item = enumerator2.Current;
						if (!this.Rewards.Any((ItemGroup.ItemReward r) => r.Item == item))
						{
							this.Rewards.Add(new ItemGroup.ItemReward
							{
								Item = item
							});
						}
					}
				}
			}
		}

		// Token: 0x040002E7 RID: 743
		[SerializeField]
		private List<ItemGroup.ItemSet> Sets;

		// Token: 0x040002E8 RID: 744
		[NonSerialized]
		public List<ItemGroup.ItemSet> DerivedSets;

		// Token: 0x040002E9 RID: 745
		public bool CanContainSide;

		// Token: 0x040002EA RID: 746
		public bool ApplyProcessesToComponents;

		// Token: 0x040002EB RID: 747
		public bool AllowLooseComponentSplitting;

		// Token: 0x040002EC RID: 748
		public bool AutoCollapsing;

		// Token: 0x040002ED RID: 749
		public List<ItemGroup.ItemReward> Rewards = new List<ItemGroup.ItemReward>();

		// Token: 0x02000121 RID: 289
		[Serializable]
		public struct ItemSet
		{
			// Token: 0x040004F3 RID: 1267
			public List<Item> Items;

			// Token: 0x040004F4 RID: 1268
			public int Min;

			// Token: 0x040004F5 RID: 1269
			public int Max;

			// Token: 0x040004F6 RID: 1270
			public bool IsMandatory;

			// Token: 0x040004F7 RID: 1271
			public bool RequiresUnlock;

			// Token: 0x040004F8 RID: 1272
			public bool OrderingOnly;
		}

		// Token: 0x02000122 RID: 290
		[Serializable]
		public struct ItemReward
		{
			// Token: 0x040004F9 RID: 1273
			public Item Item;

			// Token: 0x040004FA RID: 1274
			public int RewardAmount;
		}
	}
}
