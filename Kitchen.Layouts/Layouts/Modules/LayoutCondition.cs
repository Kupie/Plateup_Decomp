using System;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000011 RID: 17
	public abstract class LayoutCondition : LayoutModule
	{
		// Token: 0x0600005E RID: 94
		protected abstract bool Test(LayoutBlueprint blueprint);

		// Token: 0x0600005F RID: 95 RVA: 0x000035D6 File Offset: 0x000017D6
		public override void ActOn(LayoutBlueprint blueprint)
		{
			this.ResultStatus = false;
			if (!this.Test(blueprint))
			{
				throw new LayoutFailureException("Condition failed");
			}
			this.ResultStatus = true;
		}

		// Token: 0x04000036 RID: 54
		public bool ResultStatus;
	}
}
