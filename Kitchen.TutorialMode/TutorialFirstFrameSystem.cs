using System;

namespace Kitchen
{
	// Token: 0x02000037 RID: 55
	public abstract class TutorialFirstFrameSystem : TutorialSystem
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00005B99 File Offset: 0x00003D99
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<CSceneFirstFrame>();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000028EC File Offset: 0x00000AEC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
