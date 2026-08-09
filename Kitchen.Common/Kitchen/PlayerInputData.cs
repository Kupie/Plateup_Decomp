using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x020005BF RID: 1471
	[MessagePackObject(false)]
	[Serializable]
	public struct PlayerInputData
	{
		// Token: 0x04000EE2 RID: 3810
		[Key(0)]
		public int PlayerID;

		// Token: 0x04000EE3 RID: 3811
		[Key(1)]
		public CInputData Input;
	}
}
