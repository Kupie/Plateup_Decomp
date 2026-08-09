using System;
using System.Collections.Generic;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200004A RID: 74
	internal sealed class SequencedChannel : BaseChannel
	{
		// Token: 0x0600020D RID: 525 RVA: 0x0000B7E4 File Offset: 0x000099E4
		public SequencedChannel(NetPeer peer, bool reliable, byte id)
			: base(peer)
		{
			this._id = id;
			this._reliable = reliable;
			if (this._reliable)
			{
				this._ackPacket = new NetPacket(PacketProperty.Ack, 0)
				{
					ChannelId = id
				};
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000B818 File Offset: 0x00009A18
		protected override bool SendNextPackets()
		{
			if (this._reliable && this.OutgoingQueue.Count == 0)
			{
				long ticks = DateTime.UtcNow.Ticks;
				if ((double)(ticks - this._lastPacketSendTime) >= this.Peer.ResendDelay * 10000.0)
				{
					NetPacket lastPacket = this._lastPacket;
					if (lastPacket != null)
					{
						this._lastPacketSendTime = ticks;
						this.Peer.SendUserData(lastPacket);
					}
				}
			}
			else
			{
				Queue<NetPacket> outgoingQueue = this.OutgoingQueue;
				lock (outgoingQueue)
				{
					while (this.OutgoingQueue.Count > 0)
					{
						NetPacket netPacket = this.OutgoingQueue.Dequeue();
						this._localSequence = (this._localSequence + 1) % 32768;
						netPacket.Sequence = (ushort)this._localSequence;
						netPacket.ChannelId = this._id;
						this.Peer.SendUserData(netPacket);
						if (this._reliable && this.OutgoingQueue.Count == 0)
						{
							this._lastPacketSendTime = DateTime.UtcNow.Ticks;
							this._lastPacket = netPacket;
						}
						else
						{
							this.Peer.NetManager.NetPacketPool.Recycle(netPacket);
						}
					}
				}
			}
			if (this._reliable && this._mustSendAck)
			{
				this._mustSendAck = false;
				this._ackPacket.Sequence = this._remoteSequence;
				this.Peer.SendUserData(this._ackPacket);
			}
			return this._lastPacket != null;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000B9AC File Offset: 0x00009BAC
		public override bool ProcessPacket(NetPacket packet)
		{
			if (packet.IsFragmented)
			{
				return false;
			}
			if (packet.Property == PacketProperty.Ack)
			{
				if (this._reliable && this._lastPacket != null && packet.Sequence == this._lastPacket.Sequence)
				{
					this._lastPacket = null;
				}
				return false;
			}
			int num = NetUtils.RelativeSequenceNumber((int)packet.Sequence, (int)this._remoteSequence);
			bool flag = false;
			if (packet.Sequence < 32768 && num > 0)
			{
				if (this.Peer.NetManager.EnableStatistics)
				{
					this.Peer.Statistics.AddPacketLoss((long)(num - 1));
					this.Peer.NetManager.Statistics.AddPacketLoss((long)(num - 1));
				}
				this._remoteSequence = packet.Sequence;
				this.Peer.NetManager.CreateReceiveEvent(packet, this._reliable ? DeliveryMethod.ReliableSequenced : DeliveryMethod.Sequenced, 4, this.Peer);
				flag = true;
			}
			if (this._reliable)
			{
				this._mustSendAck = true;
				base.AddToPeerChannelSendQueue();
			}
			return flag;
		}

		// Token: 0x04000238 RID: 568
		private int _localSequence;

		// Token: 0x04000239 RID: 569
		private ushort _remoteSequence;

		// Token: 0x0400023A RID: 570
		private readonly bool _reliable;

		// Token: 0x0400023B RID: 571
		private NetPacket _lastPacket;

		// Token: 0x0400023C RID: 572
		private readonly NetPacket _ackPacket;

		// Token: 0x0400023D RID: 573
		private bool _mustSendAck;

		// Token: 0x0400023E RID: 574
		private readonly byte _id;

		// Token: 0x0400023F RID: 575
		private long _lastPacketSendTime;
	}
}
