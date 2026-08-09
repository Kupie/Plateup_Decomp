using System;

namespace Kitchen
{
	// Token: 0x0200044D RID: 1101
	public interface IAssignmentSystem
	{
		// Token: 0x06000C29 RID: 3113
		void Accept(CAvailableAssignment assignment, CWaitingGroup group, EntityContext ctx);
	}
}
