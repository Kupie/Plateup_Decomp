using System;
using Kitchen.NetworkSupport;

namespace Kitchen
{
	// Token: 0x020000ED RID: 237
	public struct NetworkPeerInformation
	{
		// Token: 0x04000247 RID: 583
		public string Name;

		// Token: 0x04000248 RID: 584
		public ConnectionType Connection;

		// Token: 0x04000249 RID: 585
		public INetworkTarget Target;
	}
}
