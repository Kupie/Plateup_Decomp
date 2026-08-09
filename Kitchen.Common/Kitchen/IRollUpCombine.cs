using System;

namespace Kitchen
{
	// Token: 0x02000554 RID: 1364
	public interface IRollUpCombine : IRollUp
	{
		// Token: 0x0600102A RID: 4138
		bool CombineWith(IRollUp previous_update);
	}
}
