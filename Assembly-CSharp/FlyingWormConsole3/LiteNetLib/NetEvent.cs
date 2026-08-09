using System;
using System.Net;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000039 RID: 57
	internal sealed class NetEvent
	{
		// Token: 0x0600013B RID: 315 RVA: 0x00006C88 File Offset: 0x00004E88
		public NetEvent(NetManager manager)
		{
			this.DataReader = new NetPacketReader(manager, this);
		}

		// Token: 0x04000171 RID: 369
		public NetEvent Next;

		// Token: 0x04000172 RID: 370
		public NetEvent.EType Type;

		// Token: 0x04000173 RID: 371
		public NetPeer Peer;

		// Token: 0x04000174 RID: 372
		public IPEndPoint RemoteEndPoint;

		// Token: 0x04000175 RID: 373
		public object UserData;

		// Token: 0x04000176 RID: 374
		public int Latency;

		// Token: 0x04000177 RID: 375
		public SocketError ErrorCode;

		// Token: 0x04000178 RID: 376
		public DisconnectReason DisconnectReason;

		// Token: 0x04000179 RID: 377
		public ConnectionRequest ConnectionRequest;

		// Token: 0x0400017A RID: 378
		public DeliveryMethod DeliveryMethod;

		// Token: 0x0400017B RID: 379
		public readonly NetPacketReader DataReader;

		// Token: 0x02000079 RID: 121
		public enum EType
		{
			// Token: 0x040002B9 RID: 697
			Connect,
			// Token: 0x040002BA RID: 698
			Disconnect,
			// Token: 0x040002BB RID: 699
			Receive,
			// Token: 0x040002BC RID: 700
			ReceiveUnconnected,
			// Token: 0x040002BD RID: 701
			Error,
			// Token: 0x040002BE RID: 702
			ConnectionLatencyUpdated,
			// Token: 0x040002BF RID: 703
			Broadcast,
			// Token: 0x040002C0 RID: 704
			ConnectionRequest,
			// Token: 0x040002C1 RID: 705
			MessageDelivered
		}
	}
}
