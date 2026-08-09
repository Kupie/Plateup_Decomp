using System;
using System.Collections.Generic;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000409 RID: 1033
	[MessagePackObject(false)]
	[Serializable]
	public struct InfoManagerViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<InfoManagerViewData>
	{
		// Token: 0x06000B95 RID: 2965 RVA: 0x000031ED File Offset: 0x000013ED
		public bool IsChangedFrom(InfoManagerViewData check)
		{
			return true;
		}

		// Token: 0x04000AAA RID: 2730
		[Key(0)]
		public List<InfoManagerPlayerDetail> Players;

		// Token: 0x04000AAB RID: 2731
		[Key(1)]
		public List<InfoManagerPeerDetail> Peers;
	}
}
