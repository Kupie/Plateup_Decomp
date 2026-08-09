using System;

namespace Photon.Chat
{
	// Token: 0x0200000D RID: 13
	public enum ChatDisconnectCause
	{
		// Token: 0x04000045 RID: 69
		None,
		// Token: 0x04000046 RID: 70
		ExceptionOnConnect,
		// Token: 0x04000047 RID: 71
		DisconnectByServerLogic,
		// Token: 0x04000048 RID: 72
		DisconnectByServerReasonUnknown,
		// Token: 0x04000049 RID: 73
		ServerTimeout,
		// Token: 0x0400004A RID: 74
		ClientTimeout,
		// Token: 0x0400004B RID: 75
		Exception,
		// Token: 0x0400004C RID: 76
		InvalidAuthentication,
		// Token: 0x0400004D RID: 77
		MaxCcuReached,
		// Token: 0x0400004E RID: 78
		InvalidRegion,
		// Token: 0x0400004F RID: 79
		OperationNotAllowedInCurrentState,
		// Token: 0x04000050 RID: 80
		CustomAuthenticationFailed,
		// Token: 0x04000051 RID: 81
		AuthenticationTicketExpired,
		// Token: 0x04000052 RID: 82
		DisconnectByClientLogic
	}
}
