using System;

namespace Kitchen
{
	// Token: 0x020005B0 RID: 1456
	public interface ISpecificViewResponse
	{
		// Token: 0x06001168 RID: 4456
		void SetCallback(Action<IResponseData, Type> callback);
	}
}
