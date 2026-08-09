using System;
using System.Collections.Generic;
using System.Threading;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000022 RID: 34
	internal abstract class BaseChannel
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005DFB File Offset: 0x00003FFB
		public int PacketsInQueue
		{
			get
			{
				return this.OutgoingQueue.Count;
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005E08 File Offset: 0x00004008
		protected BaseChannel(NetPeer peer)
		{
			this.Peer = peer;
			this.OutgoingQueue = new Queue<NetPacket>(64);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005E24 File Offset: 0x00004024
		public void AddToQueue(NetPacket packet)
		{
			Queue<NetPacket> outgoingQueue = this.OutgoingQueue;
			lock (outgoingQueue)
			{
				this.OutgoingQueue.Enqueue(packet);
			}
			this.AddToPeerChannelSendQueue();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005E70 File Offset: 0x00004070
		protected void AddToPeerChannelSendQueue()
		{
			if (Interlocked.CompareExchange(ref this._isAddedToPeerChannelSendQueue, 1, 0) == 0)
			{
				this.Peer.AddToReliableChannelSendQueue(this);
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00005E8D File Offset: 0x0000408D
		public bool SendAndCheckQueue()
		{
			bool flag = this.SendNextPackets();
			if (!flag)
			{
				Interlocked.Exchange(ref this._isAddedToPeerChannelSendQueue, 0);
			}
			return flag;
		}

		// Token: 0x060000D8 RID: 216
		protected abstract bool SendNextPackets();

		// Token: 0x060000D9 RID: 217
		public abstract bool ProcessPacket(NetPacket packet);

		// Token: 0x04000117 RID: 279
		protected readonly NetPeer Peer;

		// Token: 0x04000118 RID: 280
		protected readonly Queue<NetPacket> OutgoingQueue;

		// Token: 0x04000119 RID: 281
		private int _isAddedToPeerChannelSendQueue;
	}
}
