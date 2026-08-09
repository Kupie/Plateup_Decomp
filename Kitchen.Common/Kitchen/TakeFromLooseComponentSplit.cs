using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200028C RID: 652
	public class TakeFromLooseComponentSplit : TransferInteractionProposalSystem
	{
		// Token: 0x060007CB RID: 1995 RVA: 0x00020770 File Offset: 0x0001E970
		protected override bool IsPossible(ref InteractionData data)
		{
			TakeFromLooseComponentSplit.CreateProposal(this, this.Context, data.Target, data.Interactor, TransferFlags.Interaction, data.Interactor, null);
			TakeFromLooseComponentSplit.CreateProposal(this, this.Context, data.Interactor, data.Target, TransferFlags.Interaction | TransferFlags.Drop, data.Interactor, null);
			return false;
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x000207C8 File Offset: 0x0001E9C8
		public static void CreateProposal(SystemReference system, EntityContext ctx, Entity from, Entity to, TransferFlags flags, Entity interactor = default(Entity), Action<Entity> per_proposal = null)
		{
			CItemHolder citemHolder;
			if (!ctx.Require<CItemHolder>(from, out citemHolder))
			{
				return;
			}
			CItem citem;
			if (!ctx.Require<CItem>(citemHolder, out citem))
			{
				return;
			}
			if (citem.Items.Count <= 1)
			{
				return;
			}
			ItemGroup itemGroup;
			if (!GameData.Main.TryGet<ItemGroup>(citem, out itemGroup, false))
			{
				return;
			}
			if (!itemGroup.AllowLooseComponentSplitting)
			{
				return;
			}
			foreach (int num in citem.Items)
			{
				Entity entity = ctx.CreateItem(num);
				Entity entity2 = TransferProposalSystem.CreateProposal(ctx, system, entity, from, to, flags | TransferFlags.Holder | TransferFlags.LooseSplit, 0);
				if (interactor != default(Entity))
				{
					ctx.Set<CInteractionTransferProposal>(entity2, new CInteractionTransferProposal
					{
						RequireHeld = false,
						RequirePress = true,
						Interactor = interactor,
						AllowAct = false,
						AllowGrab = true
					});
				}
				if (per_proposal != null)
				{
					per_proposal(entity2);
				}
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000208E8 File Offset: 0x0001EAE8
		public override void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CItemHolder citemHolder;
			if (!base.Require<CItemHolder>(citemTransferProposal.Source, out citemHolder))
			{
				return;
			}
			CItem citem;
			if (!base.Require<CItem>(citemHolder, out citem))
			{
				return;
			}
			ItemList itemList = citem.Items.Without(citemTransferProposal.ItemType, 1);
			if (itemList.Count == 1)
			{
				citem = new CItem
				{
					ID = itemList[0],
					IsPartial = false,
					IsTransient = false,
					IsGroup = false,
					Items = itemList,
					Category = citem.Category
				};
			}
			else
			{
				citem.Items = itemList;
			}
			ctx.Set<CItem>(citemHolder, citem);
			ctx.Remove<CItemUndergoingProcess>(citemHolder);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0002028E File Offset: 0x0001E48E
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
			if (proposal.Status != ItemTransferStatus.Resolved && base.Has<CItem>(proposal.Item))
			{
				ctx.Destroy(proposal.Item);
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
