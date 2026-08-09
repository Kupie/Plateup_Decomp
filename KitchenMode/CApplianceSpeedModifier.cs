using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001D7 RID: 471
	public struct CApplianceSpeedModifier : IEffectType, IAttachableProperty, IComponentData
	{
		// Token: 0x0400042F RID: 1071
		public bool AffectsAllProcesses;

		// Token: 0x04000430 RID: 1072
		public int Process;

		// Token: 0x04000431 RID: 1073
		public float Speed;

		// Token: 0x04000432 RID: 1074
		public float BadSpeed;
	}
}
