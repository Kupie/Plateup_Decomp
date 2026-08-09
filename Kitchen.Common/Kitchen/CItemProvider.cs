using System;
using JetBrains.Annotations;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000019 RID: 25
	public struct CItemProvider : IApplianceProperty, IAttachableProperty, IComponentData, IAttachmentLogic
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00002D18 File Offset: 0x00000F18
		public static CItemProvider InfiniteItemProvider(int e)
		{
			CItemProvider citemProvider = default(CItemProvider);
			citemProvider.SetAsItem(e);
			return citemProvider;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002D36 File Offset: 0x00000F36
		public void SetAsItem(int id)
		{
			this.ProvidedItem = id;
			this.ProvidedComponents = new ItemList(id);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002D4C File Offset: 0x00000F4C
		public static CItemProvider EditorCreateProvider(Item i)
		{
			return new CItemProvider
			{
				Item = i.ID
			};
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002D6F File Offset: 0x00000F6F
		[Pure]
		public bool Matches(int id)
		{
			return this.ProvidedItem == id && this.ProvidedComponents.IsNonGroup;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002D87 File Offset: 0x00000F87
		[Pure]
		public bool HasAvailableItems()
		{
			return this.ProvidedItem != 0 && (this.Available >= 0 || this.Maximum <= 0);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002DAA File Offset: 0x00000FAA
		public int DefaultProvidedItem
		{
			get
			{
				return this.Item;
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002DB2 File Offset: 0x00000FB2
		public void Attach(EntityManager em, EntityCommandBuffer ecb, Entity e)
		{
			this.SetAsItem(this.Item);
			ecb.AddComponent<CItemProvider>(e, this);
		}

		// Token: 0x04000022 RID: 34
		[SerializeField]
		private int Item;

		// Token: 0x04000023 RID: 35
		public int Available;

		// Token: 0x04000024 RID: 36
		public int Maximum;

		// Token: 0x04000025 RID: 37
		public bool DirectInsertionOnly;

		// Token: 0x04000026 RID: 38
		public bool EmptyAtNight;

		// Token: 0x04000027 RID: 39
		public bool PreventReturns;

		// Token: 0x04000028 RID: 40
		public bool DestroyOnEmpty;

		// Token: 0x04000029 RID: 41
		public bool AutoGrabFromHolder;

		// Token: 0x0400002A RID: 42
		public bool AutoPlaceOnHolder;

		// Token: 0x0400002B RID: 43
		public bool AllowRefreshes;

		// Token: 0x0400002C RID: 44
		public int ProvidedItem;

		// Token: 0x0400002D RID: 45
		public ItemList ProvidedComponents;
	}
}
