using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000533 RID: 1331
	public interface IObjectView
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000FB2 RID: 4018
		GameObject GameObject { get; }

		// Token: 0x06000FB3 RID: 4019
		void Remove();

		// Token: 0x06000FB4 RID: 4020
		void Initialise();

		// Token: 0x06000FB5 RID: 4021
		void PerformUpdate();

		// Token: 0x06000FB6 RID: 4022
		void SetPosition(UpdateViewPositionData pos);

		// Token: 0x06000FB7 RID: 4023
		CPosition GetPosition();

		// Token: 0x06000FB8 RID: 4024
		void SetHeldItem(IObjectView held_item, int storage_index, bool is_tool);

		// Token: 0x06000FB9 RID: 4025
		void ParentDestroyed();

		// Token: 0x06000FBA RID: 4026
		void SetParent(Transform new_parent, bool set_active = true);

		// Token: 0x06000FBB RID: 4027
		T GetSubView<T>(bool skip_null_cache = false) where T : MonoBehaviour;
	}
}
