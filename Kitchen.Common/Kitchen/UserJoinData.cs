using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x0200054A RID: 1354
	[MessagePackObject(false)]
	[Serializable]
	public struct UserJoinData : ICommandData
	{
		// Token: 0x04000D8D RID: 3469
		[Key(0)]
		public string Version;
	}
}
