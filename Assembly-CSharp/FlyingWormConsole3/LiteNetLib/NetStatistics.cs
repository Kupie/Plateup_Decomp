using System;
using System.Threading;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000046 RID: 70
	public sealed class NetStatistics
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000ACAC File Offset: 0x00008EAC
		public long PacketsSent
		{
			get
			{
				return Interlocked.Read(ref this._packetsSent);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000ACB9 File Offset: 0x00008EB9
		public long PacketsReceived
		{
			get
			{
				return Interlocked.Read(ref this._packetsReceived);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000ACC6 File Offset: 0x00008EC6
		public long BytesSent
		{
			get
			{
				return Interlocked.Read(ref this._bytesSent);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000ACD3 File Offset: 0x00008ED3
		public long BytesReceived
		{
			get
			{
				return Interlocked.Read(ref this._bytesReceived);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000ACE0 File Offset: 0x00008EE0
		public long PacketLoss
		{
			get
			{
				return Interlocked.Read(ref this._packetLoss);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000ACF0 File Offset: 0x00008EF0
		public long PacketLossPercent
		{
			get
			{
				long packetsSent = this.PacketsSent;
				long packetLoss = this.PacketLoss;
				if (packetsSent != 0L)
				{
					return packetLoss * 100L / packetsSent;
				}
				return 0L;
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000AD18 File Offset: 0x00008F18
		public void Reset()
		{
			Interlocked.Exchange(ref this._packetsSent, 0L);
			Interlocked.Exchange(ref this._packetsReceived, 0L);
			Interlocked.Exchange(ref this._bytesSent, 0L);
			Interlocked.Exchange(ref this._bytesReceived, 0L);
			Interlocked.Exchange(ref this._packetLoss, 0L);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000AD6B File Offset: 0x00008F6B
		public void IncrementPacketsSent()
		{
			Interlocked.Increment(ref this._packetsSent);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000AD79 File Offset: 0x00008F79
		public void IncrementPacketsReceived()
		{
			Interlocked.Increment(ref this._packetsReceived);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000AD87 File Offset: 0x00008F87
		public void AddBytesSent(long bytesSent)
		{
			Interlocked.Add(ref this._bytesSent, bytesSent);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000AD96 File Offset: 0x00008F96
		public void AddBytesReceived(long bytesReceived)
		{
			Interlocked.Add(ref this._bytesReceived, bytesReceived);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000ADA5 File Offset: 0x00008FA5
		public void IncrementPacketLoss()
		{
			Interlocked.Increment(ref this._packetLoss);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000ADB3 File Offset: 0x00008FB3
		public void AddPacketLoss(long packetLoss)
		{
			Interlocked.Add(ref this._packetLoss, packetLoss);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000ADC4 File Offset: 0x00008FC4
		public override string ToString()
		{
			return string.Format("BytesReceived: {0}\nPacketsReceived: {1}\nBytesSent: {2}\nPacketsSent: {3}\nPacketLoss: {4}\nPacketLossPercent: {5}\n", new object[] { this.BytesReceived, this.PacketsReceived, this.BytesSent, this.PacketsSent, this.PacketLoss, this.PacketLossPercent });
		}

		// Token: 0x04000220 RID: 544
		private long _packetsSent;

		// Token: 0x04000221 RID: 545
		private long _packetsReceived;

		// Token: 0x04000222 RID: 546
		private long _bytesSent;

		// Token: 0x04000223 RID: 547
		private long _bytesReceived;

		// Token: 0x04000224 RID: 548
		private long _packetLoss;
	}
}
