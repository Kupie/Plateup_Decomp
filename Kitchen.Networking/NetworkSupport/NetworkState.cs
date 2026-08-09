using System;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000013 RID: 19
	public enum NetworkState
	{
		// Token: 0x04000031 RID: 49
		Unknown,
		// Token: 0x04000032 RID: 50
		Disconnected,
		// Token: 0x04000033 RID: 51
		ConnectedButNoInternet,
		// Token: 0x04000034 RID: 52
		ConnectedButNoPlatform,
		// Token: 0x04000035 RID: 53
		ConnectedButNoService,
		// Token: 0x04000036 RID: 54
		Connected
	}
}
