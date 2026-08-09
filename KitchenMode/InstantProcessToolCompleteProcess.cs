using System;

namespace Kitchen
{
	// Token: 0x0200064E RID: 1614
	public class InstantProcessToolCompleteProcess : InteractionSystem
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x00002827 File Offset: 0x00000A27
		protected override bool RequirePress
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x0004FFE8 File Offset: 0x0004E1E8
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CToolUser>(data.Interactor, out this.Tool) && base.Has<CInstantProcessTool>(this.Tool.CurrentTool) && !base.Has<CInstantProcessToolOnCooldown>(this.Tool.CurrentTool) && (!base.Has<CRequiresActivation>(data.Target) || !base.Has<CIsInactive>(data.Target)) && base.Require<CItemHolder>(data.Target, out this.Holder) && base.Require<CItemUndergoingProcess>(this.Holder, out this.Process);
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00050088 File Offset: 0x0004E288
		protected override void Perform(ref InteractionData data)
		{
			this.Process.IsSpecialFinish = true;
			this.Process.Progress = 1f;
			base.Set<CItemUndergoingProcess>(this.Holder, this.Process);
			base.Set<CInstantProcessToolOnCooldown>(this.Tool.CurrentTool);
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00008438 File Offset: 0x00006638
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400123D RID: 4669
		private CItemUndergoingProcess Process;

		// Token: 0x0400123E RID: 4670
		private CItemHolder Holder;

		// Token: 0x0400123F RID: 4671
		private CToolUser Tool;
	}
}
