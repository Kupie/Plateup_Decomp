using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000A8 RID: 168
	public struct CGrantsExtraBlueprint : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400012D RID: 301
		public int ID;

		// Token: 0x0400012E RID: 302
		public bool IsFree;

		// Token: 0x0400012F RID: 303
		public bool CanBeDuplicated;
	}
}
