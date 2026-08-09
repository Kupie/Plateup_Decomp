using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000289 RID: 649
	public class TakeFromCopySplit : TransferInteractionProposalSystem
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x000200AC File Offset: 0x0001E2AC
		protected override bool IsPossible(ref InteractionData data)
		{
			TakeFromCopySplit.CreateProposal(this, this.Context, data.Target, data.Interactor, TransferFlags.Interaction, data.Interactor, null);
			TakeFromCopySplit.CreateProposal(this, this.Context, data.Interactor, data.Target, TransferFlags.Interaction, data.Interactor, null);
			return false;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00020104 File Offset: 0x0001E304
		public static void CreateProposal(SystemReference system, EntityContext ctx, Entity from, Entity to, TransferFlags flags = TransferFlags.Null, Entity interactor = default(Entity), Action<Entity> per_proposal = null)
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
			CSplittableItem csplittableItem;
			if (!ctx.Require<CSplittableItem>(citemHolder, out csplittableItem))
			{
				return;
			}
			if (csplittableItem.RemainingCount <= 0)
			{
				return;
			}
			if (!csplittableItem.CopySplit)
			{
				return;
			}
			if (csplittableItem.SubItem == 0)
			{
				return;
			}
			if (csplittableItem.PreventExplicitSplit)
			{
				return;
			}
			CItemUndergoingProcess citemUndergoingProcess;
			if (!ctx.Require<CItemUndergoingProcess>(citemHolder, out citemUndergoingProcess))
			{
				return;
			}
			if (!citemUndergoingProcess.IsBeingSplit || (citemUndergoingProcess.Progress < 1f && !ctx.Has<CInstantlyCompleteSplit>(to)))
			{
				return;
			}
			Entity entity = ctx.CreateItemGroup(csplittableItem.SubItem, citem.Items, false, false);
			Entity entity2 = TransferProposalSystem.CreateProposal(ctx, system, entity, from, to, flags | TransferFlags.Holder | TransferFlags.Split, csplittableItem.RefuseSplitWith);
			if (interactor != default(Entity))
			{
				ctx.Set<CInteractionTransferProposal>(entity2, new CInteractionTransferProposal
				{
					RequireHeld = true,
					RequirePress = false,
					Interactor = interactor,
					AllowAct = true,
					AllowGrab = false
				});
			}
			if (per_proposal != null)
			{
				per_proposal(entity2);
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0002022C File Offset: 0x0001E42C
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
			CSplittableItem csplittableItem;
			if (!base.Require<CSplittableItem>(citemHolder, out csplittableItem))
			{
				return;
			}
			csplittableItem.RemainingCount--;
			ctx.Set<CSplittableItem>(citemHolder, csplittableItem);
			ctx.Remove<CItemUndergoingProcess>(citemHolder);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0002028E File Offset: 0x0001E48E
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
			if (proposal.Status != ItemTransferStatus.Resolved && base.Has<CItem>(proposal.Item))
			{
				ctx.Destroy(proposal.Item);
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
