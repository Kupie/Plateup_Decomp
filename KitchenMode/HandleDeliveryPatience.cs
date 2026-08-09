using System;
using KitchenData;

namespace Kitchen
{
	// Token: 0x02000423 RID: 1059
	public class HandleDeliveryPatience : PostResolveSatisfactionSystem
	{
		// Token: 0x06000BA5 RID: 2981 RVA: 0x00030700 File Offset: 0x0002E900
		protected override void HandleSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref COrderAcceptance details)
		{
			CPatience cpatience;
			base.Require<CPatience>(details.Group, out cpatience);
			CCustomerSettings ccustomerSettings;
			base.Require<CCustomerSettings>(details.Group, out ccustomerSettings);
			if (!details.IsSide && cpatience.Reason != PatienceReason.GetFoodDelivered && !ccustomerSettings.Patience.SkipWaitPhase)
			{
				cpatience = ccustomerSettings.NewPhase(PatienceReason.GetFoodDelivered);
			}
			else
			{
				ccustomerSettings.AddPatience(ref cpatience, ccustomerSettings.Patience.FoodDeliverBonus, false);
			}
			base.Set<CPatience>(details.Group, cpatience);
			CSoundEvent.Create(base.EntityManager, SoundEvent.ItemDelivered);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00030784 File Offset: 0x0002E984
		protected override void HandlePartialSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref CPartialOrderAcceptance details)
		{
			CPatience cpatience;
			base.Require<CPatience>(details.Group, out cpatience);
			CCustomerSettings ccustomerSettings;
			base.Require<CCustomerSettings>(details.Group, out ccustomerSettings);
			ccustomerSettings.AddPatience(ref cpatience, ccustomerSettings.Patience.FoodDeliverBonus, false);
			base.Set<CPatience>(details.Group, cpatience);
			CSoundEvent.Create(base.EntityManager, SoundEvent.ItemDelivered);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000300E9 File Offset: 0x0002E2E9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
