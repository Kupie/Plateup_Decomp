using System;

namespace Kitchen
{
	// Token: 0x020005B2 RID: 1458
	public interface IResponsiveObject
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600116A RID: 4458
		Type ResponseType { get; }

		// Token: 0x0600116B RID: 4459
		bool HasStateUpdate(out IResponseData state);
	}
}
