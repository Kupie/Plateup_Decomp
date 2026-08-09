using System;

namespace Photon.Chat
{
	// Token: 0x02000016 RID: 22
	public enum ChatState
	{
		// Token: 0x040000B2 RID: 178
		Uninitialized,
		// Token: 0x040000B3 RID: 179
		ConnectingToNameServer,
		// Token: 0x040000B4 RID: 180
		ConnectedToNameServer,
		// Token: 0x040000B5 RID: 181
		Authenticating,
		// Token: 0x040000B6 RID: 182
		Authenticated,
		// Token: 0x040000B7 RID: 183
		DisconnectingFromNameServer,
		// Token: 0x040000B8 RID: 184
		ConnectingToFrontEnd,
		// Token: 0x040000B9 RID: 185
		ConnectedToFrontEnd,
		// Token: 0x040000BA RID: 186
		DisconnectingFromFrontEnd,
		// Token: 0x040000BB RID: 187
		QueuedComingFromFrontEnd,
		// Token: 0x040000BC RID: 188
		Disconnecting,
		// Token: 0x040000BD RID: 189
		Disconnected,
		// Token: 0x040000BE RID: 190
		ConnectWithFallbackProtocol
	}
}
