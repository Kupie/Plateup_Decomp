using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x02000031 RID: 49
	public class TutorialStageData
	{
		// Token: 0x06000093 RID: 147 RVA: 0x0000572C File Offset: 0x0000392C
		public TutorialStageData When(TutorialStage stage, TutorialCondition condition, bool invert = false)
		{
			condition.LeadsTo = stage;
			condition.Invert = invert;
			this.Transitions.Add(condition);
			return this;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00005749 File Offset: 0x00003949
		public TutorialStageData Not(TutorialStage stage, TutorialCondition condition)
		{
			return this.When(stage, condition, true);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00005754 File Offset: 0x00003954
		public TutorialStageData Add(TutorialHint hint)
		{
			this.Hints.Add(hint);
			return this;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00005763 File Offset: 0x00003963
		public TutorialStageData Add(TutorialAction action)
		{
			this.Actions.Add(action);
			return this;
		}

		// Token: 0x04000055 RID: 85
		public List<TutorialHint> Hints = new List<TutorialHint>();

		// Token: 0x04000056 RID: 86
		public List<TutorialCondition> Transitions = new List<TutorialCondition>();

		// Token: 0x04000057 RID: 87
		public List<TutorialAction> Actions = new List<TutorialAction>();
	}
}
