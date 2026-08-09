using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000031 RID: 49
	public static class NetConstants
	{
		// Token: 0x04000154 RID: 340
		public const int DefaultWindowSize = 64;

		// Token: 0x04000155 RID: 341
		public const int SocketBufferSize = 1048576;

		// Token: 0x04000156 RID: 342
		public const int SocketTTL = 255;

		// Token: 0x04000157 RID: 343
		public const int HeaderSize = 1;

		// Token: 0x04000158 RID: 344
		public const int ChanneledHeaderSize = 4;

		// Token: 0x04000159 RID: 345
		public const int FragmentHeaderSize = 6;

		// Token: 0x0400015A RID: 346
		public const int FragmentedHeaderTotalSize = 10;

		// Token: 0x0400015B RID: 347
		public const ushort MaxSequence = 32768;

		// Token: 0x0400015C RID: 348
		public const ushort HalfMaxSequence = 16384;

		// Token: 0x0400015D RID: 349
		internal const int ProtocolId = 11;

		// Token: 0x0400015E RID: 350
		internal const int MaxUdpHeaderSize = 68;

		// Token: 0x0400015F RID: 351
		internal static readonly int[] PossibleMtu = new int[] { 508, 1024, 1164, 1392, 1404, 1424, 1432 };

		// Token: 0x04000160 RID: 352
		internal static readonly int MaxPacketSize = NetConstants.PossibleMtu[NetConstants.PossibleMtu.Length - 1];

		// Token: 0x04000161 RID: 353
		public const byte MaxConnectionNumber = 4;

		// Token: 0x04000162 RID: 354
		public const int PacketPoolSize = 1000;
	}
}
