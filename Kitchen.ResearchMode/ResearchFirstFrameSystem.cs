using System;

namespace Kitchen
{
	// Token: 0x02000013 RID: 19
	public abstract class ResearchFirstFrameSystem : ResearchSystem
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002E95 File Offset: 0x00001095
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<CSceneFirstFrame>();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000024E4 File Offset: 0x000006E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
