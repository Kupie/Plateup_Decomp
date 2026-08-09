using System;

namespace Kitchen
{
	// Token: 0x0200044C RID: 1100
	public interface IWaitingGroupSystem
	{
		// Token: 0x06000C28 RID: 3112
		void Accept(CAvailableAssignment assignment, CWaitingGroup group, EntityContext ctx);
	}
}
