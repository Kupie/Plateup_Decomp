using System;
using System.Net;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200003D RID: 61
	internal sealed class NetConnectRequestPacket
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x00008A90 File Offset: 0x00006C90
		private NetConnectRequestPacket(long connectionTime, byte connectionNumber, byte[] targetAddress, NetDataReader data)
		{
			this.ConnectionTime = connectionTime;
			this.ConnectionNumber = connectionNumber;
			this.TargetAddress = targetAddress;
			this.Data = data;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00008AB5 File Offset: 0x00006CB5
		public static int GetProtocolId(NetPacket packet)
		{
			return BitConverter.ToInt32(packet.RawData, 1);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00008AC4 File Offset: 0x00006CC4
		public static NetConnectRequestPacket FromData(NetPacket packet)
		{
			if (packet.ConnectionNumber >= 4)
			{
				return null;
			}
			long num = BitConverter.ToInt64(packet.RawData, 5);
			int num2 = (int)packet.RawData[13];
			if (num2 != 16 && num2 != 28)
			{
				return null;
			}
			byte[] array = new byte[num2];
			Buffer.BlockCopy(packet.RawData, 14, array, 0, num2);
			NetDataReader netDataReader = new NetDataReader(null, 0, 0);
			if (packet.Size > 14 + num2)
			{
				netDataReader.SetSource(packet.RawData, 14 + num2, packet.Size);
			}
			return new NetConnectRequestPacket(num, packet.ConnectionNumber, array, netDataReader);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00008B50 File Offset: 0x00006D50
		public static NetPacket Make(NetDataWriter connectData, SocketAddress addressBytes, long connectId)
		{
			NetPacket netPacket = new NetPacket(PacketProperty.ConnectRequest, connectData.Length + addressBytes.Size);
			FastBitConverter.GetBytes(netPacket.RawData, 1, 11);
			FastBitConverter.GetBytes(netPacket.RawData, 5, connectId);
			netPacket.RawData[13] = (byte)addressBytes.Size;
			for (int i = 0; i < addressBytes.Size; i++)
			{
				netPacket.RawData[14 + i] = addressBytes[i];
			}
			Buffer.BlockCopy(connectData.Data, 0, netPacket.RawData, 14 + addressBytes.Size, connectData.Length);
			return netPacket;
		}

		// Token: 0x040001C5 RID: 453
		public const int HeaderSize = 14;

		// Token: 0x040001C6 RID: 454
		public readonly long ConnectionTime;

		// Token: 0x040001C7 RID: 455
		public readonly byte ConnectionNumber;

		// Token: 0x040001C8 RID: 456
		public readonly byte[] TargetAddress;

		// Token: 0x040001C9 RID: 457
		public readonly NetDataReader Data;
	}
}
