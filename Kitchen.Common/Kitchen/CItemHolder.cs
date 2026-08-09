using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000221 RID: 545
	public struct CItemHolder : IComponentData, IApplianceProperty, IAttachableProperty
	{
		// Token: 0x060006AA RID: 1706 RVA: 0x0001B9A0 File Offset: 0x00019BA0
		public static implicit operator CItemHolder(Entity e)
		{
			return new CItemHolder
			{
				HeldItem = e
			};
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0001B9BE File Offset: 0x00019BBE
		public static implicit operator Entity(CItemHolder h)
		{
			return h.HeldItem;
		}

		// Token: 0x040005AC RID: 1452
		public Entity HeldItem;
	}
}
