using System;

namespace Kitchen
{
	// Token: 0x02000010 RID: 16
	public abstract class FranchiseBuilderSystem : GameSystemBase
	{
		// Token: 0x0600002B RID: 43 RVA: 0x0000315D File Offset: 0x0000135D
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SFranchiseBuilderMarker>();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003173 File Offset: 0x00001373
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400002E RID: 46
		public const int CardsForFranchise = 3;
	}
}
