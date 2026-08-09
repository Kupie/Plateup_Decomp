using System;

namespace Kitchen
{
	// Token: 0x0200056D RID: 1389
	public class HighlightInteraction : ItemInteractionSystem
	{
		// Token: 0x06000FE0 RID: 4064 RVA: 0x00043CBD File Offset: 0x00041EBD
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Has<CEffectWhileBeingUsed>(data.Target);
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x0000224F File Offset: 0x0000044F
		protected override void Perform(ref InteractionData data)
		{
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
