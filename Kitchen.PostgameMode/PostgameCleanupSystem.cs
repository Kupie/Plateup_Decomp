using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000053 RID: 83
	[UpdateInGroup(typeof(GameTransitionsCleanupGroup))]
	public abstract class PostgameCleanupSystem : PostgameSystemBase
	{
		// Token: 0x060000CD RID: 205 RVA: 0x000070F9 File Offset: 0x000052F9
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SClearScene>();
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000070CD File Offset: 0x000052CD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
