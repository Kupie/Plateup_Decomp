using System;

namespace Kitchen
{
	// Token: 0x020004AF RID: 1199
	public abstract class TableUpdateSystem : GameSystemBase
	{
		// Token: 0x06000D72 RID: 3442 RVA: 0x0003A2B1 File Offset: 0x000384B1
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SPerformTableUpdate>();
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
