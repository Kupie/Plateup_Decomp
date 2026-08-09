using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000A0 RID: 160
	public struct CDeskTarget : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000122 RID: 290
		public bool RequireUpgrade;

		// Token: 0x04000123 RID: 291
		public bool RequireCopyable;

		// Token: 0x04000124 RID: 292
		public bool RequireMakeFree;

		// Token: 0x04000125 RID: 293
		public float RetargetTime;

		// Token: 0x04000126 RID: 294
		[Header("Game")]
		public float NextTarget;

		// Token: 0x04000127 RID: 295
		public Entity Target;
	}
}
