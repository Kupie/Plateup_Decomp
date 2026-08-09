using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000084 RID: 132
	public struct CCausesSpills : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000F7 RID: 247
		public int ID;

		// Token: 0x040000F8 RID: 248
		public float Rate;

		// Token: 0x040000F9 RID: 249
		public bool OverwriteOtherMesses;
	}
}
