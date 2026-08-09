using System;
using System.Net;

namespace FlyingWormConsole3.LiteNetLib.Layers
{
	// Token: 0x02000059 RID: 89
	public abstract class PacketLayerBase
	{
		// Token: 0x060002F6 RID: 758 RVA: 0x0000E13E File Offset: 0x0000C33E
		protected PacketLayerBase(int extraPacketSizeForLayer)
		{
			this.ExtraPacketSizeForLayer = extraPacketSizeForLayer;
		}

		// Token: 0x060002F7 RID: 759
		public abstract void ProcessInboundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length);

		// Token: 0x060002F8 RID: 760
		public abstract void ProcessOutBoundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length);

		// Token: 0x04000262 RID: 610
		public readonly int ExtraPacketSizeForLayer;
	}
}
