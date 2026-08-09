using System;
using System.Collections.Generic;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000049 RID: 73
	internal sealed class ReliableChannel : BaseChannel
	{
		// Token: 0x06000209 RID: 521 RVA: 0x0000B17C File Offset: 0x0000937C
		public ReliableChannel(NetPeer peer, bool ordered, byte id)
			: base(peer)
		{
			this._id = id;
			this._windowSize = 64;
			this._ordered = ordered;
			this._pendingPackets = new ReliableChannel.PendingPacket[this._windowSize];
			for (int i = 0; i < this._pendingPackets.Length; i++)
			{
				this._pendingPackets[i] = default(ReliableChannel.PendingPacket);
			}
			if (this._ordered)
			{
				this._deliveryMethod = DeliveryMethod.ReliableOrdered;
				this._receivedPackets = new NetPacket[this._windowSize];
			}
			else
			{
				this._deliveryMethod = DeliveryMethod.ReliableUnordered;
				this._earlyReceived = new bool[this._windowSize];
			}
			this._localWindowStart = 0;
			this._localSeqence = 0;
			this._remoteSequence = 0;
			this._remoteWindowStart = 0;
			this._outgoingAcks = new NetPacket(PacketProperty.Ack, (this._windowSize - 1) / 8 + 2)
			{
				ChannelId = id
			};
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000B254 File Offset: 0x00009454
		private void ProcessAck(NetPacket packet)
		{
			if (packet.Size != this._outgoingAcks.Size)
			{
				return;
			}
			ushort sequence = packet.Sequence;
			int num = NetUtils.RelativeSequenceNumber(this._localWindowStart, (int)sequence);
			if (sequence >= 32768 || num < 0)
			{
				return;
			}
			if (num >= this._windowSize)
			{
				return;
			}
			byte[] rawData = packet.RawData;
			ReliableChannel.PendingPacket[] pendingPackets = this._pendingPackets;
			lock (pendingPackets)
			{
				for (int num2 = this._localWindowStart; num2 != this._localSeqence; num2 = (num2 + 1) % 32768)
				{
					if (NetUtils.RelativeSequenceNumber(num2, (int)sequence) >= this._windowSize)
					{
						break;
					}
					int num3 = num2 % this._windowSize;
					int num4 = 4 + num3 / 8;
					int num5 = num3 % 8;
					if (((int)rawData[num4] & (1 << num5)) == 0)
					{
						if (this.Peer.NetManager.EnableStatistics)
						{
							this.Peer.Statistics.IncrementPacketLoss();
							this.Peer.NetManager.Statistics.IncrementPacketLoss();
						}
					}
					else
					{
						if (num2 == this._localWindowStart)
						{
							this._localWindowStart = (this._localWindowStart + 1) % 32768;
						}
						this._pendingPackets[num3].Clear(this.Peer);
					}
				}
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000B3A8 File Offset: 0x000095A8
		protected override bool SendNextPackets()
		{
			if (this._mustSendAcks)
			{
				this._mustSendAcks = false;
				NetPacket outgoingAcks = this._outgoingAcks;
				lock (outgoingAcks)
				{
					this.Peer.SendUserData(this._outgoingAcks);
				}
			}
			long ticks = DateTime.UtcNow.Ticks;
			bool flag2 = false;
			ReliableChannel.PendingPacket[] pendingPackets = this._pendingPackets;
			lock (pendingPackets)
			{
				Queue<NetPacket> outgoingQueue = this.OutgoingQueue;
				lock (outgoingQueue)
				{
					while (this.OutgoingQueue.Count > 0)
					{
						if (NetUtils.RelativeSequenceNumber(this._localSeqence, this._localWindowStart) >= this._windowSize)
						{
							break;
						}
						NetPacket netPacket = this.OutgoingQueue.Dequeue();
						netPacket.Sequence = (ushort)this._localSeqence;
						netPacket.ChannelId = this._id;
						this._pendingPackets[this._localSeqence % this._windowSize].Init(netPacket);
						this._localSeqence = (this._localSeqence + 1) % 32768;
					}
				}
				for (int num = this._localWindowStart; num != this._localSeqence; num = (num + 1) % 32768)
				{
					bool flag4;
					this._pendingPackets[num % this._windowSize].TrySend(ticks, this.Peer, out flag4);
					if (flag4)
					{
						flag2 = true;
					}
				}
			}
			return flag2 || this._mustSendAcks || this.OutgoingQueue.Count > 0;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000B55C File Offset: 0x0000975C
		public override bool ProcessPacket(NetPacket packet)
		{
			if (packet.Property == PacketProperty.Ack)
			{
				this.ProcessAck(packet);
				return false;
			}
			int sequence = (int)packet.Sequence;
			if (sequence >= 32768)
			{
				return false;
			}
			int num = NetUtils.RelativeSequenceNumber(sequence, this._remoteWindowStart);
			if (NetUtils.RelativeSequenceNumber(sequence, this._remoteSequence) > this._windowSize)
			{
				return false;
			}
			if (num < 0)
			{
				return false;
			}
			if (num >= this._windowSize * 2)
			{
				return false;
			}
			NetPacket outgoingAcks = this._outgoingAcks;
			int num3;
			lock (outgoingAcks)
			{
				int num4;
				int num5;
				if (num >= this._windowSize)
				{
					int num2 = (this._remoteWindowStart + num - this._windowSize + 1) % 32768;
					this._outgoingAcks.Sequence = (ushort)num2;
					while (this._remoteWindowStart != num2)
					{
						num3 = this._remoteWindowStart % this._windowSize;
						num4 = 4 + num3 / 8;
						num5 = num3 % 8;
						byte[] rawData = this._outgoingAcks.RawData;
						int num6 = num4;
						rawData[num6] &= (byte)(~(byte)(1 << num5));
						this._remoteWindowStart = (this._remoteWindowStart + 1) % 32768;
					}
				}
				this._mustSendAcks = true;
				num3 = sequence % this._windowSize;
				num4 = 4 + num3 / 8;
				num5 = num3 % 8;
				if (((int)this._outgoingAcks.RawData[num4] & (1 << num5)) != 0)
				{
					return false;
				}
				byte[] rawData2 = this._outgoingAcks.RawData;
				int num7 = num4;
				rawData2[num7] |= (byte)(1 << num5);
			}
			base.AddToPeerChannelSendQueue();
			if (sequence == this._remoteSequence)
			{
				this.Peer.AddReliablePacket(this._deliveryMethod, packet);
				this._remoteSequence = (this._remoteSequence + 1) % 32768;
				if (this._ordered)
				{
					NetPacket netPacket;
					while ((netPacket = this._receivedPackets[this._remoteSequence % this._windowSize]) != null)
					{
						this._receivedPackets[this._remoteSequence % this._windowSize] = null;
						this.Peer.AddReliablePacket(this._deliveryMethod, netPacket);
						this._remoteSequence = (this._remoteSequence + 1) % 32768;
					}
				}
				else
				{
					while (this._earlyReceived[this._remoteSequence % this._windowSize])
					{
						this._earlyReceived[this._remoteSequence % this._windowSize] = false;
						this._remoteSequence = (this._remoteSequence + 1) % 32768;
					}
				}
				return true;
			}
			if (this._ordered)
			{
				this._receivedPackets[num3] = packet;
			}
			else
			{
				this._earlyReceived[num3] = true;
				this.Peer.AddReliablePacket(this._deliveryMethod, packet);
			}
			return true;
		}

		// Token: 0x0400022A RID: 554
		private readonly NetPacket _outgoingAcks;

		// Token: 0x0400022B RID: 555
		private readonly ReliableChannel.PendingPacket[] _pendingPackets;

		// Token: 0x0400022C RID: 556
		private readonly NetPacket[] _receivedPackets;

		// Token: 0x0400022D RID: 557
		private readonly bool[] _earlyReceived;

		// Token: 0x0400022E RID: 558
		private int _localSeqence;

		// Token: 0x0400022F RID: 559
		private int _remoteSequence;

		// Token: 0x04000230 RID: 560
		private int _localWindowStart;

		// Token: 0x04000231 RID: 561
		private int _remoteWindowStart;

		// Token: 0x04000232 RID: 562
		private bool _mustSendAcks;

		// Token: 0x04000233 RID: 563
		private readonly DeliveryMethod _deliveryMethod;

		// Token: 0x04000234 RID: 564
		private readonly bool _ordered;

		// Token: 0x04000235 RID: 565
		private readonly int _windowSize;

		// Token: 0x04000236 RID: 566
		private const int BitsInByte = 8;

		// Token: 0x04000237 RID: 567
		private readonly byte _id;

		// Token: 0x0200007D RID: 125
		private struct PendingPacket
		{
			// Token: 0x0600039B RID: 923 RVA: 0x0000F444 File Offset: 0x0000D644
			public override string ToString()
			{
				if (this._packet != null)
				{
					return this._packet.Sequence.ToString();
				}
				return "Empty";
			}

			// Token: 0x0600039C RID: 924 RVA: 0x0000F472 File Offset: 0x0000D672
			public void Init(NetPacket packet)
			{
				this._packet = packet;
				this._isSent = false;
			}

			// Token: 0x0600039D RID: 925 RVA: 0x0000F484 File Offset: 0x0000D684
			public void TrySend(long currentTime, NetPeer peer, out bool hasPacket)
			{
				if (this._packet == null)
				{
					hasPacket = false;
					return;
				}
				hasPacket = true;
				if (this._isSent)
				{
					double num = peer.ResendDelay * 10000.0;
					if ((double)(currentTime - this._timeStamp) < num)
					{
						return;
					}
				}
				this._timeStamp = currentTime;
				this._isSent = true;
				peer.SendUserData(this._packet);
			}

			// Token: 0x0600039E RID: 926 RVA: 0x0000F4E0 File Offset: 0x0000D6E0
			public bool Clear(NetPeer peer)
			{
				if (this._packet != null)
				{
					peer.RecycleAndDeliver(this._packet);
					this._packet = null;
					return true;
				}
				return false;
			}

			// Token: 0x040002C8 RID: 712
			private NetPacket _packet;

			// Token: 0x040002C9 RID: 713
			private long _timeStamp;

			// Token: 0x040002CA RID: 714
			private bool _isSent;
		}
	}
}
