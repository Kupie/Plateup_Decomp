using System;

namespace Kitchen
{
	// Token: 0x02000011 RID: 17
	public abstract class FranchiseBuilderFirstFrameSystem : FranchiseBuilderSystem
	{
		// Token: 0x0600002E RID: 46 RVA: 0x0000317B File Offset: 0x0000137B
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<CSceneFirstFrame>();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003189 File Offset: 0x00001389
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
