using System;
using System.Net;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000028 RID: 40
	public interface INetEventListener
	{
		// Token: 0x060000EA RID: 234
		void OnPeerConnected(NetPeer peer);

		// Token: 0x060000EB RID: 235
		void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo);

		// Token: 0x060000EC RID: 236
		void OnNetworkError(IPEndPoint endPoint, SocketError socketError);

		// Token: 0x060000ED RID: 237
		void OnNetworkReceive(NetPeer peer, NetPacketReader reader, DeliveryMethod deliveryMethod);

		// Token: 0x060000EE RID: 238
		void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType);

		// Token: 0x060000EF RID: 239
		void OnNetworkLatencyUpdate(NetPeer peer, int latency);

		// Token: 0x060000F0 RID: 240
		void OnConnectionRequest(ConnectionRequest request);
	}
}
