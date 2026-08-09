using System;
using System.Collections.Generic;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000557 RID: 1367
	[MessagePackObject(false)]
	[Serializable]
	public class INetworkDataList
	{
		// Token: 0x04000DA8 RID: 3496
		[Key(0)]
		public List<INetworkData> data;
	}
}
