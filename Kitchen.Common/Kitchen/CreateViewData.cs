using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000562 RID: 1378
	[MessagePackObject(false)]
	[Serializable]
	public struct CreateViewData : IViewData, IViewResponseData
	{
		// Token: 0x04000DCE RID: 3534
		[Key(0)]
		public ViewType ViewType;

		// Token: 0x04000DCF RID: 3535
		[Key(1)]
		public ViewMode ViewMode;

		// Token: 0x04000DD0 RID: 3536
		[Key(2)]
		public bool IsRedraw;
	}
}
