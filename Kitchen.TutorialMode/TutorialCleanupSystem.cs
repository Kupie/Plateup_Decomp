using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000038 RID: 56
	[UpdateBefore(typeof(ClearScene))]
	[UpdateInGroup(typeof(GameTransitionsCleanupGroup))]
	public abstract class TutorialCleanupSystem : TutorialSystem
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00005BA7 File Offset: 0x00003DA7
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SClearScene>();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000028EC File Offset: 0x00000AEC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
