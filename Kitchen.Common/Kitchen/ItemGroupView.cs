using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KitchenData;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002B2 RID: 690
	public class ItemGroupView : SerializedMonoBehaviour, IItemSpecificView
	{
		// Token: 0x0600087C RID: 2172 RVA: 0x0002331C File Offset: 0x0002151C
		private void FillColourblindLabels()
		{
			if (this.ComponentLabels == null)
			{
				this.ComponentLabels = new List<ItemGroupView.ColourBlindLabel>();
			}
			foreach (ItemGroupView.ComponentGroup componentGroup in this.ComponentGroups)
			{
				this.ComponentLabels.Add(new ItemGroupView.ColourBlindLabel
				{
					Item = componentGroup.Item,
					Text = componentGroup.Item.name.Substring(0, 1)
				});
			}
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x000233B8 File Offset: 0x000215B8
		private void Start()
		{
			this.Setup();
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x000233C0 File Offset: 0x000215C0
		private void Setup()
		{
			this.DrawComponents = this.ComponentGroups.ToDictionary((ItemGroupView.ComponentGroup e) => e.Item.ID, (ItemGroupView.ComponentGroup e) => e);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0002341C File Offset: 0x0002161C
		public virtual void PerformUpdate(int item_id, ItemList components, bool is_order = false)
		{
			if (this.SubviewPrefab != null)
			{
				if (this.Subview == null)
				{
					this.Subview = global::UnityEngine.Object.Instantiate<GameObject>(this.SubviewPrefab).GetComponent<ItemGroupView>();
					Transform transform = this.Subview.transform;
					transform.parent = this.SubviewContainer.transform;
					transform.localScale = Vector3.one;
					transform.localPosition = Vector3.zero;
				}
				this.Subview.PerformUpdate(item_id, components, false);
			}
			if (this.DrawComponents == null)
			{
				this.Setup();
			}
			foreach (KeyValuePair<int, ItemGroupView.ComponentGroup> keyValuePair in this.DrawComponents)
			{
				if (keyValuePair.Value.Objects != null && keyValuePair.Value.Objects.Count > 0)
				{
					using (List<GameObject>.Enumerator enumerator2 = keyValuePair.Value.Objects.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							GameObject gameObject = enumerator2.Current;
							gameObject.SetActive(false);
						}
						continue;
					}
				}
				if (keyValuePair.Value.GameObject != null)
				{
					keyValuePair.Value.GameObject.SetActive(false);
				}
			}
			this.AddComponent(item_id);
			foreach (int num in components)
			{
				this.AddComponent(num);
			}
			if (this.ColourblindLabel != null && this.ComponentLabels != null)
			{
				if (!this.ForceNoColourblind)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (ItemGroupView.ColourBlindLabel colourBlindLabel in this.ComponentLabels)
					{
						foreach (int num2 in components)
						{
							if (colourBlindLabel.Item.ID == num2)
							{
								stringBuilder.Append(colourBlindLabel.Text);
							}
						}
					}
					this.ColourblindLabel.text = stringBuilder.ToString();
				}
				else
				{
					this.ColourblindLabel.text = "";
				}
			}
			if (this.ForceNoColourblind)
			{
				foreach (ColourBlindMode colourBlindMode in base.GetComponentsInChildren<ColourBlindMode>())
				{
					colourBlindMode.ShowInColourblindMode = false;
					colourBlindMode.ShowInNonColourblindMode = false;
				}
			}
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x000236E0 File Offset: 0x000218E0
		private void AddComponent(int id)
		{
			ItemGroupView.ComponentGroup componentGroup;
			if (this.DrawComponents.TryGetValue(id, out componentGroup))
			{
				if (componentGroup.Objects != null && componentGroup.Objects.Count > 0)
				{
					using (List<GameObject>.Enumerator enumerator = componentGroup.Objects.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GameObject gameObject = enumerator.Current;
							if (!gameObject.activeSelf)
							{
								gameObject.SetActive(true);
								if (!componentGroup.DrawAll)
								{
									break;
								}
							}
						}
						return;
					}
				}
				componentGroup.GameObject.SetActive(true);
			}
		}

		// Token: 0x0400073A RID: 1850
		public Dictionary<int, ItemGroupView.ComponentGroup> DrawComponents;

		// Token: 0x0400073B RID: 1851
		[SerializeField]
		private TextMeshPro ColourblindLabel;

		// Token: 0x0400073C RID: 1852
		[SerializeField]
		private GameObject SubviewPrefab;

		// Token: 0x0400073D RID: 1853
		[SerializeField]
		private GameObject SubviewContainer;

		// Token: 0x0400073E RID: 1854
		[SerializeField]
		public List<ItemGroupView.ComponentGroup> ComponentGroups;

		// Token: 0x0400073F RID: 1855
		[SerializeField]
		protected List<ItemGroupView.ColourBlindLabel> ComponentLabels = new List<ItemGroupView.ColourBlindLabel>();

		// Token: 0x04000740 RID: 1856
		public bool ForceNoColourblind;

		// Token: 0x04000741 RID: 1857
		public ItemGroupView Subview;

		// Token: 0x020002B3 RID: 691
		[Serializable]
		public struct ComponentGroup
		{
			// Token: 0x04000742 RID: 1858
			public Item Item;

			// Token: 0x04000743 RID: 1859
			public GameObject GameObject;

			// Token: 0x04000744 RID: 1860
			public List<GameObject> Objects;

			// Token: 0x04000745 RID: 1861
			public bool DrawAll;

			// Token: 0x04000746 RID: 1862
			[HideInInspector]
			public bool IsDrawing;

			// Token: 0x04000747 RID: 1863
			[HideInInspector]
			public bool ShouldDraw;
		}

		// Token: 0x020002B4 RID: 692
		[Serializable]
		public struct ColourBlindLabel
		{
			// Token: 0x04000748 RID: 1864
			public Item Item;

			// Token: 0x04000749 RID: 1865
			public string Text;
		}
	}
}
