using System;
using Controllers;
using MessagePack;

namespace Kitchen
{
	// Token: 0x0200054B RID: 1355
	[MessagePackObject(false)]
	public struct KickUserData : ICommandData
	{
		// Token: 0x04000D8E RID: 3470
		[Key(0)]
		public KickReason Reason;

		// Token: 0x04000D8F RID: 3471
		[Key(1)]
		public SourceIdentifier Target;
	}
}
