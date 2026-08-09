using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000203 RID: 515
	public struct CEffectCreator : IItemProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000581 RID: 1409
		public int Source;

		// Token: 0x04000582 RID: 1410
		public bool AffectTables;

		// Token: 0x04000583 RID: 1411
		public bool AllowMultiple;
	}
}
