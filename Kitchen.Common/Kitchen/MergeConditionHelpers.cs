using System;

namespace Kitchen
{
	// Token: 0x02000231 RID: 561
	public static class MergeConditionHelpers
	{
		// Token: 0x060006B5 RID: 1717 RVA: 0x0001BBF6 File Offset: 0x00019DF6
		public static bool CanComp(this MergeCondition condition)
		{
			return condition == MergeCondition.All || condition == MergeCondition.OnlyAsComponents || condition == MergeCondition.MaintainWrapper || condition == MergeCondition.OnlyWithPlate || condition == MergeCondition.OnlyAsFirstSplitElement;
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0001BC0D File Offset: 0x00019E0D
		public static bool CanWrap(this MergeCondition condition)
		{
			return condition == MergeCondition.All || condition == MergeCondition.OnlyAsWrapped || condition == MergeCondition.OnlyWithPlate || condition == MergeCondition.OnlyAsFirstSplitElement;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0001BC20 File Offset: 0x00019E20
		public static bool CanSide(this MergeCondition condition)
		{
			return condition == MergeCondition.AsSide;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001BC26 File Offset: 0x00019E26
		public static bool CanChangeWrapper(this MergeCondition condition)
		{
			return condition != MergeCondition.MaintainWrapper;
		}
	}
}
