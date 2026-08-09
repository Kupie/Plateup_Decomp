using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200006F RID: 111
	public struct CTakesDuration : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000BD RID: 189
		public float Total;

		// Token: 0x040000BE RID: 190
		public float Remaining;

		// Token: 0x040000BF RID: 191
		public bool Active;

		// Token: 0x040000C0 RID: 192
		public bool Manual;

		// Token: 0x040000C1 RID: 193
		public bool ManualNeedsEmptyHands;

		// Token: 0x040000C2 RID: 194
		public DurationToolType RelevantTool;

		// Token: 0x040000C3 RID: 195
		public InteractionMode Mode;

		// Token: 0x040000C4 RID: 196
		public bool RequiresRelease;

		// Token: 0x040000C5 RID: 197
		public bool PreserveProgress;

		// Token: 0x040000C6 RID: 198
		public bool IsInverse;

		// Token: 0x040000C7 RID: 199
		public bool IsLocked;

		// Token: 0x040000C8 RID: 200
		public float CurrentChange;
	}
}
