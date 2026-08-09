using System;

namespace Kitchen
{
	// Token: 0x02000025 RID: 37
	public static class Is
	{
		// Token: 0x0600007F RID: 127 RVA: 0x0000564C File Offset: 0x0000384C
		public static TutorialCondition HasAny(int item)
		{
			return new HasAnyCondition(item);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005654 File Offset: 0x00003854
		public static TutorialCondition Process(int item)
		{
			return new IsUndergoingProcess(item);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000565C File Offset: 0x0000385C
		public static TutorialCondition Always
		{
			get
			{
				return new Always();
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00005663 File Offset: 0x00003863
		public static TutorialCondition InStage<T>()
		{
			return new GroupStage(typeof(T));
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00005674 File Offset: 0x00003874
		public static TutorialCondition InState<T>()
		{
			return new TableState(typeof(T));
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00005685 File Offset: 0x00003885
		public static TutorialCondition Mess
		{
			get
			{
				return new HasMess();
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000085 RID: 133 RVA: 0x0000568C File Offset: 0x0000388C
		public static TutorialCondition PressButton
		{
			get
			{
				return new PressButton();
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00005693 File Offset: 0x00003893
		public static TutorialCondition OnFire
		{
			get
			{
				return new HasFire();
			}
		}
	}
}
