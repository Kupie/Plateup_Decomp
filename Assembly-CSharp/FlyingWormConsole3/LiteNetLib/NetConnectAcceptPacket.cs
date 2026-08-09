using System;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200003E RID: 62
	internal sealed class NetConnectAcceptPacket
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x00008BE1 File Offset: 0x00006DE1
		private NetConnectAcceptPacket(long connectionId, byte connectionNumber, bool isReusedPeer)
		{
			this.ConnectionId = connectionId;
			this.ConnectionNumber = connectionNumber;
			this.IsReusedPeer = isReusedPeer;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00008C00 File Offset: 0x00006E00
		public static NetConnectAcceptPacket FromData(NetPacket packet)
		{
			if (packet.Size > 11)
			{
				return null;
			}
			long num = BitConverter.ToInt64(packet.RawData, 1);
			byte b = packet.RawData[9];
			if (b >= 4)
			{
				return null;
			}
			byte b2 = packet.RawData[10];
			if (b2 > 1)
			{
				return null;
			}
			return new NetConnectAcceptPacket(num, b, b2 == 1);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00008C51 File Offset: 0x00006E51
		public static NetPacket Make(long connectId, byte connectNum, bool reusedPeer)
		{
			NetPacket netPacket = new NetPacket(PacketProperty.ConnectAccept, 0);
			FastBitConverter.GetBytes(netPacket.RawData, 1, connectId);
			netPacket.RawData[9] = connectNum;
			netPacket.RawData[10] = (reusedPeer ? 1 : 0);
			return netPacket;
		}

		// Token: 0x040001CA RID: 458
		public const int Size = 11;

		// Token: 0x040001CB RID: 459
		public readonly long ConnectionId;

		// Token: 0x040001CC RID: 460
		public readonly byte ConnectionNumber;

		// Token: 0x040001CD RID: 461
		public readonly bool IsReusedPeer;
	}
}
