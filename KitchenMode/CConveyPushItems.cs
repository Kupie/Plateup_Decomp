using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000074 RID: 116
	[Serializable]
	public struct CConveyPushItems : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000CD RID: 205
		public float Delay;

		// Token: 0x040000CE RID: 206
		public bool Push;

		// Token: 0x040000CF RID: 207
		public bool Grab;

		// Token: 0x040000D0 RID: 208
		public bool Reversed;

		// Token: 0x040000D1 RID: 209
		public bool GrabSpecificType;

		// Token: 0x040000D2 RID: 210
		[ReadOnly]
		public int SpecificType;

		// Token: 0x040000D3 RID: 211
		[ReadOnly]
		public ItemList SpecificComponents;

		// Token: 0x040000D4 RID: 212
		public bool IgnoreProcessingItems;

		// Token: 0x040000D5 RID: 213
		[ReadOnly]
		public float Progress;

		// Token: 0x040000D6 RID: 214
		[ReadOnly]
		public CConveyPushItems.ConveyState State;

		// Token: 0x02000075 RID: 117
		public enum ConveyState
		{
			// Token: 0x040000D8 RID: 216
			None,
			// Token: 0x040000D9 RID: 217
			Push,
			// Token: 0x040000DA RID: 218
			Grab
		}
	}
}
