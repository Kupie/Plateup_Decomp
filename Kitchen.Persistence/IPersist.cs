using System;

namespace Kitchen
{
	// Token: 0x02000006 RID: 6
	public interface IPersist
	{
		// Token: 0x06000003 RID: 3
		void BeforeLoading(SaveSystemType system_type);

		// Token: 0x06000004 RID: 4
		void AfterLoading(SaveSystemType system_type);

		// Token: 0x06000005 RID: 5
		void BeforeSaving(SaveSystemType system_type);

		// Token: 0x06000006 RID: 6
		void AfterSaving(SaveSystemType system_type);
	}
}
