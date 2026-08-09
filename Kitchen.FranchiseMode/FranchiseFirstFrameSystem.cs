using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000029 RID: 41
	[UpdateAfter(typeof(GrantUpgrades))]
	public abstract class FranchiseFirstFrameSystem : FranchiseSystem
	{
		// Token: 0x0600007F RID: 127 RVA: 0x000044ED File Offset: 0x000026ED
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<CSceneFirstFrame>();
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
