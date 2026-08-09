using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001B1 RID: 433
	public struct CNewShop : IComponentData
	{
		// Token: 0x04000436 RID: 1078
		public ShoppingTags Tags;

		// Token: 0x04000437 RID: 1079
		public bool IsFree;

		// Token: 0x04000438 RID: 1080
		public bool FixedLocation;

		// Token: 0x04000439 RID: 1081
		public Vector3 Location;

		// Token: 0x0400043A RID: 1082
		public bool StartOpen;
	}
}
