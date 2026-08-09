using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200001A RID: 26
	public struct CFillAtInterval : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400002E RID: 46
		public float IntervalSeconds;

		// Token: 0x0400002F RID: 47
		public int Amount;

		// Token: 0x04000030 RID: 48
		public float CurrentDurationSeconds;
	}
}
