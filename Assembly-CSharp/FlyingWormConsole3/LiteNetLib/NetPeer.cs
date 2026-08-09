using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000044 RID: 68
	public class NetPeer
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00008E17 File Offset: 0x00007017
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00008E1F File Offset: 0x0000701F
		internal byte ConnectionNum
		{
			get
			{
				return this._connectNum;
			}
			private set
			{
				this._connectNum = value;
				this._mergeData.ConnectionNumber = value;
				this._pingPacket.ConnectionNumber = value;
				this._pongPacket.ConnectionNumber = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00008E4C File Offset: 0x0000704C
		public ConnectionState ConnectionState
		{
			get
			{
				return this._connectionState;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00008E54 File Offset: 0x00007054
		internal long ConnectTime
		{
			get
			{
				return this._connectTime;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00008E5C File Offset: 0x0000705C
		public int Ping
		{
			get
			{
				return this._avgRtt / 2;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00008E66 File Offset: 0x00007066
		public int Mtu
		{
			get
			{
				return this._mtu;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00008E6E File Offset: 0x0000706E
		public long RemoteTimeDelta
		{
			get
			{
				return this._remoteDelta;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00008E78 File Offset: 0x00007078
		public DateTime RemoteUtcTime
		{
			get
			{
				return new DateTime(DateTime.UtcNow.Ticks + this._remoteDelta);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00008E9E File Offset: 0x0000709E
		public int TimeSinceLastPacket
		{
			get
			{
				return this._timeSinceLastPacket;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00008EA6 File Offset: 0x000070A6
		internal double ResendDelay
		{
			get
			{
				return this._resendDelay;
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00008EB0 File Offset: 0x000070B0
		internal NetPeer(NetManager netManager, IPEndPoint remoteEndPoint, int id)
		{
			this.Id = id;
			this.Statistics = new NetStatistics();
			this._packetPool = netManager.NetPacketPool;
			this.NetManager = netManager;
			if (netManager.MtuOverride > 0)
			{
				this.OverrideMtu(netManager.MtuOverride);
			}
			else if (netManager.UseSafeMtu)
			{
				this.SetMtu(0);
			}
			else
			{
				this.SetMtu(1);
			}
			this.EndPoint = remoteEndPoint;
			this._connectionState = ConnectionState.Connected;
			this._mergeData = new NetPacket(PacketProperty.Merged, NetConstants.MaxPacketSize);
			this._pongPacket = new NetPacket(PacketProperty.Pong, 0);
			this._pingPacket = new NetPacket(PacketProperty.Ping, 0)
			{
				Sequence = 1
			};
			this._unreliableChannel = new Queue<NetPacket>(64);
			this._holdedFragments = new Dictionary<ushort, NetPeer.IncomingFragments>();
			this._deliveredFragments = new Dictionary<ushort, ushort>();
			this._channels = new BaseChannel[(int)(netManager.ChannelsCount * 4)];
			this._channelSendQueue = new Queue<BaseChannel>((int)(netManager.ChannelsCount * 4));
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00008FD1 File Offset: 0x000071D1
		private void SetMtu(int mtuIdx)
		{
			this._mtuIdx = mtuIdx;
			this._mtu = NetConstants.PossibleMtu[mtuIdx] - this.NetManager.ExtraPacketSizeForLayer;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00008FF3 File Offset: 0x000071F3
		private void OverrideMtu(int mtuValue)
		{
			this._mtu = mtuValue;
			this._finishMtu = true;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00009004 File Offset: 0x00007204
		public int GetPacketsCountInReliableQueue(byte channelNumber, bool ordered)
		{
			int num = (int)(channelNumber * 4 + (ordered ? 2 : 0));
			BaseChannel baseChannel = this._channels[num];
			if (baseChannel == null)
			{
				return 0;
			}
			return ((ReliableChannel)baseChannel).PacketsInQueue;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00009038 File Offset: 0x00007238
		private BaseChannel CreateChannel(byte idx)
		{
			BaseChannel baseChannel = this._channels[(int)idx];
			if (baseChannel != null)
			{
				return baseChannel;
			}
			switch (idx % 4)
			{
			case 0:
				baseChannel = new ReliableChannel(this, false, idx);
				break;
			case 1:
				baseChannel = new SequencedChannel(this, false, idx);
				break;
			case 2:
				baseChannel = new ReliableChannel(this, true, idx);
				break;
			case 3:
				baseChannel = new SequencedChannel(this, true, idx);
				break;
			}
			BaseChannel baseChannel2 = Interlocked.CompareExchange<BaseChannel>(ref this._channels[(int)idx], baseChannel, null);
			if (baseChannel2 != null)
			{
				return baseChannel2;
			}
			return baseChannel;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000090B4 File Offset: 0x000072B4
		internal NetPeer(NetManager netManager, IPEndPoint remoteEndPoint, int id, byte connectNum, NetDataWriter connectData)
			: this(netManager, remoteEndPoint, id)
		{
			this._connectTime = DateTime.UtcNow.Ticks;
			this._connectionState = ConnectionState.Outgoing;
			this.ConnectionNum = connectNum;
			this._connectRequestPacket = NetConnectRequestPacket.Make(connectData, remoteEndPoint.Serialize(), this._connectTime);
			this._connectRequestPacket.ConnectionNumber = connectNum;
			this.NetManager.SendRaw(this._connectRequestPacket, this.EndPoint);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000912C File Offset: 0x0000732C
		internal NetPeer(NetManager netManager, IPEndPoint remoteEndPoint, int id, long connectId, byte connectNum)
			: this(netManager, remoteEndPoint, id)
		{
			this._connectTime = connectId;
			this._connectionState = ConnectionState.Connected;
			this.ConnectionNum = connectNum;
			this._connectAcceptPacket = NetConnectAcceptPacket.Make(this._connectTime, connectNum, false);
			this.NetManager.SendRaw(this._connectAcceptPacket, this.EndPoint);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00009185 File Offset: 0x00007385
		internal void Reject(long connectionId, byte connectionNumber, byte[] data, int start, int length)
		{
			this._connectTime = connectionId;
			this._connectNum = connectionNumber;
			this.Shutdown(data, start, length, false);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000091A2 File Offset: 0x000073A2
		internal bool ProcessConnectAccept(NetConnectAcceptPacket packet)
		{
			if (this._connectionState != ConnectionState.Outgoing)
			{
				return false;
			}
			if (packet.ConnectionId != this._connectTime)
			{
				return false;
			}
			this.ConnectionNum = packet.ConnectionNumber;
			Interlocked.Exchange(ref this._timeSinceLastPacket, 0);
			this._connectionState = ConnectionState.Connected;
			return true;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000091E0 File Offset: 0x000073E0
		public int GetMaxSinglePacketSize(DeliveryMethod options)
		{
			return this._mtu - NetPacket.GetHeaderSize((options == DeliveryMethod.Unreliable) ? PacketProperty.Unreliable : PacketProperty.Channeled);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000091F6 File Offset: 0x000073F6
		public void SendWithDeliveryEvent(byte[] data, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
		{
			if (deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod != DeliveryMethod.ReliableUnordered)
			{
				throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
			}
			this.SendInternal(data, 0, data.Length, channelNumber, deliveryMethod, userData);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00009219 File Offset: 0x00007419
		public void SendWithDeliveryEvent(byte[] data, int start, int length, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
		{
			if (deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod != DeliveryMethod.ReliableUnordered)
			{
				throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
			}
			this.SendInternal(data, start, length, channelNumber, deliveryMethod, userData);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000923E File Offset: 0x0000743E
		public void SendWithDeliveryEvent(NetDataWriter dataWriter, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
		{
			if (deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod != DeliveryMethod.ReliableUnordered)
			{
				throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
			}
			this.SendInternal(dataWriter.Data, 0, dataWriter.Length, channelNumber, deliveryMethod, userData);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00009269 File Offset: 0x00007469
		public void Send(byte[] data, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(data, 0, data.Length, 0, deliveryMethod, null);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00009279 File Offset: 0x00007479
		public void Send(NetDataWriter dataWriter, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(dataWriter.Data, 0, dataWriter.Length, 0, deliveryMethod, null);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00009291 File Offset: 0x00007491
		public void Send(byte[] data, int start, int length, DeliveryMethod options)
		{
			this.SendInternal(data, start, length, 0, options, null);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000092A0 File Offset: 0x000074A0
		public void Send(byte[] data, byte channelNumber, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(data, 0, data.Length, channelNumber, deliveryMethod, null);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000092B0 File Offset: 0x000074B0
		public void Send(NetDataWriter dataWriter, byte channelNumber, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(dataWriter.Data, 0, dataWriter.Length, channelNumber, deliveryMethod, null);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000092C8 File Offset: 0x000074C8
		public void Send(byte[] data, int start, int length, byte channelNumber, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(data, start, length, channelNumber, deliveryMethod, null);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000092D8 File Offset: 0x000074D8
		private void SendInternal(byte[] data, int start, int length, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
		{
			if (this._connectionState != ConnectionState.Connected || (int)channelNumber >= this._channels.Length)
			{
				return;
			}
			BaseChannel baseChannel = null;
			PacketProperty packetProperty;
			if (deliveryMethod == DeliveryMethod.Unreliable)
			{
				packetProperty = PacketProperty.Unreliable;
			}
			else
			{
				packetProperty = PacketProperty.Channeled;
				baseChannel = this.CreateChannel((byte)(channelNumber * 4 + deliveryMethod));
			}
			int headerSize = NetPacket.GetHeaderSize(packetProperty);
			int mtu = this._mtu;
			if (length + headerSize <= mtu)
			{
				NetPacket packet = this._packetPool.GetPacket(headerSize + length);
				packet.Property = packetProperty;
				Buffer.BlockCopy(data, start, packet.RawData, headerSize, length);
				packet.UserData = userData;
				if (baseChannel == null)
				{
					Queue<NetPacket> unreliableChannel = this._unreliableChannel;
					lock (unreliableChannel)
					{
						this._unreliableChannel.Enqueue(packet);
						return;
					}
				}
				baseChannel.AddToQueue(packet);
				return;
			}
			if (deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod != DeliveryMethod.ReliableUnordered)
			{
				throw new TooBigPacketException("Unreliable or ReliableSequenced packet size exceeded maximum of " + (mtu - headerSize).ToString() + " bytes, Check allowed size by GetMaxSinglePacketSize()");
			}
			int num = mtu - headerSize - 6;
			int num2 = length / num + ((length % num == 0) ? 0 : 1);
			if (num2 > 65535)
			{
				throw new TooBigPacketException("Data was split in " + num2.ToString() + " fragments, which exceeds " + ushort.MaxValue.ToString());
			}
			ushort num3 = (ushort)Interlocked.Increment(ref this._fragmentId);
			ushort num4 = 0;
			while ((int)num4 < num2)
			{
				int num5 = ((length > num) ? num : length);
				NetPacket packet2 = this._packetPool.GetPacket(headerSize + num5 + 6);
				packet2.Property = packetProperty;
				packet2.UserData = userData;
				packet2.FragmentId = num3;
				packet2.FragmentPart = num4;
				packet2.FragmentsTotal = (ushort)num2;
				packet2.MarkFragmented();
				Buffer.BlockCopy(data, start + (int)num4 * num, packet2.RawData, 10, num5);
				baseChannel.AddToQueue(packet2);
				length -= num5;
				num4 += 1;
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000094C0 File Offset: 0x000076C0
		public void Disconnect(byte[] data)
		{
			this.NetManager.DisconnectPeer(this, data);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000094CF File Offset: 0x000076CF
		public void Disconnect(NetDataWriter writer)
		{
			this.NetManager.DisconnectPeer(this, writer);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000094DE File Offset: 0x000076DE
		public void Disconnect(byte[] data, int start, int count)
		{
			this.NetManager.DisconnectPeer(this, data, start, count);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000094EF File Offset: 0x000076EF
		public void Disconnect()
		{
			this.NetManager.DisconnectPeer(this);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00009500 File Offset: 0x00007700
		internal DisconnectResult ProcessDisconnect(NetPacket packet)
		{
			if ((this._connectionState != ConnectionState.Connected && this._connectionState != ConnectionState.Outgoing) || packet.Size < 9 || BitConverter.ToInt64(packet.RawData, 1) != this._connectTime || packet.ConnectionNumber != this._connectNum)
			{
				return DisconnectResult.None;
			}
			if (this._connectionState != ConnectionState.Connected)
			{
				return DisconnectResult.Reject;
			}
			return DisconnectResult.Disconnect;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000955C File Offset: 0x0000775C
		internal void AddToReliableChannelSendQueue(BaseChannel channel)
		{
			Queue<BaseChannel> channelSendQueue = this._channelSendQueue;
			lock (channelSendQueue)
			{
				this._channelSendQueue.Enqueue(channel);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000095A4 File Offset: 0x000077A4
		internal ShutdownResult Shutdown(byte[] data, int start, int length, bool force)
		{
			object shutdownLock = this._shutdownLock;
			ShutdownResult shutdownResult;
			lock (shutdownLock)
			{
				if (this._connectionState == ConnectionState.Disconnected || this._connectionState == ConnectionState.ShutdownRequested)
				{
					shutdownResult = ShutdownResult.None;
				}
				else
				{
					ShutdownResult shutdownResult2 = ((this._connectionState == ConnectionState.Connected) ? ShutdownResult.WasConnected : ShutdownResult.Success);
					if (force)
					{
						this._connectionState = ConnectionState.Disconnected;
						shutdownResult = shutdownResult2;
					}
					else
					{
						Interlocked.Exchange(ref this._timeSinceLastPacket, 0);
						this._shutdownPacket = new NetPacket(PacketProperty.Disconnect, length)
						{
							ConnectionNumber = this._connectNum
						};
						FastBitConverter.GetBytes(this._shutdownPacket.RawData, 1, this._connectTime);
						if (this._shutdownPacket.Size >= this._mtu)
						{
							NetDebug.WriteError("[Peer] Disconnect additional data size more than MTU - 8!", Array.Empty<object>());
						}
						else if (data != null && length > 0)
						{
							Buffer.BlockCopy(data, start, this._shutdownPacket.RawData, 9, length);
						}
						this._connectionState = ConnectionState.ShutdownRequested;
						this.NetManager.SendRaw(this._shutdownPacket, this.EndPoint);
						shutdownResult = shutdownResult2;
					}
				}
			}
			return shutdownResult;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000096B8 File Offset: 0x000078B8
		private void UpdateRoundTripTime(int roundTripTime)
		{
			this._rtt += roundTripTime;
			this._rttCount++;
			this._avgRtt = this._rtt / this._rttCount;
			this._resendDelay = 25.0 + (double)this._avgRtt * 2.1;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00009718 File Offset: 0x00007918
		internal void AddReliablePacket(DeliveryMethod method, NetPacket p)
		{
			if (!p.IsFragmented)
			{
				this.NetManager.CreateReceiveEvent(p, method, 4, this);
				return;
			}
			ushort fragmentId = p.FragmentId;
			NetPeer.IncomingFragments incomingFragments;
			if (!this._holdedFragments.TryGetValue(fragmentId, out incomingFragments))
			{
				incomingFragments = new NetPeer.IncomingFragments
				{
					Fragments = new NetPacket[(int)p.FragmentsTotal],
					ChannelId = p.ChannelId
				};
				this._holdedFragments.Add(fragmentId, incomingFragments);
			}
			NetPacket[] fragments = incomingFragments.Fragments;
			if ((int)p.FragmentPart >= fragments.Length || fragments[(int)p.FragmentPart] != null || p.ChannelId != incomingFragments.ChannelId)
			{
				this._packetPool.Recycle(p);
				NetDebug.WriteError("Invalid fragment packet", Array.Empty<object>());
				return;
			}
			fragments[(int)p.FragmentPart] = p;
			incomingFragments.ReceivedCount++;
			incomingFragments.TotalSize += p.Size - 10;
			if (incomingFragments.ReceivedCount != fragments.Length)
			{
				return;
			}
			NetPacket packet = this._packetPool.GetPacket(incomingFragments.TotalSize);
			int num = 0;
			for (int i = 0; i < incomingFragments.ReceivedCount; i++)
			{
				NetPacket netPacket = fragments[i];
				int num2 = netPacket.Size - 10;
				if (num + num2 > packet.RawData.Length)
				{
					this._holdedFragments.Remove(fragmentId);
					NetDebug.WriteError("Fragment error pos: {0} >= resultPacketSize: {1} , totalSize: {2}", new object[]
					{
						num + num2,
						packet.RawData.Length,
						incomingFragments.TotalSize
					});
					return;
				}
				Buffer.BlockCopy(netPacket.RawData, 10, packet.RawData, num, num2);
				num += num2;
				this._packetPool.Recycle(netPacket);
				fragments[i] = null;
			}
			this._holdedFragments.Remove(fragmentId);
			this.NetManager.CreateReceiveEvent(packet, method, 0, this);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000098F0 File Offset: 0x00007AF0
		private void ProcessMtuPacket(NetPacket packet)
		{
			if (packet.Size < NetConstants.PossibleMtu[0])
			{
				return;
			}
			int num = BitConverter.ToInt32(packet.RawData, 1);
			int num2 = BitConverter.ToInt32(packet.RawData, packet.Size - 4);
			if (num != packet.Size || num != num2 || num > NetConstants.MaxPacketSize)
			{
				NetDebug.WriteError("[MTU] Broken packet. RMTU {0}, EMTU {1}, PSIZE {2}", new object[] { num, num2, packet.Size });
				return;
			}
			if (packet.Property == PacketProperty.MtuCheck)
			{
				this._mtuCheckAttempts = 0;
				packet.Property = PacketProperty.MtuOk;
				this.NetManager.SendRawAndRecycle(packet, this.EndPoint);
				return;
			}
			if (num > this._mtu && !this._finishMtu)
			{
				if (num != NetConstants.PossibleMtu[this._mtuIdx + 1])
				{
					return;
				}
				object mtuMutex = this._mtuMutex;
				lock (mtuMutex)
				{
					this.SetMtu(this._mtuIdx + 1);
				}
				if (this._mtuIdx == NetConstants.PossibleMtu.Length - 1)
				{
					this._finishMtu = true;
				}
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00009A18 File Offset: 0x00007C18
		private void UpdateMtuLogic(int deltaTime)
		{
			if (this._finishMtu)
			{
				return;
			}
			this._mtuCheckTimer += deltaTime;
			if (this._mtuCheckTimer < 1000)
			{
				return;
			}
			this._mtuCheckTimer = 0;
			this._mtuCheckAttempts++;
			if (this._mtuCheckAttempts >= 4)
			{
				this._finishMtu = true;
				return;
			}
			object mtuMutex = this._mtuMutex;
			lock (mtuMutex)
			{
				if (this._mtuIdx < NetConstants.PossibleMtu.Length - 1)
				{
					int num = NetConstants.PossibleMtu[this._mtuIdx + 1] - this.NetManager.ExtraPacketSizeForLayer;
					NetPacket packet = this._packetPool.GetPacket(num);
					packet.Property = PacketProperty.MtuCheck;
					FastBitConverter.GetBytes(packet.RawData, 1, num);
					FastBitConverter.GetBytes(packet.RawData, packet.Size - 4, num);
					if (this.NetManager.SendRawAndRecycle(packet, this.EndPoint) <= 0)
					{
						this._finishMtu = true;
					}
				}
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00009B20 File Offset: 0x00007D20
		internal ConnectRequestResult ProcessConnectRequest(NetConnectRequestPacket connRequest)
		{
			ConnectionState connectionState = this._connectionState;
			if (connectionState <= ConnectionState.Connected)
			{
				if (connectionState != ConnectionState.Outgoing)
				{
					if (connectionState == ConnectionState.Connected)
					{
						if (connRequest.ConnectionTime == this._connectTime)
						{
							this.NetManager.SendRaw(this._connectAcceptPacket, this.EndPoint);
						}
						else if (connRequest.ConnectionTime > this._connectTime)
						{
							return ConnectRequestResult.Reconnection;
						}
					}
				}
				else
				{
					if (connRequest.ConnectionTime < this._connectTime)
					{
						return ConnectRequestResult.P2PLose;
					}
					if (connRequest.ConnectionTime == this._connectTime)
					{
						SocketAddress socketAddress = this.EndPoint.Serialize();
						byte[] targetAddress = connRequest.TargetAddress;
						for (int i = socketAddress.Size - 1; i >= 0; i--)
						{
							byte b = socketAddress[i];
							if (b != targetAddress[i] && b < targetAddress[i])
							{
								return ConnectRequestResult.P2PLose;
							}
						}
					}
				}
			}
			else if (connectionState == ConnectionState.ShutdownRequested || connectionState == ConnectionState.Disconnected)
			{
				if (connRequest.ConnectionTime >= this._connectTime)
				{
					return ConnectRequestResult.NewConnection;
				}
			}
			return ConnectRequestResult.None;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00009C04 File Offset: 0x00007E04
		internal void ProcessPacket(NetPacket packet)
		{
			if (this._connectionState == ConnectionState.Outgoing || this._connectionState == ConnectionState.Disconnected)
			{
				this._packetPool.Recycle(packet);
				return;
			}
			if (packet.Property == PacketProperty.ShutdownOk)
			{
				if (this._connectionState == ConnectionState.ShutdownRequested)
				{
					this._connectionState = ConnectionState.Disconnected;
				}
				this._packetPool.Recycle(packet);
				return;
			}
			if (packet.ConnectionNumber != this._connectNum)
			{
				this._packetPool.Recycle(packet);
				return;
			}
			Interlocked.Exchange(ref this._timeSinceLastPacket, 0);
			switch (packet.Property)
			{
			case PacketProperty.Unreliable:
				this.NetManager.CreateReceiveEvent(packet, DeliveryMethod.Unreliable, 1, this);
				return;
			case PacketProperty.Channeled:
			case PacketProperty.Ack:
			{
				if ((int)packet.ChannelId > this._channels.Length)
				{
					this._packetPool.Recycle(packet);
					return;
				}
				BaseChannel baseChannel = this._channels[(int)packet.ChannelId] ?? ((packet.Property == PacketProperty.Ack) ? null : this.CreateChannel(packet.ChannelId));
				if (baseChannel != null && !baseChannel.ProcessPacket(packet))
				{
					this._packetPool.Recycle(packet);
					return;
				}
				return;
			}
			case PacketProperty.Ping:
				if (NetUtils.RelativeSequenceNumber((int)packet.Sequence, (int)this._pongPacket.Sequence) > 0)
				{
					FastBitConverter.GetBytes(this._pongPacket.RawData, 3, DateTime.UtcNow.Ticks);
					this._pongPacket.Sequence = packet.Sequence;
					this.NetManager.SendRaw(this._pongPacket, this.EndPoint);
				}
				this._packetPool.Recycle(packet);
				return;
			case PacketProperty.Pong:
				if (packet.Sequence == this._pingPacket.Sequence)
				{
					this._pingTimer.Stop();
					int num = (int)this._pingTimer.ElapsedMilliseconds;
					this._remoteDelta = BitConverter.ToInt64(packet.RawData, 3) + (long)num * 10000L / 2L - DateTime.UtcNow.Ticks;
					this.UpdateRoundTripTime(num);
					this.NetManager.ConnectionLatencyUpdated(this, num / 2);
				}
				this._packetPool.Recycle(packet);
				return;
			case PacketProperty.MtuCheck:
			case PacketProperty.MtuOk:
				this.ProcessMtuPacket(packet);
				return;
			case PacketProperty.Merged:
			{
				int i = 1;
				while (i < packet.Size)
				{
					ushort num2 = BitConverter.ToUInt16(packet.RawData, i);
					i += 2;
					if (packet.RawData.Length - i < (int)num2)
					{
						break;
					}
					NetPacket packet2 = this._packetPool.GetPacket((int)num2);
					Buffer.BlockCopy(packet.RawData, i, packet2.RawData, 0, (int)num2);
					packet2.Size = (int)num2;
					if (!packet2.Verify())
					{
						break;
					}
					i += (int)num2;
					this.ProcessPacket(packet2);
				}
				this._packetPool.Recycle(packet);
				return;
			}
			}
			NetDebug.WriteError("Error! Unexpected packet type: " + packet.Property.ToString(), Array.Empty<object>());
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00009ED0 File Offset: 0x000080D0
		private void SendMerged()
		{
			if (this._mergeCount == 0)
			{
				return;
			}
			int num;
			if (this._mergeCount > 1)
			{
				num = this.NetManager.SendRaw(this._mergeData.RawData, 0, 1 + this._mergePos, this.EndPoint);
			}
			else
			{
				num = this.NetManager.SendRaw(this._mergeData.RawData, 3, this._mergePos - 2, this.EndPoint);
			}
			if (this.NetManager.EnableStatistics)
			{
				this.Statistics.IncrementPacketsSent();
				this.Statistics.AddBytesSent((long)num);
			}
			this._mergePos = 0;
			this._mergeCount = 0;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00009F70 File Offset: 0x00008170
		internal void SendUserData(NetPacket packet)
		{
			packet.ConnectionNumber = this._connectNum;
			int num = 1 + packet.Size + 2;
			if (num + 20 >= this._mtu)
			{
				int num2 = this.NetManager.SendRaw(packet, this.EndPoint);
				if (this.NetManager.EnableStatistics)
				{
					this.Statistics.IncrementPacketsSent();
					this.Statistics.AddBytesSent((long)num2);
				}
				return;
			}
			if (this._mergePos + num > this._mtu)
			{
				this.SendMerged();
			}
			FastBitConverter.GetBytes(this._mergeData.RawData, this._mergePos + 1, (ushort)packet.Size);
			Buffer.BlockCopy(packet.RawData, 0, this._mergeData.RawData, this._mergePos + 1 + 2, packet.Size);
			this._mergePos += packet.Size + 2;
			this._mergeCount++;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000A058 File Offset: 0x00008258
		internal void Update(int deltaTime)
		{
			Interlocked.Add(ref this._timeSinceLastPacket, deltaTime);
			ConnectionState connectionState = this._connectionState;
			if (connectionState <= ConnectionState.Connected)
			{
				if (connectionState == ConnectionState.Outgoing)
				{
					this._connectTimer += deltaTime;
					if (this._connectTimer > this.NetManager.ReconnectDelay)
					{
						this._connectTimer = 0;
						this._connectAttempts++;
						if (this._connectAttempts > this.NetManager.MaxConnectAttempts)
						{
							this.NetManager.DisconnectPeerForce(this, DisconnectReason.ConnectionFailed, SocketError.Success, null);
							return;
						}
						this.NetManager.SendRaw(this._connectRequestPacket, this.EndPoint);
					}
					return;
				}
				if (connectionState == ConnectionState.Connected)
				{
					if (this._timeSinceLastPacket > this.NetManager.DisconnectTimeout)
					{
						this.NetManager.DisconnectPeerForce(this, DisconnectReason.Timeout, SocketError.Success, null);
						return;
					}
				}
			}
			else if (connectionState != ConnectionState.ShutdownRequested)
			{
				if (connectionState == ConnectionState.Disconnected)
				{
					return;
				}
			}
			else
			{
				if (this._timeSinceLastPacket > this.NetManager.DisconnectTimeout)
				{
					this._connectionState = ConnectionState.Disconnected;
					return;
				}
				this._shutdownTimer += deltaTime;
				if (this._shutdownTimer >= 300)
				{
					this._shutdownTimer = 0;
					this.NetManager.SendRaw(this._shutdownPacket, this.EndPoint);
				}
				return;
			}
			this._pingSendTimer += deltaTime;
			if (this._pingSendTimer >= this.NetManager.PingInterval)
			{
				this._pingSendTimer = 0;
				NetPacket pingPacket = this._pingPacket;
				ushort sequence = pingPacket.Sequence;
				pingPacket.Sequence = sequence + 1;
				if (this._pingTimer.IsRunning)
				{
					this.UpdateRoundTripTime((int)this._pingTimer.ElapsedMilliseconds);
				}
				this._pingTimer.Reset();
				this._pingTimer.Start();
				this.NetManager.SendRaw(this._pingPacket, this.EndPoint);
			}
			this._rttResetTimer += deltaTime;
			if (this._rttResetTimer >= this.NetManager.PingInterval * 3)
			{
				this._rttResetTimer = 0;
				this._rtt = this._avgRtt;
				this._rttCount = 1;
			}
			this.UpdateMtuLogic(deltaTime);
			if (this._channelSendQueue.Count > 0)
			{
				Queue<BaseChannel> channelSendQueue = this._channelSendQueue;
				lock (channelSendQueue)
				{
					int count = this._channelSendQueue.Count;
					while (count-- > 0)
					{
						BaseChannel baseChannel = this._channelSendQueue.Dequeue();
						if (baseChannel.SendAndCheckQueue())
						{
							this._channelSendQueue.Enqueue(baseChannel);
						}
					}
				}
			}
			if (this._unreliableChannel.Count > 0)
			{
				Queue<NetPacket> unreliableChannel = this._unreliableChannel;
				lock (unreliableChannel)
				{
					while (this._unreliableChannel.Count > 0)
					{
						NetPacket netPacket = this._unreliableChannel.Dequeue();
						this.SendUserData(netPacket);
						this.NetManager.NetPacketPool.Recycle(netPacket);
					}
				}
			}
			this.SendMerged();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000A34C File Offset: 0x0000854C
		internal void RecycleAndDeliver(NetPacket packet)
		{
			if (packet.UserData != null)
			{
				if (packet.IsFragmented)
				{
					ushort num;
					this._deliveredFragments.TryGetValue(packet.FragmentId, out num);
					num += 1;
					if (num == packet.FragmentsTotal)
					{
						this.NetManager.MessageDelivered(this, packet.UserData);
						this._deliveredFragments.Remove(packet.FragmentId);
					}
					else
					{
						this._deliveredFragments[packet.FragmentId] = num;
					}
				}
				else
				{
					this.NetManager.MessageDelivered(this, packet.UserData);
				}
				packet.UserData = null;
			}
			this._packetPool.Recycle(packet);
		}

		// Token: 0x040001E4 RID: 484
		private int _rtt;

		// Token: 0x040001E5 RID: 485
		private int _avgRtt;

		// Token: 0x040001E6 RID: 486
		private int _rttCount;

		// Token: 0x040001E7 RID: 487
		private double _resendDelay = 27.0;

		// Token: 0x040001E8 RID: 488
		private int _pingSendTimer;

		// Token: 0x040001E9 RID: 489
		private int _rttResetTimer;

		// Token: 0x040001EA RID: 490
		private readonly Stopwatch _pingTimer = new Stopwatch();

		// Token: 0x040001EB RID: 491
		private int _timeSinceLastPacket;

		// Token: 0x040001EC RID: 492
		private long _remoteDelta;

		// Token: 0x040001ED RID: 493
		private readonly NetPacketPool _packetPool;

		// Token: 0x040001EE RID: 494
		private readonly object _shutdownLock = new object();

		// Token: 0x040001EF RID: 495
		internal volatile NetPeer NextPeer;

		// Token: 0x040001F0 RID: 496
		internal NetPeer PrevPeer;

		// Token: 0x040001F1 RID: 497
		private readonly Queue<NetPacket> _unreliableChannel;

		// Token: 0x040001F2 RID: 498
		private readonly Queue<BaseChannel> _channelSendQueue;

		// Token: 0x040001F3 RID: 499
		private readonly BaseChannel[] _channels;

		// Token: 0x040001F4 RID: 500
		private int _mtu;

		// Token: 0x040001F5 RID: 501
		private int _mtuIdx;

		// Token: 0x040001F6 RID: 502
		private bool _finishMtu;

		// Token: 0x040001F7 RID: 503
		private int _mtuCheckTimer;

		// Token: 0x040001F8 RID: 504
		private int _mtuCheckAttempts;

		// Token: 0x040001F9 RID: 505
		private const int MtuCheckDelay = 1000;

		// Token: 0x040001FA RID: 506
		private const int MaxMtuCheckAttempts = 4;

		// Token: 0x040001FB RID: 507
		private readonly object _mtuMutex = new object();

		// Token: 0x040001FC RID: 508
		private int _fragmentId;

		// Token: 0x040001FD RID: 509
		private readonly Dictionary<ushort, NetPeer.IncomingFragments> _holdedFragments;

		// Token: 0x040001FE RID: 510
		private readonly Dictionary<ushort, ushort> _deliveredFragments;

		// Token: 0x040001FF RID: 511
		private readonly NetPacket _mergeData;

		// Token: 0x04000200 RID: 512
		private int _mergePos;

		// Token: 0x04000201 RID: 513
		private int _mergeCount;

		// Token: 0x04000202 RID: 514
		private int _connectAttempts;

		// Token: 0x04000203 RID: 515
		private int _connectTimer;

		// Token: 0x04000204 RID: 516
		private long _connectTime;

		// Token: 0x04000205 RID: 517
		private byte _connectNum;

		// Token: 0x04000206 RID: 518
		private ConnectionState _connectionState;

		// Token: 0x04000207 RID: 519
		private NetPacket _shutdownPacket;

		// Token: 0x04000208 RID: 520
		private const int ShutdownDelay = 300;

		// Token: 0x04000209 RID: 521
		private int _shutdownTimer;

		// Token: 0x0400020A RID: 522
		private readonly NetPacket _pingPacket;

		// Token: 0x0400020B RID: 523
		private readonly NetPacket _pongPacket;

		// Token: 0x0400020C RID: 524
		private readonly NetPacket _connectRequestPacket;

		// Token: 0x0400020D RID: 525
		private readonly NetPacket _connectAcceptPacket;

		// Token: 0x0400020E RID: 526
		public readonly IPEndPoint EndPoint;

		// Token: 0x0400020F RID: 527
		public readonly NetManager NetManager;

		// Token: 0x04000210 RID: 528
		public readonly int Id;

		// Token: 0x04000211 RID: 529
		public object Tag;

		// Token: 0x04000212 RID: 530
		public readonly NetStatistics Statistics;

		// Token: 0x0200007C RID: 124
		private class IncomingFragments
		{
			// Token: 0x040002C4 RID: 708
			public NetPacket[] Fragments;

			// Token: 0x040002C5 RID: 709
			public int ReceivedCount;

			// Token: 0x040002C6 RID: 710
			public int TotalSize;

			// Token: 0x040002C7 RID: 711
			public byte ChannelId;
		}
	}
}
