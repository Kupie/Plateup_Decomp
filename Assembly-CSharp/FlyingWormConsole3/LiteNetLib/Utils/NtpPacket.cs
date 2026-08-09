using System;

namespace FlyingWormConsole3.LiteNetLib.Utils
{
	// Token: 0x02000054 RID: 84
	public class NtpPacket
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000DB7B File Offset: 0x0000BD7B
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000DB83 File Offset: 0x0000BD83
		public byte[] Bytes { get; private set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000DB8C File Offset: 0x0000BD8C
		public NtpLeapIndicator LeapIndicator
		{
			get
			{
				return (NtpLeapIndicator)((this.Bytes[0] & 192) >> 6);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000DB9E File Offset: 0x0000BD9E
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0000DBAD File Offset: 0x0000BDAD
		public int VersionNumber
		{
			get
			{
				return (this.Bytes[0] & 56) >> 3;
			}
			private set
			{
				this.Bytes[0] = (byte)(((int)this.Bytes[0] & -57) | (value << 3));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000DBC7 File Offset: 0x0000BDC7
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000DBD3 File Offset: 0x0000BDD3
		public NtpMode Mode
		{
			get
			{
				return (NtpMode)(this.Bytes[0] & 7);
			}
			private set
			{
				this.Bytes[0] = (byte)(((NtpMode)this.Bytes[0] & (NtpMode)(-8)) | value);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000DBEB File Offset: 0x0000BDEB
		public int Stratum
		{
			get
			{
				return (int)this.Bytes[1];
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000DBF5 File Offset: 0x0000BDF5
		public int Poll
		{
			get
			{
				return (int)this.Bytes[2];
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000DBFF File Offset: 0x0000BDFF
		public int Precision
		{
			get
			{
				return (int)((sbyte)this.Bytes[3]);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000DC0A File Offset: 0x0000BE0A
		public TimeSpan RootDelay
		{
			get
			{
				return this.GetTimeSpan32(4);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000DC13 File Offset: 0x0000BE13
		public TimeSpan RootDispersion
		{
			get
			{
				return this.GetTimeSpan32(8);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000DC1C File Offset: 0x0000BE1C
		public uint ReferenceId
		{
			get
			{
				return this.GetUInt32BE(12);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000DC26 File Offset: 0x0000BE26
		public DateTime? ReferenceTimestamp
		{
			get
			{
				return this.GetDateTime64(16);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000DC30 File Offset: 0x0000BE30
		public DateTime? OriginTimestamp
		{
			get
			{
				return this.GetDateTime64(24);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000DC3A File Offset: 0x0000BE3A
		public DateTime? ReceiveTimestamp
		{
			get
			{
				return this.GetDateTime64(32);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0000DC44 File Offset: 0x0000BE44
		// (set) Token: 0x060002DB RID: 731 RVA: 0x0000DC4E File Offset: 0x0000BE4E
		public DateTime? TransmitTimestamp
		{
			get
			{
				return this.GetDateTime64(40);
			}
			private set
			{
				this.SetDateTime64(40, value);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000DC59 File Offset: 0x0000BE59
		// (set) Token: 0x060002DD RID: 733 RVA: 0x0000DC61 File Offset: 0x0000BE61
		public DateTime? DestinationTimestamp { get; private set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000DC6C File Offset: 0x0000BE6C
		public TimeSpan RoundTripTime
		{
			get
			{
				this.CheckTimestamps();
				return this.ReceiveTimestamp.Value - this.OriginTimestamp.Value + (this.DestinationTimestamp.Value - this.TransmitTimestamp.Value);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000DCC8 File Offset: 0x0000BEC8
		public TimeSpan CorrectionOffset
		{
			get
			{
				this.CheckTimestamps();
				return TimeSpan.FromTicks((this.ReceiveTimestamp.Value - this.OriginTimestamp.Value - (this.DestinationTimestamp.Value - this.TransmitTimestamp.Value)).Ticks / 2L);
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000DD32 File Offset: 0x0000BF32
		public NtpPacket()
			: this(new byte[48])
		{
			this.Mode = NtpMode.Client;
			this.VersionNumber = 4;
			this.TransmitTimestamp = new DateTime?(DateTime.UtcNow);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000DD5F File Offset: 0x0000BF5F
		internal NtpPacket(byte[] bytes)
		{
			if (bytes.Length < 48)
			{
				throw new ArgumentException("SNTP reply packet must be at least 48 bytes long.", "bytes");
			}
			this.Bytes = bytes;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000DD85 File Offset: 0x0000BF85
		public static NtpPacket FromServerResponse(byte[] bytes, DateTime destinationTimestamp)
		{
			return new NtpPacket(bytes)
			{
				DestinationTimestamp = new DateTime?(destinationTimestamp)
			};
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000DD9C File Offset: 0x0000BF9C
		internal void ValidateRequest()
		{
			if (this.Mode != NtpMode.Client)
			{
				throw new InvalidOperationException("This is not a request SNTP packet.");
			}
			if (this.VersionNumber == 0)
			{
				throw new InvalidOperationException("Protocol version of the request is not specified.");
			}
			if (this.TransmitTimestamp == null)
			{
				throw new InvalidOperationException("TransmitTimestamp must be set in request packet.");
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000DDEC File Offset: 0x0000BFEC
		internal void ValidateReply()
		{
			if (this.Mode != NtpMode.Server)
			{
				throw new InvalidOperationException("This is not a reply SNTP packet.");
			}
			if (this.VersionNumber == 0)
			{
				throw new InvalidOperationException("Protocol version of the reply is not specified.");
			}
			if (this.Stratum == 0)
			{
				throw new InvalidOperationException(string.Format("Received Kiss-o'-Death SNTP packet with code 0x{0:x}.", this.ReferenceId));
			}
			if (this.LeapIndicator == NtpLeapIndicator.AlarmCondition)
			{
				throw new InvalidOperationException("SNTP server has unsynchronized clock.");
			}
			this.CheckTimestamps();
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000DE60 File Offset: 0x0000C060
		private void CheckTimestamps()
		{
			if (this.OriginTimestamp == null)
			{
				throw new InvalidOperationException("Origin timestamp is missing.");
			}
			if (this.ReceiveTimestamp == null)
			{
				throw new InvalidOperationException("Receive timestamp is missing.");
			}
			if (this.TransmitTimestamp == null)
			{
				throw new InvalidOperationException("Transmit timestamp is missing.");
			}
			if (this.DestinationTimestamp == null)
			{
				throw new InvalidOperationException("Destination timestamp is missing.");
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000DEDC File Offset: 0x0000C0DC
		private DateTime? GetDateTime64(int offset)
		{
			ulong uint64BE = this.GetUInt64BE(offset);
			if (uint64BE == 0UL)
			{
				return null;
			}
			return new DateTime?(new DateTime(NtpPacket.Epoch.Ticks + Convert.ToInt64(uint64BE * 0.0023283064365386963)));
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000DF28 File Offset: 0x0000C128
		private void SetDateTime64(int offset, DateTime? value)
		{
			this.SetUInt64BE(offset, (value == null) ? 0UL : Convert.ToUInt64((double)(value.Value.Ticks - NtpPacket.Epoch.Ticks) * 429.4967296));
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000DF76 File Offset: 0x0000C176
		private TimeSpan GetTimeSpan32(int offset)
		{
			return TimeSpan.FromSeconds((double)this.GetInt32BE(offset) / 65536.0);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000DF8F File Offset: 0x0000C18F
		private ulong GetUInt64BE(int offset)
		{
			return NtpPacket.SwapEndianness(BitConverter.ToUInt64(this.Bytes, offset));
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000DFA2 File Offset: 0x0000C1A2
		private void SetUInt64BE(int offset, ulong value)
		{
			FastBitConverter.GetBytes(this.Bytes, offset, NtpPacket.SwapEndianness(value));
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000DFB6 File Offset: 0x0000C1B6
		private int GetInt32BE(int offset)
		{
			return (int)this.GetUInt32BE(offset);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000DFBF File Offset: 0x0000C1BF
		private uint GetUInt32BE(int offset)
		{
			return NtpPacket.SwapEndianness(BitConverter.ToUInt32(this.Bytes, offset));
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000DFD2 File Offset: 0x0000C1D2
		private static uint SwapEndianness(uint x)
		{
			return ((x & 255U) << 24) | ((x & 65280U) << 8) | ((x & 16711680U) >> 8) | ((x & 4278190080U) >> 24);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000DFFD File Offset: 0x0000C1FD
		private static ulong SwapEndianness(ulong x)
		{
			return ((ulong)NtpPacket.SwapEndianness((uint)x) << 32) | (ulong)NtpPacket.SwapEndianness((uint)(x >> 32));
		}

		// Token: 0x04000251 RID: 593
		private static readonly DateTime Epoch = new DateTime(1900, 1, 1);
	}
}
