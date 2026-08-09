using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000556 RID: 1366
	[AutoUnion]
	public interface INetworkData
	{
		// Token: 0x06001032 RID: 4146
		bool GetRollUp(out MessageIdentifier identifier, out IRollUp roll_up);

		// Token: 0x06001033 RID: 4147
		void SetRollUp(IRollUp roll_up);
	}
}
