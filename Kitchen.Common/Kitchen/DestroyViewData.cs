using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x0200056C RID: 1388
	[MessagePackObject(false)]
	[Serializable]
	public struct DestroyViewData : IViewData, IViewResponseData
	{
		// Token: 0x04000DEE RID: 3566
		[Key(0)]
		public bool PurgeCacheOnly;
	}
}
