using System;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000027 RID: 39
	public struct DisconnectInfo
	{
		// Token: 0x04000135 RID: 309
		public DisconnectReason Reason;

		// Token: 0x04000136 RID: 310
		public SocketError SocketErrorCode;

		// Token: 0x04000137 RID: 311
		public NetPacketReader AdditionalData;
	}
}
