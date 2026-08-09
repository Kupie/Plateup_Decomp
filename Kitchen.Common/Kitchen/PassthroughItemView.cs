using System;
using System.Collections.Generic;
using KitchenData;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002C5 RID: 709
	public class PassthroughItemView : SerializedMonoBehaviour, IItemSpecificView
	{
		// Token: 0x060008C0 RID: 2240 RVA: 0x00024444 File Offset: 0x00022644
		public virtual void PerformUpdate(int item_id, ItemList components, bool is_order = false)
		{
			foreach (ItemGroupView itemGroupView in this.SubItems)
			{
				if (itemGroupView != null)
				{
					itemGroupView.PerformUpdate(item_id, components, false);
				}
			}
		}

		// Token: 0x04000780 RID: 1920
		[SerializeField]
		protected List<ItemGroupView> SubItems = new List<ItemGroupView>();
	}
}
