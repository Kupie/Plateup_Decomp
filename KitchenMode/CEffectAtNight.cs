using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001D1 RID: 465
	public struct CEffectAtNight : IEffectCondition, IAttachableProperty, IComponentData
	{
		// Token: 0x0400042C RID: 1068
		public bool DaytimeOnly;
	}
}
