using System;

namespace Kitchen
{
	// Token: 0x020001DE RID: 478
	public abstract class GameEffectSystemBase : GameSystemBase
	{
		// Token: 0x060004BF RID: 1215 RVA: 0x00014904 File Offset: 0x00012B04
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SRequireEffectUpdate>();
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
