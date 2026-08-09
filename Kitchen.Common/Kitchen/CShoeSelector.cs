using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000351 RID: 849
	public struct CShoeSelector : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000901 RID: 2305
		public PlayerShoe Shoe;

		// Token: 0x04000902 RID: 2306
		public int Available;

		// Token: 0x04000903 RID: 2307
		public int Max;
	}
}
