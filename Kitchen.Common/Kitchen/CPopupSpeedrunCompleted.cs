using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000139 RID: 313
	[MessagePackObject(false)]
	[Serializable]
	public struct CPopupSpeedrunCompleted : IManagedPopupData, IComponentData
	{
		// Token: 0x04000331 RID: 817
		[Key(0)]
		public int ThisRunMilliseconds;

		// Token: 0x04000332 RID: 818
		[Key(1)]
		public int PreviousBestMilliseconds;
	}
}
