using System;

namespace Kitchen.NetworkSupport
{
	// Token: 0x0200001B RID: 27
	public enum TransportSendStatus
	{
		// Token: 0x0400004B RID: 75
		Null,
		// Token: 0x0400004C RID: 76
		Ready,
		// Token: 0x0400004D RID: 77
		NoSendNoClients,
		// Token: 0x0400004E RID: 78
		NoSendError,
		// Token: 0x0400004F RID: 79
		NoSendNotConnected,
		// Token: 0x04000050 RID: 80
		NoSendMissingArgument
	}
}
