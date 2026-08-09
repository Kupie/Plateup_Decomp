using System;

namespace Kitchen
{
	// Token: 0x020005B4 RID: 1460
	public abstract class ResponsiveObjectView<TViewData, TResp> : UpdatableObjectView<TViewData>, IResponsiveObject where TViewData : IViewData
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x00048583 File Offset: 0x00046783
		public virtual Type ResponseType
		{
			get
			{
				return typeof(TResp);
			}
		}

		// Token: 0x06001170 RID: 4464
		public abstract bool HasStateUpdate(out IResponseData state);
	}
}
