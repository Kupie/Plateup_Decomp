using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001DC RID: 476
	public struct CQueueModifier : IEffectType, IAttachableProperty, IComponentData
	{
		// Token: 0x0400043F RID: 1087
		public Factor PatienceFactor;
	}
}
