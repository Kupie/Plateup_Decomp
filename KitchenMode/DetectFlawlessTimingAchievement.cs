using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000420 RID: 1056
	[UpdateInGroup(typeof(PostResolveSatisfactionsGroup), OrderFirst = true)]
	public class DetectFlawlessTimingAchievement : PostResolveSatisfactionSystem
	{
		// Token: 0x06000B9A RID: 2970 RVA: 0x000303C3 File Offset: 0x0002E5C3
		protected override void OnUpdate()
		{
			this.HasPerformedFlawlessTimingAchievement = false;
			base.OnUpdate();
			if (this.HasPerformedFlawlessTimingAchievement)
			{
				base.GetOrCreate<CFlawlessTimingEvent>();
			}
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x000303E4 File Offset: 0x0002E5E4
		private void Check(Entity group)
		{
			CPatience cpatience;
			base.Require<CPatience>(group, out cpatience);
			CCustomerSettings ccustomerSettings;
			base.Require<CCustomerSettings>(group, out ccustomerSettings);
			if (ccustomerSettings.RemainingSeconds(cpatience) < 1f)
			{
				this.HasPerformedFlawlessTimingAchievement = true;
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0003041B File Offset: 0x0002E61B
		protected override void HandleSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref COrderAcceptance details)
		{
			this.Check(details.Group);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00030429 File Offset: 0x0002E629
		protected override void HandlePartialSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref CPartialOrderAcceptance details)
		{
			this.Check(details.Group);
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x000300E9 File Offset: 0x0002E2E9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B15 RID: 2837
		private bool HasPerformedFlawlessTimingAchievement;
	}
}
