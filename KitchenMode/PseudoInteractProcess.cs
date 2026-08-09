using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200056E RID: 1390
	[UpdateInGroup(typeof(LowPriorityInteractionGroup))]
	public class PseudoInteractProcess : ItemInteractionSystem
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x00002827 File Offset: 0x00000A27
		protected override bool RequirePress
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x00043CCC File Offset: 0x00041ECC
		protected override bool IsPossible(ref InteractionData data)
		{
			CAutomatedInteractorProcessRestriction cautomatedInteractorProcessRestriction;
			return base.Require<CItemHolder>(data.Target, out this.Holder) && base.Require<CItemUndergoingProcess>(this.Holder, out this.Process) && (!base.Require<CAutomatedInteractorProcessRestriction>(data.Interactor, out cautomatedInteractorProcessRestriction) || cautomatedInteractorProcessRestriction.Process == this.Process.Process) && !this.Process.IsAutomatic;
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x00043D3F File Offset: 0x00041F3F
		protected override void Perform(ref InteractionData data)
		{
			data.Attempt.Process = this.Process.Process;
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000F2E RID: 3886
		private CItemHolder Holder;

		// Token: 0x04000F2F RID: 3887
		private CItemUndergoingProcess Process;
	}
}
