using System;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000038 RID: 56
	public sealed class NetPacketReader : NetDataReader
	{
		// Token: 0x06000137 RID: 311 RVA: 0x00006BF4 File Offset: 0x00004DF4
		internal NetPacketReader(NetManager manager, NetEvent evt)
		{
			this._manager = manager;
			this._evt = evt;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00006C0A File Offset: 0x00004E0A
		internal void SetSource(NetPacket packet, int headerSize)
		{
			if (packet == null)
			{
				return;
			}
			this._packet = packet;
			base.SetSource(packet.RawData, headerSize, packet.Size);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00006C2A File Offset: 0x00004E2A
		internal void RecycleInternal()
		{
			base.Clear();
			if (this._packet != null)
			{
				this._manager.NetPacketPool.Recycle(this._packet);
			}
			this._packet = null;
			this._manager.RecycleEvent(this._evt);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00006C68 File Offset: 0x00004E68
		public void Recycle()
		{
			if (this._manager.AutoRecycle)
			{
				throw new Exception("Recycle called with AutoRecycle enabled");
			}
			this.RecycleInternal();
		}

		// Token: 0x0400016E RID: 366
		private NetPacket _packet;

		// Token: 0x0400016F RID: 367
		private readonly NetManager _manager;

		// Token: 0x04000170 RID: 368
		private readonly NetEvent _evt;
	}
}
