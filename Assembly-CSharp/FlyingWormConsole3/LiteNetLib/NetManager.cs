using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using FlyingWormConsole3.LiteNetLib.Layers;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200003A RID: 58
	public class NetManager : IEnumerable<NetPeer>, IEnumerable
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00006C9D File Offset: 0x00004E9D
		public bool IsRunning
		{
			get
			{
				return this._socket.IsRunning;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00006CAC File Offset: 0x00004EAC
		public int LocalPort
		{
			get
			{
				return this._socket.LocalPort;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00006CB9 File Offset: 0x00004EB9
		public NetPeer FirstPeer
		{
			get
			{
				return this._headPeer;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00006CC3 File Offset: 0x00004EC3
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00006CCB File Offset: 0x00004ECB
		public byte ChannelsCount
		{
			get
			{
				return this._channelsCount;
			}
			set
			{
				if (value < 1 || value > 64)
				{
					throw new ArgumentException("Channels count must be between 1 and 64");
				}
				this._channelsCount = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00006CE8 File Offset: 0x00004EE8
		public List<NetPeer> ConnectedPeerList
		{
			get
			{
				this.GetPeersNonAlloc(this._connectedPeerListCache, ConnectionState.Connected);
				return this._connectedPeerListCache;
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00006CFD File Offset: 0x00004EFD
		public NetPeer GetPeerById(int id)
		{
			return this._peersArray[id];
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00006D07 File Offset: 0x00004F07
		public int ConnectedPeersCount
		{
			get
			{
				return this._connectedPeersCount;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00006D11 File Offset: 0x00004F11
		public int ExtraPacketSizeForLayer
		{
			get
			{
				if (this._extraPacketLayer == null)
				{
					return 0;
				}
				return this._extraPacketLayer.ExtraPacketSizeForLayer;
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00006D28 File Offset: 0x00004F28
		private bool TryGetPeer(IPEndPoint endPoint, out NetPeer peer)
		{
			this._peersLock.EnterReadLock();
			bool flag = this._peersDict.TryGetValue(endPoint, out peer);
			this._peersLock.ExitReadLock();
			return flag;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006D50 File Offset: 0x00004F50
		private void AddPeer(NetPeer peer)
		{
			this._peersLock.EnterWriteLock();
			if (this._headPeer != null)
			{
				peer.NextPeer = this._headPeer;
				this._headPeer.PrevPeer = peer;
			}
			this._headPeer = peer;
			this._peersDict.Add(peer.EndPoint, peer);
			if (peer.Id >= this._peersArray.Length)
			{
				int num = this._peersArray.Length * 2;
				while (peer.Id >= num)
				{
					num *= 2;
				}
				Array.Resize<NetPeer>(ref this._peersArray, num);
			}
			this._peersArray[peer.Id] = peer;
			this._peersLock.ExitWriteLock();
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006DFA File Offset: 0x00004FFA
		private void RemovePeer(NetPeer peer)
		{
			this._peersLock.EnterWriteLock();
			this.RemovePeerInternal(peer);
			this._peersLock.ExitWriteLock();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006E1C File Offset: 0x0000501C
		private void RemovePeerInternal(NetPeer peer)
		{
			if (!this._peersDict.Remove(peer.EndPoint))
			{
				return;
			}
			if (peer == this._headPeer)
			{
				this._headPeer = peer.NextPeer;
			}
			if (peer.PrevPeer != null)
			{
				peer.PrevPeer.NextPeer = peer.NextPeer;
			}
			if (peer.NextPeer != null)
			{
				peer.NextPeer.PrevPeer = peer.PrevPeer;
			}
			peer.PrevPeer = null;
			this._peersArray[peer.Id] = null;
			Queue<int> peerIds = this._peerIds;
			lock (peerIds)
			{
				this._peerIds.Enqueue(peer.Id);
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006EE8 File Offset: 0x000050E8
		public NetManager(INetEventListener listener, PacketLayerBase extraPacketLayer = null)
		{
			this._socket = new NetSocket(this);
			this._netEventListener = listener;
			this._deliveryEventListener = listener as IDeliveryEventListener;
			this._ntpEventListener = listener as INtpEventListener;
			this._netEventsQueue = new Queue<NetEvent>();
			this.NetPacketPool = new NetPacketPool();
			this.NatPunchModule = new NatPunchModule(this._socket);
			this.Statistics = new NetStatistics();
			this._connectedPeerListCache = new List<NetPeer>();
			this._peersDict = new Dictionary<IPEndPoint, NetPeer>(new NetManager.IPEndPointComparer());
			this._requestsDict = new Dictionary<IPEndPoint, ConnectionRequest>(new NetManager.IPEndPointComparer());
			this._ntpRequests = new Dictionary<IPEndPoint, NtpRequest>(new NetManager.IPEndPointComparer());
			this._peersLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
			this._peerIds = new Queue<int>();
			this._peersArray = new NetPeer[32];
			this._extraPacketLayer = extraPacketLayer;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000702C File Offset: 0x0000522C
		internal void ConnectionLatencyUpdated(NetPeer fromPeer, int latency)
		{
			this.CreateEvent(NetEvent.EType.ConnectionLatencyUpdated, fromPeer, null, SocketError.Success, latency, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000704C File Offset: 0x0000524C
		internal void MessageDelivered(NetPeer fromPeer, object userData)
		{
			if (this._deliveryEventListener != null)
			{
				this.CreateEvent(NetEvent.EType.MessageDelivered, fromPeer, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, userData);
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00007071 File Offset: 0x00005271
		internal int SendRawAndRecycle(NetPacket packet, IPEndPoint remoteEndPoint)
		{
			int num = this.SendRaw(packet.RawData, 0, packet.Size, remoteEndPoint);
			this.NetPacketPool.Recycle(packet);
			return num;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00007093 File Offset: 0x00005293
		internal int SendRaw(NetPacket packet, IPEndPoint remoteEndPoint)
		{
			return this.SendRaw(packet.RawData, 0, packet.Size, remoteEndPoint);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000070AC File Offset: 0x000052AC
		internal int SendRaw(byte[] message, int start, int length, IPEndPoint remoteEndPoint)
		{
			if (!this._socket.IsRunning)
			{
				return 0;
			}
			SocketError socketError = SocketError.Success;
			int num2;
			if (this._extraPacketLayer != null)
			{
				NetPacket packet = this.NetPacketPool.GetPacket(length + this._extraPacketLayer.ExtraPacketSizeForLayer);
				Buffer.BlockCopy(message, start, packet.RawData, 0, length);
				int num = 0;
				this._extraPacketLayer.ProcessOutBoundPacket(remoteEndPoint, ref packet.RawData, ref num, ref length);
				num2 = this._socket.SendTo(packet.RawData, num, length, remoteEndPoint, ref socketError);
				this.NetPacketPool.Recycle(packet);
			}
			else
			{
				num2 = this._socket.SendTo(message, start, length, remoteEndPoint, ref socketError);
			}
			if (socketError == SocketError.MessageSize)
			{
				return -1;
			}
			if (socketError == SocketError.NetworkUnreachable || socketError == SocketError.HostUnreachable)
			{
				NetPeer netPeer;
				if (this.DisconnectOnUnreachable && this.TryGetPeer(remoteEndPoint, out netPeer))
				{
					this.DisconnectPeerForce(netPeer, (socketError == SocketError.HostUnreachable) ? DisconnectReason.HostUnreachable : DisconnectReason.NetworkUnreachable, socketError, null);
				}
				this.CreateEvent(NetEvent.EType.Error, null, remoteEndPoint, socketError, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
				return -1;
			}
			if (num2 <= 0)
			{
				return 0;
			}
			if (this.EnableStatistics)
			{
				this.Statistics.IncrementPacketsSent();
				this.Statistics.AddBytesSent((long)length);
			}
			return num2;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000071D0 File Offset: 0x000053D0
		internal void DisconnectPeerForce(NetPeer peer, DisconnectReason reason, SocketError socketErrorCode, NetPacket eventData)
		{
			this.DisconnectPeer(peer, reason, socketErrorCode, true, null, 0, 0, eventData);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000071EC File Offset: 0x000053EC
		private void DisconnectPeer(NetPeer peer, DisconnectReason reason, SocketError socketErrorCode, bool force, byte[] data, int start, int count, NetPacket eventData)
		{
			ShutdownResult shutdownResult = peer.Shutdown(data, start, count, force);
			if (shutdownResult == ShutdownResult.None)
			{
				return;
			}
			if (shutdownResult == ShutdownResult.WasConnected)
			{
				Interlocked.Decrement(ref this._connectedPeersCount);
			}
			Thread.MemoryBarrier();
			this.CreateEvent(NetEvent.EType.Disconnect, peer, null, socketErrorCode, 0, reason, null, DeliveryMethod.Unreliable, eventData, null);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00007234 File Offset: 0x00005434
		private void CreateEvent(NetEvent.EType type, NetPeer peer = null, IPEndPoint remoteEndPoint = null, SocketError errorCode = SocketError.Success, int latency = 0, DisconnectReason disconnectReason = DisconnectReason.ConnectionFailed, ConnectionRequest connectionRequest = null, DeliveryMethod deliveryMethod = DeliveryMethod.Unreliable, NetPacket readerSource = null, object userData = null)
		{
			bool flag = this.UnsyncedEvents;
			if (type == NetEvent.EType.Connect)
			{
				Interlocked.Increment(ref this._connectedPeersCount);
			}
			else if (type == NetEvent.EType.MessageDelivered)
			{
				flag = this.UnsyncedDeliveryEvent;
			}
			object eventLock = this._eventLock;
			NetEvent netEvent;
			lock (eventLock)
			{
				netEvent = this._netEventPoolHead;
				if (netEvent == null)
				{
					netEvent = new NetEvent(this);
				}
				else
				{
					this._netEventPoolHead = netEvent.Next;
				}
			}
			netEvent.Type = type;
			netEvent.DataReader.SetSource(readerSource, (readerSource == null) ? 0 : readerSource.GetHeaderSize());
			netEvent.Peer = peer;
			netEvent.RemoteEndPoint = remoteEndPoint;
			netEvent.Latency = latency;
			netEvent.ErrorCode = errorCode;
			netEvent.DisconnectReason = disconnectReason;
			netEvent.ConnectionRequest = connectionRequest;
			netEvent.DeliveryMethod = deliveryMethod;
			netEvent.UserData = userData;
			if (flag || this._manualMode)
			{
				this.ProcessEvent(netEvent);
				return;
			}
			Queue<NetEvent> netEventsQueue = this._netEventsQueue;
			lock (netEventsQueue)
			{
				this._netEventsQueue.Enqueue(netEvent);
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000735C File Offset: 0x0000555C
		private void ProcessEvent(NetEvent evt)
		{
			bool isNull = evt.DataReader.IsNull;
			switch (evt.Type)
			{
			case NetEvent.EType.Connect:
				this._netEventListener.OnPeerConnected(evt.Peer);
				break;
			case NetEvent.EType.Disconnect:
			{
				DisconnectInfo disconnectInfo = new DisconnectInfo
				{
					Reason = evt.DisconnectReason,
					AdditionalData = evt.DataReader,
					SocketErrorCode = evt.ErrorCode
				};
				this._netEventListener.OnPeerDisconnected(evt.Peer, disconnectInfo);
				break;
			}
			case NetEvent.EType.Receive:
				this._netEventListener.OnNetworkReceive(evt.Peer, evt.DataReader, evt.DeliveryMethod);
				break;
			case NetEvent.EType.ReceiveUnconnected:
				this._netEventListener.OnNetworkReceiveUnconnected(evt.RemoteEndPoint, evt.DataReader, UnconnectedMessageType.BasicMessage);
				break;
			case NetEvent.EType.Error:
				this._netEventListener.OnNetworkError(evt.RemoteEndPoint, evt.ErrorCode);
				break;
			case NetEvent.EType.ConnectionLatencyUpdated:
				this._netEventListener.OnNetworkLatencyUpdate(evt.Peer, evt.Latency);
				break;
			case NetEvent.EType.Broadcast:
				this._netEventListener.OnNetworkReceiveUnconnected(evt.RemoteEndPoint, evt.DataReader, UnconnectedMessageType.Broadcast);
				break;
			case NetEvent.EType.ConnectionRequest:
				this._netEventListener.OnConnectionRequest(evt.ConnectionRequest);
				break;
			case NetEvent.EType.MessageDelivered:
				this._deliveryEventListener.OnMessageDelivered(evt.Peer, evt.UserData);
				break;
			}
			if (isNull)
			{
				this.RecycleEvent(evt);
				return;
			}
			if (this.AutoRecycle)
			{
				evt.DataReader.RecycleInternal();
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000074DC File Offset: 0x000056DC
		internal void RecycleEvent(NetEvent evt)
		{
			evt.Peer = null;
			evt.ErrorCode = SocketError.Success;
			evt.RemoteEndPoint = null;
			evt.ConnectionRequest = null;
			object eventLock = this._eventLock;
			lock (eventLock)
			{
				evt.Next = this._netEventPoolHead;
				this._netEventPoolHead = evt;
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00007548 File Offset: 0x00005748
		private void UpdateLogic()
		{
			List<NetPeer> list = new List<NetPeer>();
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			while (this._socket.IsRunning)
			{
				int num = (int)stopwatch.ElapsedMilliseconds;
				num = ((num <= 0) ? 1 : num);
				stopwatch.Reset();
				stopwatch.Start();
				for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
				{
					if (netPeer.ConnectionState == ConnectionState.Disconnected && netPeer.TimeSinceLastPacket > this.DisconnectTimeout)
					{
						list.Add(netPeer);
					}
					else
					{
						netPeer.Update(num);
					}
				}
				if (list.Count > 0)
				{
					this._peersLock.EnterWriteLock();
					for (int i = 0; i < list.Count; i++)
					{
						this.RemovePeerInternal(list[i]);
					}
					this._peersLock.ExitWriteLock();
					list.Clear();
				}
				this.ProcessNtpRequests(num);
				int num2 = this.UpdateTime - (int)stopwatch.ElapsedMilliseconds;
				if (num2 > 0)
				{
					this._updateTriggerEvent.WaitOne(num2);
				}
			}
			stopwatch.Stop();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00007657 File Offset: 0x00005857
		[Conditional("DEBUG")]
		private void ProcessDelayedPackets()
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000765C File Offset: 0x0000585C
		private void ProcessNtpRequests(int elapsedMilliseconds)
		{
			List<IPEndPoint> list = null;
			foreach (KeyValuePair<IPEndPoint, NtpRequest> keyValuePair in this._ntpRequests)
			{
				keyValuePair.Value.Send(this._socket, elapsedMilliseconds);
				if (keyValuePair.Value.NeedToKill)
				{
					if (list == null)
					{
						list = new List<IPEndPoint>();
					}
					list.Add(keyValuePair.Key);
				}
			}
			if (list != null)
			{
				foreach (IPEndPoint ipendPoint in list)
				{
					this._ntpRequests.Remove(ipendPoint);
				}
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000772C File Offset: 0x0000592C
		public void ManualUpdate(int elapsedMilliseconds)
		{
			if (!this._manualMode)
			{
				return;
			}
			for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				if (netPeer.ConnectionState == ConnectionState.Disconnected && netPeer.TimeSinceLastPacket > this.DisconnectTimeout)
				{
					this.RemovePeerInternal(netPeer);
				}
				else
				{
					netPeer.Update(elapsedMilliseconds);
				}
			}
			this.ProcessNtpRequests(elapsedMilliseconds);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00007788 File Offset: 0x00005988
		public void ManualReceive()
		{
			if (!this._manualMode)
			{
				return;
			}
			this._socket.ManualReceive();
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000077A0 File Offset: 0x000059A0
		internal void OnMessageReceived(NetPacket packet, SocketError errorCode, IPEndPoint remoteEndPoint)
		{
			if (errorCode != SocketError.Success)
			{
				this.CreateEvent(NetEvent.EType.Error, null, null, errorCode, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
				NetDebug.WriteError("[NM] Receive error: {0}", new object[] { errorCode });
				return;
			}
			try
			{
				this.DataReceived(packet, remoteEndPoint);
			}
			catch (Exception ex)
			{
				string text = "[NM] SocketReceiveThread error: ";
				Exception ex2 = ex;
				NetDebug.WriteError(text + ((ex2 != null) ? ex2.ToString() : null), Array.Empty<object>());
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000781C File Offset: 0x00005A1C
		internal NetPeer OnConnectionSolved(ConnectionRequest request, byte[] rejectData, int start, int length)
		{
			NetPeer netPeer = null;
			if (request.Result == ConnectionRequestResult.RejectForce)
			{
				if (rejectData != null && length > 0)
				{
					NetPacket withProperty = this.NetPacketPool.GetWithProperty(PacketProperty.Disconnect, length);
					withProperty.ConnectionNumber = request.ConnectionNumber;
					FastBitConverter.GetBytes(withProperty.RawData, 1, request.ConnectionTime);
					if (withProperty.Size >= NetConstants.PossibleMtu[0])
					{
						NetDebug.WriteError("[Peer] Disconnect additional data size more than MTU!", Array.Empty<object>());
					}
					else
					{
						Buffer.BlockCopy(rejectData, start, withProperty.RawData, 9, length);
					}
					this.SendRawAndRecycle(withProperty, request.RemoteEndPoint);
				}
			}
			else
			{
				this._peersLock.EnterUpgradeableReadLock();
				if (this._peersDict.TryGetValue(request.RemoteEndPoint, out netPeer))
				{
					this._peersLock.ExitUpgradeableReadLock();
				}
				else if (request.Result == ConnectionRequestResult.Reject)
				{
					netPeer = new NetPeer(this, request.RemoteEndPoint, this.GetNextPeerId());
					netPeer.Reject(request.ConnectionTime, request.ConnectionNumber, rejectData, start, length);
					this.AddPeer(netPeer);
					this._peersLock.ExitUpgradeableReadLock();
				}
				else
				{
					netPeer = new NetPeer(this, request.RemoteEndPoint, this.GetNextPeerId(), request.ConnectionTime, request.ConnectionNumber);
					this.AddPeer(netPeer);
					this._peersLock.ExitUpgradeableReadLock();
					this.CreateEvent(NetEvent.EType.Connect, netPeer, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
				}
			}
			Dictionary<IPEndPoint, ConnectionRequest> requestsDict = this._requestsDict;
			lock (requestsDict)
			{
				this._requestsDict.Remove(request.RemoteEndPoint);
			}
			return netPeer;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000079AC File Offset: 0x00005BAC
		private int GetNextPeerId()
		{
			Queue<int> peerIds = this._peerIds;
			int num2;
			lock (peerIds)
			{
				int num;
				if (this._peerIds.Count != 0)
				{
					num = this._peerIds.Dequeue();
				}
				else
				{
					num2 = this._lastPeerId;
					this._lastPeerId = num2 + 1;
					num = num2;
				}
				num2 = num;
			}
			return num2;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00007A14 File Offset: 0x00005C14
		private void ProcessConnectRequest(IPEndPoint remoteEndPoint, NetPeer netPeer, NetConnectRequestPacket connRequest)
		{
			byte b = connRequest.ConnectionNumber;
			if (netPeer != null)
			{
				ConnectRequestResult connectRequestResult = netPeer.ProcessConnectRequest(connRequest);
				switch (connectRequestResult)
				{
				case ConnectRequestResult.P2PLose:
					this.DisconnectPeerForce(netPeer, DisconnectReason.PeerToPeerConnection, SocketError.Success, null);
					this.RemovePeer(netPeer);
					break;
				case ConnectRequestResult.Reconnection:
					this.DisconnectPeerForce(netPeer, DisconnectReason.Reconnect, SocketError.Success, null);
					this.RemovePeer(netPeer);
					break;
				case ConnectRequestResult.NewConnection:
					this.RemovePeer(netPeer);
					break;
				default:
					return;
				}
				if (connectRequestResult != ConnectRequestResult.P2PLose)
				{
					b = (netPeer.ConnectionNum + 1) % 4;
				}
			}
			Dictionary<IPEndPoint, ConnectionRequest> requestsDict = this._requestsDict;
			ConnectionRequest connectionRequest;
			lock (requestsDict)
			{
				if (this._requestsDict.TryGetValue(remoteEndPoint, out connectionRequest))
				{
					connectionRequest.UpdateRequest(connRequest);
					return;
				}
				connectionRequest = new ConnectionRequest(connRequest.ConnectionTime, b, connRequest.Data, remoteEndPoint, this);
				this._requestsDict.Add(remoteEndPoint, connectionRequest);
			}
			this.CreateEvent(NetEvent.EType.ConnectionRequest, null, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, connectionRequest, DeliveryMethod.Unreliable, null, null);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00007B04 File Offset: 0x00005D04
		private void DataReceived(NetPacket packet, IPEndPoint remoteEndPoint)
		{
			if (this.EnableStatistics)
			{
				this.Statistics.IncrementPacketsReceived();
				this.Statistics.AddBytesReceived((long)packet.Size);
			}
			NtpRequest ntpRequest;
			if (this._ntpRequests.Count > 0 && this._ntpRequests.TryGetValue(remoteEndPoint, out ntpRequest))
			{
				if (packet.Size < 48)
				{
					return;
				}
				byte[] array = new byte[packet.Size];
				Buffer.BlockCopy(packet.RawData, 0, array, 0, packet.Size);
				NtpPacket ntpPacket = NtpPacket.FromServerResponse(array, DateTime.UtcNow);
				try
				{
					ntpPacket.ValidateReply();
				}
				catch (InvalidOperationException)
				{
					ntpPacket = null;
				}
				if (ntpPacket != null)
				{
					this._ntpRequests.Remove(remoteEndPoint);
					if (this._ntpEventListener != null)
					{
						this._ntpEventListener.OnNtpResponse(ntpPacket);
					}
				}
				return;
			}
			else
			{
				if (this._extraPacketLayer != null)
				{
					int num = 0;
					this._extraPacketLayer.ProcessInboundPacket(remoteEndPoint, ref packet.RawData, ref num, ref packet.Size);
					if (packet.Size == 0)
					{
						return;
					}
				}
				if (!packet.Verify())
				{
					NetDebug.WriteError("[NM] DataReceived: bad!", Array.Empty<object>());
					this.NetPacketPool.Recycle(packet);
					return;
				}
				PacketProperty packetProperty = packet.Property;
				if (packetProperty <= PacketProperty.UnconnectedMessage)
				{
					if (packetProperty != PacketProperty.ConnectRequest)
					{
						if (packetProperty == PacketProperty.UnconnectedMessage)
						{
							if (!this.UnconnectedMessagesEnabled)
							{
								return;
							}
							this.CreateEvent(NetEvent.EType.ReceiveUnconnected, null, remoteEndPoint, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, packet, null);
							return;
						}
					}
					else if (NetConnectRequestPacket.GetProtocolId(packet) != 11)
					{
						this.SendRawAndRecycle(this.NetPacketPool.GetWithProperty(PacketProperty.InvalidProtocol), remoteEndPoint);
						return;
					}
				}
				else if (packetProperty != PacketProperty.Broadcast)
				{
					if (packetProperty == PacketProperty.NatMessage)
					{
						if (this.NatPunchEnabled)
						{
							this.NatPunchModule.ProcessMessage(remoteEndPoint, packet);
						}
						return;
					}
				}
				else
				{
					if (!this.BroadcastReceiveEnabled)
					{
						return;
					}
					this.CreateEvent(NetEvent.EType.Broadcast, null, remoteEndPoint, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, packet, null);
					return;
				}
				this._peersLock.EnterReadLock();
				NetPeer netPeer;
				bool flag = this._peersDict.TryGetValue(remoteEndPoint, out netPeer);
				this._peersLock.ExitReadLock();
				packetProperty = packet.Property;
				switch (packetProperty)
				{
				case PacketProperty.ConnectRequest:
				{
					NetConnectRequestPacket netConnectRequestPacket = NetConnectRequestPacket.FromData(packet);
					if (netConnectRequestPacket != null)
					{
						this.ProcessConnectRequest(remoteEndPoint, netPeer, netConnectRequestPacket);
						return;
					}
					break;
				}
				case PacketProperty.ConnectAccept:
				{
					if (!flag)
					{
						return;
					}
					NetConnectAcceptPacket netConnectAcceptPacket = NetConnectAcceptPacket.FromData(packet);
					if (netConnectAcceptPacket != null && netPeer.ProcessConnectAccept(netConnectAcceptPacket))
					{
						this.CreateEvent(NetEvent.EType.Connect, netPeer, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
						return;
					}
					break;
				}
				case PacketProperty.Disconnect:
					if (flag)
					{
						DisconnectResult disconnectResult = netPeer.ProcessDisconnect(packet);
						if (disconnectResult == DisconnectResult.None)
						{
							this.NetPacketPool.Recycle(packet);
							return;
						}
						this.DisconnectPeerForce(netPeer, (disconnectResult == DisconnectResult.Disconnect) ? DisconnectReason.RemoteConnectionClose : DisconnectReason.ConnectionRejected, SocketError.Success, packet);
					}
					else
					{
						this.NetPacketPool.Recycle(packet);
					}
					this.SendRawAndRecycle(this.NetPacketPool.GetWithProperty(PacketProperty.ShutdownOk), remoteEndPoint);
					return;
				default:
					if (packetProperty != PacketProperty.PeerNotFound)
					{
						if (packetProperty != PacketProperty.InvalidProtocol)
						{
							if (flag)
							{
								netPeer.ProcessPacket(packet);
								return;
							}
							this.SendRawAndRecycle(this.NetPacketPool.GetWithProperty(PacketProperty.PeerNotFound), remoteEndPoint);
						}
						else if (flag && netPeer.ConnectionState == ConnectionState.Outgoing)
						{
							this.DisconnectPeerForce(netPeer, DisconnectReason.InvalidProtocol, SocketError.Success, null);
							return;
						}
					}
					else if (flag)
					{
						if (netPeer.ConnectionState != ConnectionState.Connected)
						{
							return;
						}
						if (packet.Size == 1)
						{
							NetPacket withProperty = this.NetPacketPool.GetWithProperty(PacketProperty.PeerNotFound, 9);
							withProperty.RawData[1] = 0;
							FastBitConverter.GetBytes(withProperty.RawData, 2, netPeer.ConnectTime);
							this.SendRawAndRecycle(withProperty, remoteEndPoint);
							return;
						}
						if (packet.Size == 10 && packet.RawData[1] == 1 && BitConverter.ToInt64(packet.RawData, 2) == netPeer.ConnectTime)
						{
							this.DisconnectPeerForce(netPeer, DisconnectReason.RemoteConnectionClose, SocketError.Success, null);
							return;
						}
					}
					else if (packet.Size == 10 && packet.RawData[1] == 0)
					{
						packet.RawData[1] = 1;
						this.SendRawAndRecycle(packet, remoteEndPoint);
						return;
					}
					break;
				}
				return;
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00007E9C File Offset: 0x0000609C
		internal void CreateReceiveEvent(NetPacket packet, DeliveryMethod method, int headerSize, NetPeer fromPeer)
		{
			object eventLock = this._eventLock;
			NetEvent netEvent;
			lock (eventLock)
			{
				netEvent = this._netEventPoolHead;
				if (netEvent == null)
				{
					netEvent = new NetEvent(this);
				}
				else
				{
					this._netEventPoolHead = netEvent.Next;
				}
			}
			netEvent.Type = NetEvent.EType.Receive;
			netEvent.DataReader.SetSource(packet, headerSize);
			netEvent.Peer = fromPeer;
			netEvent.DeliveryMethod = method;
			if (this.UnsyncedEvents || this.UnsyncedReceiveEvent || this._manualMode)
			{
				this.ProcessEvent(netEvent);
				return;
			}
			Queue<NetEvent> netEventsQueue = this._netEventsQueue;
			lock (netEventsQueue)
			{
				this._netEventsQueue.Enqueue(netEvent);
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00007F70 File Offset: 0x00006170
		public void SendToAll(NetDataWriter writer, DeliveryMethod options)
		{
			this.SendToAll(writer.Data, 0, writer.Length, options);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00007F86 File Offset: 0x00006186
		public void SendToAll(byte[] data, DeliveryMethod options)
		{
			this.SendToAll(data, 0, data.Length, options);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00007F94 File Offset: 0x00006194
		public void SendToAll(byte[] data, int start, int length, DeliveryMethod options)
		{
			this.SendToAll(data, start, length, 0, options);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00007FA2 File Offset: 0x000061A2
		public void SendToAll(NetDataWriter writer, byte channelNumber, DeliveryMethod options)
		{
			this.SendToAll(writer.Data, 0, writer.Length, channelNumber, options);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00007FB9 File Offset: 0x000061B9
		public void SendToAll(byte[] data, byte channelNumber, DeliveryMethod options)
		{
			this.SendToAll(data, 0, data.Length, channelNumber, options);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007FC8 File Offset: 0x000061C8
		public void SendToAll(byte[] data, int start, int length, byte channelNumber, DeliveryMethod options)
		{
			try
			{
				this._peersLock.EnterReadLock();
				for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
				{
					netPeer.Send(data, start, length, channelNumber, options);
				}
			}
			finally
			{
				this._peersLock.ExitReadLock();
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00008024 File Offset: 0x00006224
		public void SendToAll(NetDataWriter writer, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(writer.Data, 0, writer.Length, 0, options, excludePeer);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000803C File Offset: 0x0000623C
		public void SendToAll(byte[] data, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(data, 0, data.Length, 0, options, excludePeer);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000804C File Offset: 0x0000624C
		public void SendToAll(byte[] data, int start, int length, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(data, start, length, 0, options, excludePeer);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000805C File Offset: 0x0000625C
		public void SendToAll(NetDataWriter writer, byte channelNumber, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(writer.Data, 0, writer.Length, channelNumber, options, excludePeer);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00008075 File Offset: 0x00006275
		public void SendToAll(byte[] data, byte channelNumber, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(data, 0, data.Length, channelNumber, options, excludePeer);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00008088 File Offset: 0x00006288
		public void SendToAll(byte[] data, int start, int length, byte channelNumber, DeliveryMethod options, NetPeer excludePeer)
		{
			try
			{
				this._peersLock.EnterReadLock();
				for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
				{
					if (netPeer != excludePeer)
					{
						netPeer.Send(data, start, length, channelNumber, options);
					}
				}
			}
			finally
			{
				this._peersLock.ExitReadLock();
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000080E8 File Offset: 0x000062E8
		public bool Start()
		{
			return this.Start(0);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000080F4 File Offset: 0x000062F4
		public bool Start(IPAddress addressIPv4, IPAddress addressIPv6, int port)
		{
			this._manualMode = false;
			if (!this._socket.Bind(addressIPv4, addressIPv6, port, this.ReuseAddress, this.IPv6Enabled, false))
			{
				return false;
			}
			this._logicThread = new Thread(new ThreadStart(this.UpdateLogic))
			{
				Name = "LogicThread",
				IsBackground = true
			};
			this._logicThread.Start();
			return true;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000815C File Offset: 0x0000635C
		public bool Start(string addressIPv4, string addressIPv6, int port)
		{
			IPAddress ipaddress = NetUtils.ResolveAddress(addressIPv4);
			IPAddress ipaddress2 = NetUtils.ResolveAddress(addressIPv6);
			return this.Start(ipaddress, ipaddress2, port);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00008180 File Offset: 0x00006380
		public bool Start(int port)
		{
			return this.Start(IPAddress.Any, IPAddress.IPv6Any, port);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00008193 File Offset: 0x00006393
		public bool StartInManualMode(IPAddress addressIPv4, IPAddress addressIPv6, int port)
		{
			this._manualMode = true;
			return this._socket.Bind(addressIPv4, addressIPv6, port, this.ReuseAddress, this.IPv6Enabled, true);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000081BC File Offset: 0x000063BC
		public bool StartInManualMode(string addressIPv4, string addressIPv6, int port)
		{
			IPAddress ipaddress = NetUtils.ResolveAddress(addressIPv4);
			IPAddress ipaddress2 = NetUtils.ResolveAddress(addressIPv6);
			return this.StartInManualMode(ipaddress, ipaddress2, port);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000081E0 File Offset: 0x000063E0
		public bool StartInManualMode(int port)
		{
			return this.StartInManualMode(IPAddress.Any, IPAddress.IPv6Any, port);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000081F3 File Offset: 0x000063F3
		public bool SendUnconnectedMessage(byte[] message, IPEndPoint remoteEndPoint)
		{
			return this.SendUnconnectedMessage(message, 0, message.Length, remoteEndPoint);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00008201 File Offset: 0x00006401
		public bool SendUnconnectedMessage(NetDataWriter writer, IPEndPoint remoteEndPoint)
		{
			return this.SendUnconnectedMessage(writer.Data, 0, writer.Length, remoteEndPoint);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00008218 File Offset: 0x00006418
		public bool SendUnconnectedMessage(byte[] message, int start, int length, IPEndPoint remoteEndPoint)
		{
			NetPacket withData = this.NetPacketPool.GetWithData(PacketProperty.UnconnectedMessage, message, start, length);
			return this.SendRawAndRecycle(withData, remoteEndPoint) > 0;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00008241 File Offset: 0x00006441
		public bool SendBroadcast(NetDataWriter writer, int port)
		{
			return this.SendBroadcast(writer.Data, 0, writer.Length, port);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00008257 File Offset: 0x00006457
		public bool SendBroadcast(byte[] data, int port)
		{
			return this.SendBroadcast(data, 0, data.Length, port);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00008268 File Offset: 0x00006468
		public bool SendBroadcast(byte[] data, int start, int length, int port)
		{
			NetPacket netPacket;
			if (this._extraPacketLayer != null)
			{
				int headerSize = NetPacket.GetHeaderSize(PacketProperty.Broadcast);
				netPacket = this.NetPacketPool.GetPacket(headerSize + length + this._extraPacketLayer.ExtraPacketSizeForLayer);
				netPacket.Property = PacketProperty.Broadcast;
				Buffer.BlockCopy(data, start, netPacket.RawData, headerSize, length);
				int num = 0;
				int num2 = length + headerSize;
				this._extraPacketLayer.ProcessOutBoundPacket(null, ref netPacket.RawData, ref num, ref num2);
			}
			else
			{
				netPacket = this.NetPacketPool.GetWithData(PacketProperty.Broadcast, data, start, length);
			}
			bool flag = this._socket.SendBroadcast(netPacket.RawData, 0, netPacket.Size, port);
			this.NetPacketPool.Recycle(netPacket);
			return flag;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000830C File Offset: 0x0000650C
		public void TriggerUpdate()
		{
			this._updateTriggerEvent.Set();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000831C File Offset: 0x0000651C
		public void PollEvents()
		{
			if (this.UnsyncedEvents)
			{
				return;
			}
			Queue<NetEvent> queue = this._netEventsQueue;
			int count;
			lock (queue)
			{
				count = this._netEventsQueue.Count;
			}
			for (int i = 0; i < count; i++)
			{
				queue = this._netEventsQueue;
				NetEvent netEvent;
				lock (queue)
				{
					netEvent = this._netEventsQueue.Dequeue();
				}
				this.ProcessEvent(netEvent);
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000083B8 File Offset: 0x000065B8
		public NetPeer Connect(string address, int port, string key)
		{
			return this.Connect(address, port, NetDataWriter.FromString(key));
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000083C8 File Offset: 0x000065C8
		public NetPeer Connect(string address, int port, NetDataWriter connectionData)
		{
			IPEndPoint ipendPoint;
			try
			{
				ipendPoint = NetUtils.MakeEndPoint(address, port);
			}
			catch
			{
				this.CreateEvent(NetEvent.EType.Disconnect, null, null, SocketError.Success, 0, DisconnectReason.UnknownHost, null, DeliveryMethod.Unreliable, null, null);
				return null;
			}
			return this.Connect(ipendPoint, connectionData);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00008410 File Offset: 0x00006610
		public NetPeer Connect(IPEndPoint target, string key)
		{
			return this.Connect(target, NetDataWriter.FromString(key));
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00008420 File Offset: 0x00006620
		public NetPeer Connect(IPEndPoint target, NetDataWriter connectionData)
		{
			if (!this._socket.IsRunning)
			{
				throw new InvalidOperationException("Client is not running");
			}
			byte b = 0;
			Dictionary<IPEndPoint, ConnectionRequest> requestsDict = this._requestsDict;
			lock (requestsDict)
			{
				if (this._requestsDict.ContainsKey(target))
				{
					return null;
				}
			}
			this._peersLock.EnterUpgradeableReadLock();
			NetPeer netPeer;
			if (this._peersDict.TryGetValue(target, out netPeer))
			{
				ConnectionState connectionState = netPeer.ConnectionState;
				if (connectionState == ConnectionState.Outgoing || connectionState == ConnectionState.Connected)
				{
					this._peersLock.ExitUpgradeableReadLock();
					return netPeer;
				}
				b = (netPeer.ConnectionNum + 1) % 4;
				this.RemovePeer(netPeer);
			}
			netPeer = new NetPeer(this, target, this.GetNextPeerId(), b, connectionData);
			this.AddPeer(netPeer);
			this._peersLock.ExitUpgradeableReadLock();
			return netPeer;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000084FC File Offset: 0x000066FC
		public void Stop()
		{
			this.Stop(true);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00008508 File Offset: 0x00006708
		public void Stop(bool sendDisconnectMessages)
		{
			if (!this._socket.IsRunning)
			{
				return;
			}
			for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				netPeer.Shutdown(null, 0, 0, !sendDisconnectMessages);
			}
			this._socket.Close(false);
			this._updateTriggerEvent.Set();
			if (!this._manualMode)
			{
				this._logicThread.Join();
				this._logicThread = null;
			}
			this._peersLock.EnterWriteLock();
			this._headPeer = null;
			this._peersDict.Clear();
			this._peersArray = new NetPeer[32];
			this._peersLock.ExitWriteLock();
			Queue<int> peerIds = this._peerIds;
			lock (peerIds)
			{
				this._peerIds.Clear();
			}
			this._connectedPeersCount = 0;
			Queue<NetEvent> netEventsQueue = this._netEventsQueue;
			lock (netEventsQueue)
			{
				this._netEventsQueue.Clear();
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00008628 File Offset: 0x00006828
		public int GetPeersCount(ConnectionState peerState)
		{
			int num = 0;
			this._peersLock.EnterReadLock();
			for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				if ((netPeer.ConnectionState & peerState) != (ConnectionState)0)
				{
					num++;
				}
			}
			this._peersLock.ExitReadLock();
			return num;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00008674 File Offset: 0x00006874
		public void GetPeersNonAlloc(List<NetPeer> peers, ConnectionState peerState)
		{
			peers.Clear();
			this._peersLock.EnterReadLock();
			for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				if ((netPeer.ConnectionState & peerState) != (ConnectionState)0)
				{
					peers.Add(netPeer);
				}
			}
			this._peersLock.ExitReadLock();
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000086C5 File Offset: 0x000068C5
		public void DisconnectAll()
		{
			this.DisconnectAll(null, 0, 0);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x000086D0 File Offset: 0x000068D0
		public void DisconnectAll(byte[] data, int start, int count)
		{
			this._peersLock.EnterReadLock();
			for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				this.DisconnectPeer(netPeer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, false, data, start, count, null);
			}
			this._peersLock.ExitReadLock();
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00008718 File Offset: 0x00006918
		public void DisconnectPeerForce(NetPeer peer)
		{
			this.DisconnectPeerForce(peer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, null);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00008724 File Offset: 0x00006924
		public void DisconnectPeer(NetPeer peer)
		{
			this.DisconnectPeer(peer, null, 0, 0);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00008730 File Offset: 0x00006930
		public void DisconnectPeer(NetPeer peer, byte[] data)
		{
			this.DisconnectPeer(peer, data, 0, data.Length);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000873E File Offset: 0x0000693E
		public void DisconnectPeer(NetPeer peer, NetDataWriter writer)
		{
			this.DisconnectPeer(peer, writer.Data, 0, writer.Length);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00008754 File Offset: 0x00006954
		public void DisconnectPeer(NetPeer peer, byte[] data, int start, int count)
		{
			this.DisconnectPeer(peer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, false, data, start, count, null);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00008770 File Offset: 0x00006970
		public void CreateNtpRequest(IPEndPoint endPoint)
		{
			this._ntpRequests.Add(endPoint, new NtpRequest(endPoint));
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00008784 File Offset: 0x00006984
		public void CreateNtpRequest(string ntpServerAddress, int port)
		{
			IPEndPoint ipendPoint = NetUtils.MakeEndPoint(ntpServerAddress, port);
			this._ntpRequests.Add(ipendPoint, new NtpRequest(ipendPoint));
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000087AC File Offset: 0x000069AC
		public void CreateNtpRequest(string ntpServerAddress)
		{
			IPEndPoint ipendPoint = NetUtils.MakeEndPoint(ntpServerAddress, 123);
			this._ntpRequests.Add(ipendPoint, new NtpRequest(ipendPoint));
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000087D4 File Offset: 0x000069D4
		public NetManager.NetPeerEnumerator GetEnumerator()
		{
			return new NetManager.NetPeerEnumerator(this._headPeer);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000087E3 File Offset: 0x000069E3
		IEnumerator<NetPeer> IEnumerable<NetPeer>.GetEnumerator()
		{
			return new NetManager.NetPeerEnumerator(this._headPeer);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000087F7 File Offset: 0x000069F7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new NetManager.NetPeerEnumerator(this._headPeer);
		}

		// Token: 0x0400017C RID: 380
		private readonly NetSocket _socket;

		// Token: 0x0400017D RID: 381
		private Thread _logicThread;

		// Token: 0x0400017E RID: 382
		private bool _manualMode;

		// Token: 0x0400017F RID: 383
		private readonly AutoResetEvent _updateTriggerEvent = new AutoResetEvent(true);

		// Token: 0x04000180 RID: 384
		private readonly Queue<NetEvent> _netEventsQueue;

		// Token: 0x04000181 RID: 385
		private NetEvent _netEventPoolHead;

		// Token: 0x04000182 RID: 386
		private readonly INetEventListener _netEventListener;

		// Token: 0x04000183 RID: 387
		private readonly IDeliveryEventListener _deliveryEventListener;

		// Token: 0x04000184 RID: 388
		private readonly INtpEventListener _ntpEventListener;

		// Token: 0x04000185 RID: 389
		private readonly Dictionary<IPEndPoint, NetPeer> _peersDict;

		// Token: 0x04000186 RID: 390
		private readonly Dictionary<IPEndPoint, ConnectionRequest> _requestsDict;

		// Token: 0x04000187 RID: 391
		private readonly Dictionary<IPEndPoint, NtpRequest> _ntpRequests;

		// Token: 0x04000188 RID: 392
		private readonly ReaderWriterLockSlim _peersLock;

		// Token: 0x04000189 RID: 393
		private volatile NetPeer _headPeer;

		// Token: 0x0400018A RID: 394
		private volatile int _connectedPeersCount;

		// Token: 0x0400018B RID: 395
		private readonly List<NetPeer> _connectedPeerListCache;

		// Token: 0x0400018C RID: 396
		private NetPeer[] _peersArray;

		// Token: 0x0400018D RID: 397
		private readonly PacketLayerBase _extraPacketLayer;

		// Token: 0x0400018E RID: 398
		private int _lastPeerId;

		// Token: 0x0400018F RID: 399
		private readonly Queue<int> _peerIds;

		// Token: 0x04000190 RID: 400
		private byte _channelsCount = 1;

		// Token: 0x04000191 RID: 401
		private readonly object _eventLock = new object();

		// Token: 0x04000192 RID: 402
		internal readonly NetPacketPool NetPacketPool;

		// Token: 0x04000193 RID: 403
		public bool UnconnectedMessagesEnabled;

		// Token: 0x04000194 RID: 404
		public bool NatPunchEnabled;

		// Token: 0x04000195 RID: 405
		public int UpdateTime = 15;

		// Token: 0x04000196 RID: 406
		public int PingInterval = 1000;

		// Token: 0x04000197 RID: 407
		public int DisconnectTimeout = 5000;

		// Token: 0x04000198 RID: 408
		public bool SimulatePacketLoss;

		// Token: 0x04000199 RID: 409
		public bool SimulateLatency;

		// Token: 0x0400019A RID: 410
		public int SimulationPacketLossChance = 10;

		// Token: 0x0400019B RID: 411
		public int SimulationMinLatency = 30;

		// Token: 0x0400019C RID: 412
		public int SimulationMaxLatency = 100;

		// Token: 0x0400019D RID: 413
		public bool UnsyncedEvents;

		// Token: 0x0400019E RID: 414
		public bool UnsyncedReceiveEvent;

		// Token: 0x0400019F RID: 415
		public bool UnsyncedDeliveryEvent;

		// Token: 0x040001A0 RID: 416
		public bool BroadcastReceiveEnabled;

		// Token: 0x040001A1 RID: 417
		public int ReconnectDelay = 500;

		// Token: 0x040001A2 RID: 418
		public int MaxConnectAttempts = 10;

		// Token: 0x040001A3 RID: 419
		public bool ReuseAddress;

		// Token: 0x040001A4 RID: 420
		public readonly NetStatistics Statistics;

		// Token: 0x040001A5 RID: 421
		public bool EnableStatistics;

		// Token: 0x040001A6 RID: 422
		public readonly NatPunchModule NatPunchModule;

		// Token: 0x040001A7 RID: 423
		public bool AutoRecycle;

		// Token: 0x040001A8 RID: 424
		public IPv6Mode IPv6Enabled = IPv6Mode.SeparateSocket;

		// Token: 0x040001A9 RID: 425
		public int MtuOverride;

		// Token: 0x040001AA RID: 426
		public bool UseSafeMtu;

		// Token: 0x040001AB RID: 427
		public bool DisconnectOnUnreachable;

		// Token: 0x0200007A RID: 122
		private class IPEndPointComparer : IEqualityComparer<IPEndPoint>
		{
			// Token: 0x06000391 RID: 913 RVA: 0x0000F3B0 File Offset: 0x0000D5B0
			public bool Equals(IPEndPoint x, IPEndPoint y)
			{
				return x.Address.Equals(y.Address) && x.Port == y.Port;
			}

			// Token: 0x06000392 RID: 914 RVA: 0x0000F3D5 File Offset: 0x0000D5D5
			public int GetHashCode(IPEndPoint obj)
			{
				return obj.GetHashCode();
			}
		}

		// Token: 0x0200007B RID: 123
		public struct NetPeerEnumerator : IEnumerator<NetPeer>, IEnumerator, IDisposable
		{
			// Token: 0x06000394 RID: 916 RVA: 0x0000F3E5 File Offset: 0x0000D5E5
			public NetPeerEnumerator(NetPeer p)
			{
				this._initialPeer = p;
				this._p = null;
			}

			// Token: 0x06000395 RID: 917 RVA: 0x0000F3F5 File Offset: 0x0000D5F5
			public void Dispose()
			{
			}

			// Token: 0x06000396 RID: 918 RVA: 0x0000F3F7 File Offset: 0x0000D5F7
			public bool MoveNext()
			{
				this._p = ((this._p == null) ? this._initialPeer : this._p.NextPeer);
				return this._p != null;
			}

			// Token: 0x06000397 RID: 919 RVA: 0x0000F425 File Offset: 0x0000D625
			public void Reset()
			{
				throw new NotSupportedException();
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000398 RID: 920 RVA: 0x0000F42C File Offset: 0x0000D62C
			public NetPeer Current
			{
				get
				{
					return this._p;
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000399 RID: 921 RVA: 0x0000F434 File Offset: 0x0000D634
			object IEnumerator.Current
			{
				get
				{
					return this._p;
				}
			}

			// Token: 0x040002C2 RID: 706
			private readonly NetPeer _initialPeer;

			// Token: 0x040002C3 RID: 707
			private NetPeer _p;
		}
	}
}
