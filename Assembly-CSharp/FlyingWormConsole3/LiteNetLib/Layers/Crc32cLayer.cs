using System;
using System.Net;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib.Layers
{
	// Token: 0x02000058 RID: 88
	public sealed class Crc32cLayer : PacketLayerBase
	{
		// Token: 0x060002F3 RID: 755 RVA: 0x0000E0C6 File Offset: 0x0000C2C6
		public Crc32cLayer()
			: base(4)
		{
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		public override void ProcessInboundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
		{
			if (length < 5)
			{
				NetDebug.WriteError("[NM] DataReceived size: bad!", Array.Empty<object>());
				length = 0;
				return;
			}
			int num = length - 4;
			if (CRC32C.Compute(data, offset, num) != BitConverter.ToUInt32(data, num))
			{
				length = 0;
				return;
			}
			length -= 4;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000E11E File Offset: 0x0000C31E
		public override void ProcessOutBoundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
		{
			FastBitConverter.GetBytes(data, length, CRC32C.Compute(data, offset, length));
			length += 4;
		}
	}
}
