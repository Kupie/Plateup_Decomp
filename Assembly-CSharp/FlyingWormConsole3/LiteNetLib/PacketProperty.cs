using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200003B RID: 59
	internal enum PacketProperty : byte
	{
		// Token: 0x040001AD RID: 429
		Unreliable,
		// Token: 0x040001AE RID: 430
		Channeled,
		// Token: 0x040001AF RID: 431
		Ack,
		// Token: 0x040001B0 RID: 432
		Ping,
		// Token: 0x040001B1 RID: 433
		Pong,
		// Token: 0x040001B2 RID: 434
		ConnectRequest,
		// Token: 0x040001B3 RID: 435
		ConnectAccept,
		// Token: 0x040001B4 RID: 436
		Disconnect,
		// Token: 0x040001B5 RID: 437
		UnconnectedMessage,
		// Token: 0x040001B6 RID: 438
		MtuCheck,
		// Token: 0x040001B7 RID: 439
		MtuOk,
		// Token: 0x040001B8 RID: 440
		Broadcast,
		// Token: 0x040001B9 RID: 441
		Merged,
		// Token: 0x040001BA RID: 442
		ShutdownOk,
		// Token: 0x040001BB RID: 443
		PeerNotFound,
		// Token: 0x040001BC RID: 444
		InvalidProtocol,
		// Token: 0x040001BD RID: 445
		NatMessage,
		// Token: 0x040001BE RID: 446
		Empty
	}
}
