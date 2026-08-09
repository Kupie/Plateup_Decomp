using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000026 RID: 38
	public enum DisconnectReason
	{
		// Token: 0x0400012A RID: 298
		ConnectionFailed,
		// Token: 0x0400012B RID: 299
		Timeout,
		// Token: 0x0400012C RID: 300
		HostUnreachable,
		// Token: 0x0400012D RID: 301
		NetworkUnreachable,
		// Token: 0x0400012E RID: 302
		RemoteConnectionClose,
		// Token: 0x0400012F RID: 303
		DisconnectPeerCalled,
		// Token: 0x04000130 RID: 304
		ConnectionRejected,
		// Token: 0x04000131 RID: 305
		InvalidProtocol,
		// Token: 0x04000132 RID: 306
		UnknownHost,
		// Token: 0x04000133 RID: 307
		Reconnect,
		// Token: 0x04000134 RID: 308
		PeerToPeerConnection
	}
}
