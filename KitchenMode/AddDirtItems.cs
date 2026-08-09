using System;
using KitchenData;

namespace Kitchen
{
	// Token: 0x0200041B RID: 1051
	public class AddDirtItems : PostResolveSatisfactionSystem
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x00030078 File Offset: 0x0002E278
		protected override void HandleSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref COrderAcceptance details)
		{
			Item item;
			base.Data.TryGet<Item>(details.DeliveredItem, out item, false);
			if (item != null && item.DirtiesTo != null)
			{
				base.GetBuffer<CDirtItem>(details.TableSet).Add(new CDirtItem
				{
					ID = item.DirtiesTo.ID
				});
			}
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x000300E9 File Offset: 0x0002E2E9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
