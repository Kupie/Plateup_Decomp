using System;

namespace Kitchen
{
	// Token: 0x02000545 RID: 1349
	public enum CommandType
	{
		// Token: 0x04000D7F RID: 3455
		Null,
		// Token: 0x04000D80 RID: 3456
		RequestFullRefresh,
		// Token: 0x04000D81 RID: 3457
		RequestPause,
		// Token: 0x04000D82 RID: 3458
		RequestUnpause,
		// Token: 0x04000D83 RID: 3459
		Disconnecting,
		// Token: 0x04000D84 RID: 3460
		NewConnection,
		// Token: 0x04000D85 RID: 3461
		Kick,
		// Token: 0x04000D86 RID: 3462
		KeepAlive
	}
}
