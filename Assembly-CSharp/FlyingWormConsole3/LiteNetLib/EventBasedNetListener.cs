using System;
using System.Net;
using System.Net.Sockets;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200002B RID: 43
	public class EventBasedNetListener : INetEventListener, IDeliveryEventListener, INtpEventListener
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000F3 RID: 243 RVA: 0x0000606C File Offset: 0x0000426C
		// (remove) Token: 0x060000F4 RID: 244 RVA: 0x000060A4 File Offset: 0x000042A4
		public event EventBasedNetListener.OnPeerConnected PeerConnectedEvent;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000F5 RID: 245 RVA: 0x000060DC File Offset: 0x000042DC
		// (remove) Token: 0x060000F6 RID: 246 RVA: 0x00006114 File Offset: 0x00004314
		public event EventBasedNetListener.OnPeerDisconnected PeerDisconnectedEvent;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000F7 RID: 247 RVA: 0x0000614C File Offset: 0x0000434C
		// (remove) Token: 0x060000F8 RID: 248 RVA: 0x00006184 File Offset: 0x00004384
		public event EventBasedNetListener.OnNetworkError NetworkErrorEvent;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000F9 RID: 249 RVA: 0x000061BC File Offset: 0x000043BC
		// (remove) Token: 0x060000FA RID: 250 RVA: 0x000061F4 File Offset: 0x000043F4
		public event EventBasedNetListener.OnNetworkReceive NetworkReceiveEvent;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000FB RID: 251 RVA: 0x0000622C File Offset: 0x0000442C
		// (remove) Token: 0x060000FC RID: 252 RVA: 0x00006264 File Offset: 0x00004464
		public event EventBasedNetListener.OnNetworkReceiveUnconnected NetworkReceiveUnconnectedEvent;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000FD RID: 253 RVA: 0x0000629C File Offset: 0x0000449C
		// (remove) Token: 0x060000FE RID: 254 RVA: 0x000062D4 File Offset: 0x000044D4
		public event EventBasedNetListener.OnNetworkLatencyUpdate NetworkLatencyUpdateEvent;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060000FF RID: 255 RVA: 0x0000630C File Offset: 0x0000450C
		// (remove) Token: 0x06000100 RID: 256 RVA: 0x00006344 File Offset: 0x00004544
		public event EventBasedNetListener.OnConnectionRequest ConnectionRequestEvent;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000101 RID: 257 RVA: 0x0000637C File Offset: 0x0000457C
		// (remove) Token: 0x06000102 RID: 258 RVA: 0x000063B4 File Offset: 0x000045B4
		public event EventBasedNetListener.OnDeliveryEvent DeliveryEvent;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000103 RID: 259 RVA: 0x000063EC File Offset: 0x000045EC
		// (remove) Token: 0x06000104 RID: 260 RVA: 0x00006424 File Offset: 0x00004624
		public event EventBasedNetListener.OnNtpResponseEvent NtpResponseEvent;

		// Token: 0x06000105 RID: 261 RVA: 0x00006459 File Offset: 0x00004659
		public void ClearPeerConnectedEvent()
		{
			this.PeerConnectedEvent = null;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006462 File Offset: 0x00004662
		public void ClearPeerDisconnectedEvent()
		{
			this.PeerDisconnectedEvent = null;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000646B File Offset: 0x0000466B
		public void ClearNetworkErrorEvent()
		{
			this.NetworkErrorEvent = null;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006474 File Offset: 0x00004674
		public void ClearNetworkReceiveEvent()
		{
			this.NetworkReceiveEvent = null;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000647D File Offset: 0x0000467D
		public void ClearNetworkReceiveUnconnectedEvent()
		{
			this.NetworkReceiveUnconnectedEvent = null;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006486 File Offset: 0x00004686
		public void ClearNetworkLatencyUpdateEvent()
		{
			this.NetworkLatencyUpdateEvent = null;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000648F File Offset: 0x0000468F
		public void ClearConnectionRequestEvent()
		{
			this.ConnectionRequestEvent = null;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00006498 File Offset: 0x00004698
		public void ClearDeliveryEvent()
		{
			this.DeliveryEvent = null;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000064A1 File Offset: 0x000046A1
		public void ClearNtpResponseEvent()
		{
			this.NtpResponseEvent = null;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000064AA File Offset: 0x000046AA
		void INetEventListener.OnPeerConnected(NetPeer peer)
		{
			if (this.PeerConnectedEvent != null)
			{
				this.PeerConnectedEvent(peer);
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000064C0 File Offset: 0x000046C0
		void INetEventListener.OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
		{
			if (this.PeerDisconnectedEvent != null)
			{
				this.PeerDisconnectedEvent(peer, disconnectInfo);
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000064D7 File Offset: 0x000046D7
		void INetEventListener.OnNetworkError(IPEndPoint endPoint, SocketError socketErrorCode)
		{
			if (this.NetworkErrorEvent != null)
			{
				this.NetworkErrorEvent(endPoint, socketErrorCode);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000064EE File Offset: 0x000046EE
		void INetEventListener.OnNetworkReceive(NetPeer peer, NetPacketReader reader, DeliveryMethod deliveryMethod)
		{
			if (this.NetworkReceiveEvent != null)
			{
				this.NetworkReceiveEvent(peer, reader, deliveryMethod);
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00006506 File Offset: 0x00004706
		void INetEventListener.OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType)
		{
			if (this.NetworkReceiveUnconnectedEvent != null)
			{
				this.NetworkReceiveUnconnectedEvent(remoteEndPoint, reader, messageType);
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000651E File Offset: 0x0000471E
		void INetEventListener.OnNetworkLatencyUpdate(NetPeer peer, int latency)
		{
			if (this.NetworkLatencyUpdateEvent != null)
			{
				this.NetworkLatencyUpdateEvent(peer, latency);
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00006535 File Offset: 0x00004735
		void INetEventListener.OnConnectionRequest(ConnectionRequest request)
		{
			if (this.ConnectionRequestEvent != null)
			{
				this.ConnectionRequestEvent(request);
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000654B File Offset: 0x0000474B
		void IDeliveryEventListener.OnMessageDelivered(NetPeer peer, object userData)
		{
			if (this.DeliveryEvent != null)
			{
				this.DeliveryEvent(peer, userData);
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00006562 File Offset: 0x00004762
		void INtpEventListener.OnNtpResponse(NtpPacket packet)
		{
			if (this.NtpResponseEvent != null)
			{
				this.NtpResponseEvent(packet);
			}
		}

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x06000355 RID: 853
		public delegate void OnPeerConnected(NetPeer peer);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x06000359 RID: 857
		public delegate void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x0600035D RID: 861
		public delegate void OnNetworkError(IPEndPoint endPoint, SocketError socketError);

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x06000361 RID: 865
		public delegate void OnNetworkReceive(NetPeer peer, NetPacketReader reader, DeliveryMethod deliveryMethod);

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x06000365 RID: 869
		public delegate void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x06000369 RID: 873
		public delegate void OnNetworkLatencyUpdate(NetPeer peer, int latency);

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x0600036D RID: 877
		public delegate void OnConnectionRequest(ConnectionRequest request);

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x06000371 RID: 881
		public delegate void OnDeliveryEvent(NetPeer peer, object userData);

		// Token: 0x02000071 RID: 113
		// (Invoke) Token: 0x06000375 RID: 885
		public delegate void OnNtpResponseEvent(NtpPacket packet);
	}
}
