using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000030 RID: 48
	public enum DeliveryMethod : byte
	{
		// Token: 0x0400014F RID: 335
		Unreliable = 4,
		// Token: 0x04000150 RID: 336
		ReliableUnordered = 0,
		// Token: 0x04000151 RID: 337
		Sequenced,
		// Token: 0x04000152 RID: 338
		ReliableOrdered,
		// Token: 0x04000153 RID: 339
		ReliableSequenced
	}
}
