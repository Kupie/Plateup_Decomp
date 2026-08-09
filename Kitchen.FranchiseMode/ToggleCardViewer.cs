using System;

namespace Kitchen
{
	// Token: 0x02000026 RID: 38
	public class ToggleCardViewer : ItemInteractionSystem
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003FE3 File Offset: 0x000021E3
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003FE8 File Offset: 0x000021E8
		protected override bool IsPossible(ref InteractionData data)
		{
			if (!base.Require<CFranchiseCardViewer>(data.Target, out this.CardViewer))
			{
				return false;
			}
			if (!base.HasSingleton<SFranchiseSelector>())
			{
				return false;
			}
			SFranchiseSelector orCreate = base.GetOrCreate<SFranchiseSelector>();
			return base.Has<CFranchiseItem>(orCreate.SelectedFranchise);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004030 File Offset: 0x00002230
		protected override void Perform(ref InteractionData data)
		{
			if (!base.HasSingleton<SFranchiseSelector>())
			{
				return;
			}
			SFranchiseSelector orCreate = base.GetOrCreate<SFranchiseSelector>();
			CFranchiseItem cfranchiseItem;
			if (base.Require<CFranchiseItem>(orCreate.SelectedFranchise, out cfranchiseItem))
			{
				int num = ((data.Attempt.Type == InteractionType.Grab) ? 1 : (-1));
				this.CardViewer.Index = (this.CardViewer.Index + num + cfranchiseItem.Cards.Count) % cfranchiseItem.Cards.Count;
				base.SetComponent<CFranchiseCardViewer>(data.Target, this.CardViewer);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000040BC File Offset: 0x000022BC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000060 RID: 96
		private CFranchiseCardViewer CardViewer;
	}
}
