using System;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000043 RID: 67
	[MessagePackObject(false)]
	public struct CLocationChoice : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400004A RID: 74
		[Key(0)]
		public SaveState State;

		// Token: 0x0400004B RID: 75
		[Key(1)]
		public int Slot;

		// Token: 0x0400004C RID: 76
		[Key(2)]
		public int Setting;

		// Token: 0x0400004D RID: 77
		[Key(3)]
		public Seed Seed;

		// Token: 0x0400004E RID: 78
		[Key(4)]
		public int FranchiseTier;

		// Token: 0x0400004F RID: 79
		[Key(5)]
		public FixedString64 RestaurantName;

		// Token: 0x04000050 RID: 80
		[Key(6)]
		public FixedString64 RestaurantSafeName;

		// Token: 0x04000051 RID: 81
		[Key(7)]
		public int Day;

		// Token: 0x04000052 RID: 82
		[Key(8)]
		public int MainDish;

		// Token: 0x04000053 RID: 83
		[Key(9)]
		public int RunID;

		// Token: 0x04000054 RID: 84
		[Key(10)]
		public int RunHeat;
	}
}
