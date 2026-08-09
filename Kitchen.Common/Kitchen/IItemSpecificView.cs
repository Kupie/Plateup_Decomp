using System;
using KitchenData;

namespace Kitchen
{
	// Token: 0x020002B6 RID: 694
	public interface IItemSpecificView
	{
		// Token: 0x06000886 RID: 2182
		void PerformUpdate(int item_id, ItemList components, bool is_order = false);
	}
}
