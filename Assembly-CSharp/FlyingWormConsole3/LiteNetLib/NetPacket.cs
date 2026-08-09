using System;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200003C RID: 60
	internal sealed class NetPacket
	{
		// Token: 0x0600018F RID: 399 RVA: 0x0000880C File Offset: 0x00006A0C
		static NetPacket()
		{
			for (int i = 0; i < NetPacket.HeaderSizes.Length; i++)
			{
				switch ((byte)i)
				{
				case 1:
				case 2:
					NetPacket.HeaderSizes[i] = 4;
					break;
				case 3:
					NetPacket.HeaderSizes[i] = 3;
					break;
				case 4:
					NetPacket.HeaderSizes[i] = 11;
					break;
				case 5:
					NetPacket.HeaderSizes[i] = 14;
					break;
				case 6:
					NetPacket.HeaderSizes[i] = 11;
					break;
				case 7:
					NetPacket.HeaderSizes[i] = 9;
					break;
				default:
					NetPacket.HeaderSizes[i] = 1;
					break;
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000190 RID: 400 RVA: 0x000088C6 File Offset: 0x00006AC6
		// (set) Token: 0x06000191 RID: 401 RVA: 0x000088D4 File Offset: 0x00006AD4
		public PacketProperty Property
		{
			get
			{
				return (PacketProperty)(this.RawData[0] & 31);
			}
			set
			{
				this.RawData[0] = (this.RawData[0] & 224) | (byte)value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000192 RID: 402 RVA: 0x000088EF File Offset: 0x00006AEF
		// (set) Token: 0x06000193 RID: 403 RVA: 0x000088FF File Offset: 0x00006AFF
		public byte ConnectionNumber
		{
			get
			{
				return (byte)((this.RawData[0] & 96) >> 5);
			}
			set
			{
				this.RawData[0] = (byte)((int)(this.RawData[0] & 159) | ((int)value << 5));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0000891C File Offset: 0x00006B1C
		// (set) Token: 0x06000195 RID: 405 RVA: 0x0000892A File Offset: 0x00006B2A
		public ushort Sequence
		{
			get
			{
				return BitConverter.ToUInt16(this.RawData, 1);
			}
			set
			{
				FastBitConverter.GetBytes(this.RawData, 1, value);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00008939 File Offset: 0x00006B39
		public bool IsFragmented
		{
			get
			{
				return (this.RawData[0] & 128) > 0;
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000894C File Offset: 0x00006B4C
		public void MarkFragmented()
		{
			byte[] rawData = this.RawData;
			int num = 0;
			rawData[num] |= 128;
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00008964 File Offset: 0x00006B64
		// (set) Token: 0x06000199 RID: 409 RVA: 0x0000896E File Offset: 0x00006B6E
		public byte ChannelId
		{
			get
			{
				return this.RawData[3];
			}
			set
			{
				this.RawData[3] = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00008979 File Offset: 0x00006B79
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00008987 File Offset: 0x00006B87
		public ushort FragmentId
		{
			get
			{
				return BitConverter.ToUInt16(this.RawData, 4);
			}
			set
			{
				FastBitConverter.GetBytes(this.RawData, 4, value);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00008996 File Offset: 0x00006B96
		// (set) Token: 0x0600019D RID: 413 RVA: 0x000089A4 File Offset: 0x00006BA4
		public ushort FragmentPart
		{
			get
			{
				return BitConverter.ToUInt16(this.RawData, 6);
			}
			set
			{
				FastBitConverter.GetBytes(this.RawData, 6, value);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600019E RID: 414 RVA: 0x000089B3 File Offset: 0x00006BB3
		// (set) Token: 0x0600019F RID: 415 RVA: 0x000089C1 File Offset: 0x00006BC1
		public ushort FragmentsTotal
		{
			get
			{
				return BitConverter.ToUInt16(this.RawData, 8);
			}
			set
			{
				FastBitConverter.GetBytes(this.RawData, 8, value);
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000089D0 File Offset: 0x00006BD0
		public NetPacket(int size)
		{
			this.RawData = new byte[size];
			this.Size = size;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000089EB File Offset: 0x00006BEB
		public NetPacket(PacketProperty property, int size)
		{
			size += NetPacket.GetHeaderSize(property);
			this.RawData = new byte[size];
			this.Property = property;
			this.Size = size;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00008A17 File Offset: 0x00006C17
		public static int GetHeaderSize(PacketProperty property)
		{
			return NetPacket.HeaderSizes[(int)property];
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00008A20 File Offset: 0x00006C20
		public int GetHeaderSize()
		{
			return NetPacket.HeaderSizes[(int)(this.RawData[0] & 31)];
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00008A34 File Offset: 0x00006C34
		public bool Verify()
		{
			byte b = this.RawData[0] & 31;
			if ((int)b > NetPacket.LastProperty)
			{
				return false;
			}
			int num = NetPacket.HeaderSizes[(int)b];
			bool flag = (this.RawData[0] & 128) > 0;
			return this.Size >= num && (!flag || this.Size >= num + 6);
		}

		// Token: 0x040001BF RID: 447
		private static readonly int LastProperty = Enum.GetValues(typeof(PacketProperty)).Length;

		// Token: 0x040001C0 RID: 448
		private static readonly int[] HeaderSizes = new int[NetPacket.LastProperty + 1];

		// Token: 0x040001C1 RID: 449
		public byte[] RawData;

		// Token: 0x040001C2 RID: 450
		public int Size;

		// Token: 0x040001C3 RID: 451
		public object UserData;

		// Token: 0x040001C4 RID: 452
		public NetPacket Next;
	}
}
