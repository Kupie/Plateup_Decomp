using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200002A RID: 42
	[UpdateInGroup(typeof(GameTransitionsCleanupGroup))]
	[UpdateBefore(typeof(ClearScene))]
	public abstract class FranchiseCleanupSystem : FranchiseSystem
	{
		// Token: 0x06000082 RID: 130 RVA: 0x000044FB File Offset: 0x000026FB
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SClearScene>();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
