using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000012 RID: 18
	[UpdateBefore(typeof(ClearScene))]
	[UpdateInGroup(typeof(GameTransitionsCleanupGroup))]
	public abstract class FranchiseBuilderCleanupSystem : FranchiseBuilderSystem
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00003191 File Offset: 0x00001391
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SClearScene>();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003189 File Offset: 0x00001389
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
