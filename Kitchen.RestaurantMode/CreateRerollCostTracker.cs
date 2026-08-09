using System;

namespace Kitchen
{
	// Token: 0x020001FA RID: 506
	public class CreateRerollCostTracker : GameSystemBase
	{
		// Token: 0x0600060C RID: 1548 RVA: 0x0001DD8C File Offset: 0x0001BF8C
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SRerollCost>())
			{
				return;
			}
			base.Set<SRerollCost>(new SRerollCost
			{
				Cost = 10
			});
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00006578 File Offset: 0x00004778
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
