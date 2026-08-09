using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x020005AB RID: 1451
	[AutoUnion]
	public interface IViewData : IViewResponseData
	{
		// Token: 0x020005AC RID: 1452
		public interface ICheckForChanges<T>
		{
			// Token: 0x06001163 RID: 4451
			bool IsChangedFrom(T check);
		}
	}
}
