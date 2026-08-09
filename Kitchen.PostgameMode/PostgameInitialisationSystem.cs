using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000052 RID: 82
	[UpdateAfter(typeof(CreatePostgame))]
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public abstract class PostgameInitialisationSystem : PostgameSystemBase
	{
		// Token: 0x060000CA RID: 202 RVA: 0x000070EB File Offset: 0x000052EB
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SPostgameFirstFrameMarker>();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000070CD File Offset: 0x000052CD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
