using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000014 RID: 20
	[UpdateInGroup(typeof(GameTransitionsCleanupGroup))]
	[UpdateBefore(typeof(ClearScene))]
	public abstract class ResearchCleanupSystem : ResearchSystem
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00002EA3 File Offset: 0x000010A3
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SClearScene>();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000024E4 File Offset: 0x000006E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
