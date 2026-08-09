using System;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000011 RID: 17
	public enum PlatformStateFailedReason
	{
		// Token: 0x0400001A RID: 26
		None,
		// Token: 0x0400001B RID: 27
		NoAuth,
		// Token: 0x0400001C RID: 28
		NoConnection,
		// Token: 0x0400001D RID: 29
		NoSubscription,
		// Token: 0x0400001E RID: 30
		NoNetService,
		// Token: 0x0400001F RID: 31
		NoMiddlewareService,
		// Token: 0x04000020 RID: 32
		Banned,
		// Token: 0x04000021 RID: 33
		Kicked,
		// Token: 0x04000022 RID: 34
		IHVNetworkServiceSignOut,
		// Token: 0x04000023 RID: 35
		MiddlewareError,
		// Token: 0x04000024 RID: 36
		InsufficientPrivileges,
		// Token: 0x04000025 RID: 37
		Timeout,
		// Token: 0x04000026 RID: 38
		HostDisconnected,
		// Token: 0x04000027 RID: 39
		RoomFull,
		// Token: 0x04000028 RID: 40
		InvalidJoinCode,
		// Token: 0x04000029 RID: 41
		Unknown
	}
}
