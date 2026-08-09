using System;

namespace Kitchen
{
	// Token: 0x020005AF RID: 1455
	public interface ISpecificViewData : IViewData, IViewResponseData
	{
		// Token: 0x06001167 RID: 4455
		IUpdatableObject GetRelevantSubview(IObjectView view);
	}
}
