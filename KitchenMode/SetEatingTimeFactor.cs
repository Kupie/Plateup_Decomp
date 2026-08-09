using System;
using KitchenData;

namespace Kitchen
{
	// Token: 0x02000426 RID: 1062
	public class SetEatingTimeFactor : PostResolveSatisfactionSystem
	{
		// Token: 0x06000BAE RID: 2990 RVA: 0x00030B48 File Offset: 0x0002ED48
		protected override void HandleSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref COrderAcceptance details)
		{
			CEatingTimeFactor ceatingTimeFactor;
			bool flag = base.Require<CEatingTimeFactor>(details.Group, out ceatingTimeFactor);
			Item item;
			if (base.Data.TryGet<Item>(details.DeliveredItem, out item, false) && (!flag || item.EatingTime.Value > ceatingTimeFactor.Factor))
			{
				ceatingTimeFactor.Factor = item.EatingTime;
				base.Set<CEatingTimeFactor>(details.Group, ceatingTimeFactor);
			}
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x000300E9 File Offset: 0x0002E2E9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
