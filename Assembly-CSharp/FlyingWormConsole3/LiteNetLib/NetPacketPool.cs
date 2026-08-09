using System;
using System.Threading;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200003F RID: 63
	internal sealed class NetPacketPool
	{
		// Token: 0x060001AC RID: 428 RVA: 0x00008C84 File Offset: 0x00006E84
		public NetPacket GetWithData(PacketProperty property, byte[] data, int start, int length)
		{
			int headerSize = NetPacket.GetHeaderSize(property);
			NetPacket packet = this.GetPacket(length + headerSize);
			packet.Property = property;
			Buffer.BlockCopy(data, start, packet.RawData, headerSize, length);
			return packet;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00008CBB File Offset: 0x00006EBB
		public NetPacket GetWithProperty(PacketProperty property, int size)
		{
			NetPacket packet = this.GetPacket(size + NetPacket.GetHeaderSize(property));
			packet.Property = property;
			return packet;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00008CD2 File Offset: 0x00006ED2
		public NetPacket GetWithProperty(PacketProperty property)
		{
			NetPacket packet = this.GetPacket(NetPacket.GetHeaderSize(property));
			packet.Property = property;
			return packet;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00008CE8 File Offset: 0x00006EE8
		public NetPacket GetPacket(int size)
		{
			if (size > NetConstants.MaxPacketSize)
			{
				return new NetPacket(size);
			}
			object @lock = this._lock;
			NetPacket head;
			lock (@lock)
			{
				head = this._head;
				if (head == null)
				{
					return new NetPacket(size);
				}
				this._head = this._head.Next;
			}
			Interlocked.Decrement(ref this._count);
			head.Size = size;
			if (head.RawData.Length < size)
			{
				head.RawData = new byte[size];
			}
			return head;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00008D84 File Offset: 0x00006F84
		public void Recycle(NetPacket packet)
		{
			if (packet.RawData.Length > NetConstants.MaxPacketSize || this._count >= 1000)
			{
				return;
			}
			Interlocked.Increment(ref this._count);
			packet.RawData[0] = 0;
			object @lock = this._lock;
			lock (@lock)
			{
				packet.Next = this._head;
				this._head = packet;
			}
		}

		// Token: 0x040001CE RID: 462
		private NetPacket _head;

		// Token: 0x040001CF RID: 463
		private int _count;

		// Token: 0x040001D0 RID: 464
		private readonly object _lock = new object();
	}
}
