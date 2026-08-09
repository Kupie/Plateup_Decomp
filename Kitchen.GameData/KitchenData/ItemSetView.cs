using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000023 RID: 35
	public class ItemSetView : DataView
	{
		// Token: 0x06000040 RID: 64 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void Initialise(GameData data)
		{
			base.Initialise(data);
			this.ItemGroups = new List<ItemGroupData>();
			foreach (ItemGroup itemGroup in data.Get<ItemGroup>().ToList<ItemGroup>())
			{
				List<ItemSetData> list = new List<ItemSetData>();
				foreach (ItemGroup.ItemSet itemSet in itemGroup.DerivedSets)
				{
					if (!itemSet.OrderingOnly)
					{
						ItemSetData itemSetData = default(ItemSetData);
						itemSetData.Items = itemSet.Items.Select((Item i) => i.ID).ToList<int>();
						itemSetData.Min = itemSet.Min;
						itemSetData.Max = itemSet.Max;
						itemSetData.IsMandatory = itemSet.IsMandatory;
						itemSetData.RequiresUnlock = itemSet.RequiresUnlock;
						ItemSetData itemSetData2 = itemSetData;
						list.Add(itemSetData2);
					}
				}
				this.ItemGroups.Add(new ItemGroupData
				{
					ID = itemGroup.ID,
					Sets = list,
					CanHaveSide = itemGroup.CanContainSide
				});
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003660 File Offset: 0x00001860
		public ItemGroupData GetGroupData(int id)
		{
			return this.ItemGroups.First((ItemGroupData e) => e.ID == id);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003694 File Offset: 0x00001894
		public Satisfaction IsSetSatisfied(ItemSetData item_set, ItemList items, ref List<bool> used)
		{
			int num = 0;
			foreach (int num2 in item_set.Items)
			{
				for (int i = 0; i < items.Count; i++)
				{
					if (!used[i] && num2 == items[i])
					{
						used[i] = true;
						num++;
						break;
					}
				}
				if (num > item_set.Max)
				{
					return Satisfaction.Impossible;
				}
			}
			if (num >= item_set.Min)
			{
				return Satisfaction.Correct;
			}
			if (!item_set.IsMandatory)
			{
				return Satisfaction.Partial;
			}
			return Satisfaction.Impossible;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003740 File Offset: 0x00001940
		public Satisfaction IsGroupSatisfied(ItemGroupData group, ItemList items)
		{
			this.TempUsed.Fill(items.Count, false);
			Satisfaction satisfaction = Satisfaction.Correct;
			foreach (ItemSetData itemSetData in group.Sets)
			{
				Satisfaction satisfaction2 = this.IsSetSatisfied(itemSetData, items, ref this.TempUsed);
				if (satisfaction2 == Satisfaction.Impossible)
				{
					satisfaction = Satisfaction.Impossible;
				}
				if (satisfaction2 == Satisfaction.Partial && satisfaction == Satisfaction.Correct)
				{
					satisfaction = Satisfaction.Partial;
				}
			}
			for (int i = 0; i < this.TempUsed.Count; i++)
			{
				Item item;
				if (!this.TempUsed[i] && this.Data.TryGet<Item>(items[i], out item, true) && item.IsMergeableSide && group.CanHaveSide)
				{
					this.TempUsed[i] = true;
					break;
				}
			}
			using (List<bool>.Enumerator enumerator2 = this.TempUsed.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (!enumerator2.Current)
					{
						return Satisfaction.Impossible;
					}
				}
			}
			return satisfaction;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003860 File Offset: 0x00001A60
		public Satisfaction IsValidGroup(ItemList items, out int group_id)
		{
			group_id = 0;
			foreach (ItemGroupData itemGroupData in this.ItemGroups)
			{
				Satisfaction satisfaction = this.IsGroupSatisfied(itemGroupData, items);
				if (satisfaction == Satisfaction.Partial)
				{
					group_id = itemGroupData.ID;
				}
				if (satisfaction == Satisfaction.Correct)
				{
					group_id = itemGroupData.ID;
					return satisfaction;
				}
			}
			if (group_id != 0)
			{
				return Satisfaction.Partial;
			}
			return Satisfaction.Impossible;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000038DC File Offset: 0x00001ADC
		public ItemList GetRandomConfiguration(int group, HashSet<int> available_ingredients, bool allow_any = false)
		{
			ItemGroup itemGroup;
			if (!this.Data.TryGet<ItemGroup>(group, out itemGroup, false))
			{
				return default(ItemList);
			}
			List<ItemGroup.ItemSet> derivedSets = itemGroup.DerivedSets;
			ItemList itemList = default(ItemList);
			using (List<ItemGroup.ItemSet>.Enumerator enumerator = derivedSets.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemGroup.ItemSet set = enumerator.Current;
					int num = global::UnityEngine.Random.Range(set.Min, set.Max + 1);
					foreach (Item item in from s in set.Items
						where (!set.RequiresUnlock | allow_any) || available_ingredients.Contains(s.ID)
						orderby global::UnityEngine.Random.value
						select s)
					{
						if (num <= 0)
						{
							break;
						}
						itemList.Add(item.ID);
						num--;
					}
				}
			}
			return itemList;
		}

		// Token: 0x040000F1 RID: 241
		private List<ItemGroupData> ItemGroups;

		// Token: 0x040000F2 RID: 242
		private List<bool> TempUsed = new List<bool>();
	}
}
