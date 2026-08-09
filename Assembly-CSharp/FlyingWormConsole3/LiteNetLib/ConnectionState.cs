using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000040 RID: 64
	[Flags]
	public enum ConnectionState : byte
	{
		// Token: 0x040001D2 RID: 466
		Outgoing = 2,
		// Token: 0x040001D3 RID: 467
		Connected = 4,
		// Token: 0x040001D4 RID: 468
		ShutdownRequested = 8,
		// Token: 0x040001D5 RID: 469
		Disconnected = 16,
		// Token: 0x040001D6 RID: 470
		Any = 14
	}
}
