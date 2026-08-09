using System;

namespace Kitchen
{
	// Token: 0x020005BE RID: 1470
	public interface IHandleStateUpdates
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600119D RID: 4509
		Type HandleType { get; }

		// Token: 0x0600119E RID: 4510
		void HandleStateUpdate(ViewIdentifier view_source, IResponseData status);
	}
}
