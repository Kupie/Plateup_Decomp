using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000424 RID: 1060
	[UpdateInGroup(typeof(PostResolveSatisfactionsGroup), OrderFirst = true)]
	public class SatisfySimilarOrders : PostResolveSatisfactionSystem
	{
		// Token: 0x06000BA9 RID: 2985 RVA: 0x000307E0 File Offset: 0x0002E9E0
		private void CheckIfItemSatisfiesOrder(DynamicBuffer<CWaitingForItem> orders, CItem satisfied_item, int original_member, int max_sharers, Entity group)
		{
			int num = 0;
			using (EntityContext entityContext = EntityContext.WithTemporaryBuffer(base.EntityManager))
			{
				for (int i = 0; i < orders.Length; i++)
				{
					CWaitingForItem cwaitingForItem = orders[i];
					if (!cwaitingForItem.Satisfied && original_member != cwaitingForItem.MemberIndex && num < max_sharers)
					{
						COriginalOrderBeforePiecemeal coriginalOrderBeforePiecemeal;
						if (base.Require<COriginalOrderBeforePiecemeal>(cwaitingForItem.Item, out coriginalOrderBeforePiecemeal))
						{
							if (!OrderingHelpers.IsEquivalentRequest(base.EntityManager.Context(), new CItem
							{
								ID = coriginalOrderBeforePiecemeal.ItemID,
								Items = coriginalOrderBeforePiecemeal.OriginalItems
							}, satisfied_item))
							{
								goto IL_00D9;
							}
						}
						else if (!OrderingHelpers.IsEquivalentRequest(base.EntityManager.Context(), cwaitingForItem, satisfied_item))
						{
							goto IL_00D9;
						}
						num++;
						cwaitingForItem.SatisfiedBySharer = true;
						cwaitingForItem.Satisfied = true;
						orders[i] = cwaitingForItem;
						base.World.GetExistingSystem<GrantMoneyForSatisfactions>().GrantReward(entityContext, group, cwaitingForItem.ItemID, cwaitingForItem.SourceMenuItem, satisfied_item);
					}
					IL_00D9:;
				}
				for (int j = 0; j < orders.Length; j++)
				{
					CWaitingForItem cwaitingForItem2 = orders[j];
					CItem citem;
					ItemGroup itemGroup;
					if (original_member != cwaitingForItem2.MemberIndex && num < max_sharers && base.Require<CItem>(cwaitingForItem2.Item, out citem) && citem.Items.Count != 1 && citem.Items[0] == satisfied_item.ID && GameData.Main.TryGet<ItemGroup>(cwaitingForItem2.ItemID, out itemGroup, false) && itemGroup.CanBeOrderedPiecemeal)
					{
						if (!base.Has<COriginalOrderBeforePiecemeal>(cwaitingForItem2.Item))
						{
							entityContext.Set<COriginalOrderBeforePiecemeal>(cwaitingForItem2.Item, new COriginalOrderBeforePiecemeal
							{
								ItemID = citem.ID,
								OriginalItems = citem.Items
							});
						}
						citem.Items = citem.Items.Without(satisfied_item.ID, 1);
						base.Set<CItem>(cwaitingForItem2.Item, citem);
						num++;
					}
				}
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00030A0C File Offset: 0x0002EC0C
		protected override void HandleSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref COrderAcceptance details)
		{
			if (details.MaxSharers <= 0)
			{
				return;
			}
			DynamicBuffer<CWaitingForItem> dynamicBuffer;
			if (!base.Require<CWaitingForItem>(details.Group, out dynamicBuffer))
			{
				return;
			}
			if (details.OrderIndex < 0 || details.OrderIndex >= dynamicBuffer.Length)
			{
				return;
			}
			CWaitingForItem cwaitingForItem = dynamicBuffer[details.OrderIndex];
			COriginalOrderBeforePiecemeal coriginalOrderBeforePiecemeal;
			if (base.Require<COriginalOrderBeforePiecemeal>(cwaitingForItem.Item, out coriginalOrderBeforePiecemeal))
			{
				this.CheckIfItemSatisfiesOrder(dynamicBuffer, new CItem
				{
					ID = coriginalOrderBeforePiecemeal.ItemID,
					Items = coriginalOrderBeforePiecemeal.OriginalItems
				}, cwaitingForItem.MemberIndex, details.MaxSharers, details.Group);
				return;
			}
			CItem citem;
			if (!base.Require<CItem>(cwaitingForItem.Item, out citem))
			{
				return;
			}
			this.CheckIfItemSatisfiesOrder(dynamicBuffer, citem, cwaitingForItem.MemberIndex, details.MaxSharers, details.Group);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00030AD4 File Offset: 0x0002ECD4
		protected override void HandlePartialSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref CPartialOrderAcceptance details)
		{
			if (details.MaxSharers <= 0)
			{
				return;
			}
			DynamicBuffer<CWaitingForItem> dynamicBuffer;
			if (!base.Require<CWaitingForItem>(details.Group, out dynamicBuffer))
			{
				return;
			}
			if (details.OrderIndex < 0 || details.OrderIndex >= dynamicBuffer.Length)
			{
				return;
			}
			CWaitingForItem cwaitingForItem = dynamicBuffer[details.OrderIndex];
			this.CheckIfItemSatisfiesOrder(dynamicBuffer, details.ComponentServed, cwaitingForItem.MemberIndex, details.MaxSharers, details.Group);
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x000300E9 File Offset: 0x0002E2E9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
