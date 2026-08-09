using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002C6 RID: 710
	public class SequentialComponentItemView : SerializedMonoBehaviour, IItemSpecificView
	{
		// Token: 0x060008C2 RID: 2242 RVA: 0x000244B7 File Offset: 0x000226B7
		public void PerformUpdate(int item_id, ItemList components, bool is_order)
		{
			this.HideAll();
			if (is_order)
			{
				this.DrawAsSequential(components);
				return;
			}
			this.DrawAsWhole(components);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x000244D4 File Offset: 0x000226D4
		private void HideAll()
		{
			if (this.ComponentsContainer != null)
			{
				global::UnityEngine.Object.Destroy(this.ComponentsContainer);
			}
			this.ComponentsContainer = new GameObject();
			this.ComponentsContainer.transform.ParentTo(base.transform);
			foreach (ValueTuple<Item, GameObject> valueTuple in this.Items)
			{
				valueTuple.Item2.SetActive(false);
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00024564 File Offset: 0x00022764
		private void DrawAsWhole(ItemList components)
		{
			if (this.UseLinearMode)
			{
				int num = 0;
				using (ItemList.ItemComponentEnumerator itemComponentEnumerator = components.GetEnumerator())
				{
					while (itemComponentEnumerator.MoveNext())
					{
						int num2 = itemComponentEnumerator.Current;
						GameObject gameObject = this.CreatePrefab(num2);
						if (!(gameObject == null))
						{
							num++;
							gameObject.transform.position = this.FirstItem.position + (float)num * this.OffsetItem.localPosition;
						}
					}
					return;
				}
			}
			this.ClearLocations();
			foreach (int num3 in components)
			{
				Transform transform = this.FindLocationForItem(num3);
				if (!(transform == null))
				{
					GameObject gameObject2 = this.CreatePrefab(num3);
					if (!(gameObject2 == null))
					{
						gameObject2.transform.ParentTo(transform);
					}
				}
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0002466C File Offset: 0x0002286C
		private void ClearLocations()
		{
			foreach (ValueTuple<List<Item>, List<Transform>> valueTuple in this.Locations)
			{
				foreach (Transform transform in valueTuple.Item2)
				{
					if (transform.childCount != 0)
					{
						transform.RemoveChildren();
						transform.DetachChildren();
					}
				}
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00024708 File Offset: 0x00022908
		private Transform FindLocationForItem(int item)
		{
			foreach (ValueTuple<List<Item>, List<Transform>> valueTuple in this.Locations)
			{
				if (valueTuple.Item1.Select((Item i) => i.ID).Contains(item))
				{
					foreach (Transform transform in valueTuple.Item2)
					{
						if (transform.childCount <= 0)
						{
							return transform;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x000247D4 File Offset: 0x000229D4
		private void DrawAsSequential(ItemList components)
		{
			foreach (ValueTuple<Item, GameObject> valueTuple in this.Items)
			{
				valueTuple.Item2.SetActive(false);
			}
			foreach (int num in components)
			{
				foreach (ValueTuple<Item, GameObject> valueTuple2 in this.Items)
				{
					if (valueTuple2.Item1.ID == num)
					{
						valueTuple2.Item2.SetActive(true);
						return;
					}
				}
			}
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x000248B8 File Offset: 0x00022AB8
		private GameObject CreatePrefab(int item)
		{
			foreach (ValueTuple<Item, GameObject> valueTuple in this.ElementPrefabs)
			{
				if (valueTuple.Item1.ID == item)
				{
					GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(valueTuple.Item2);
					gameObject.transform.ParentTo(this.ComponentsContainer);
					gameObject.SetActive(true);
					return gameObject;
				}
			}
			return null;
		}

		// Token: 0x04000781 RID: 1921
		public bool UseLinearMode = true;

		// Token: 0x04000782 RID: 1922
		public List<ValueTuple<List<Item>, List<Transform>>> Locations = new List<ValueTuple<List<Item>, List<Transform>>>();

		// Token: 0x04000783 RID: 1923
		public Transform FirstItem;

		// Token: 0x04000784 RID: 1924
		public Transform OffsetItem;

		// Token: 0x04000785 RID: 1925
		public GameObject ComponentsContainer;

		// Token: 0x04000786 RID: 1926
		public List<ValueTuple<Item, GameObject>> Items = new List<ValueTuple<Item, GameObject>>();

		// Token: 0x04000787 RID: 1927
		public List<ValueTuple<Item, GameObject>> ElementPrefabs = new List<ValueTuple<Item, GameObject>>();
	}
}
