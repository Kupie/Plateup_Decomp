using System;
using System.Collections.Generic;
using MessagePack;

namespace Kitchen
{
	// Token: 0x020003FF RID: 1023
	[MessagePackObject(false)]
	[Serializable]
	public struct InfoManagerResponseData : IResponseData, IViewResponseData
	{
		// Token: 0x04000A84 RID: 2692
		[Key(0)]
		public List<InfoManagerResponseUpdate> Updates;
	}
}
