using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000400 RID: 1024
	[MessagePackObject(false)]
	[Serializable]
	public struct InfoManagerResponseUpdate
	{
		// Token: 0x04000A85 RID: 2693
		[Key(0)]
		public int PlayerID;

		// Token: 0x04000A86 RID: 2694
		[Key(1)]
		public PlayerProfile Profile;
	}
}
