using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200028B RID: 651
	public class TakeFromHolder : TransferInteractionProposalSystem
	{
		// Token: 0x060007C4 RID: 1988 RVA: 0x000205A4 File Offset: 0x0001E7A4
		protected override bool IsPossible(ref InteractionData data)
		{
			TakeFromHolder.CreateProposal(this, this.Context, data.Target, data.Interactor, TransferFlags.Interaction, data.Interactor, null);
			TakeFromHolder.CreateProposal(this, this.Context, data.Interactor, data.Target, TransferFlags.Interaction | TransferFlags.Drop, data.Interactor, null);
			return false;
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x000205FC File Offset: 0x0001E7FC
		public static void CreateProposal(SystemReference system, EntityContext ctx, Entity from, Entity to, TransferFlags flags = TransferFlags.Null, Entity interactor = default(Entity), Action<Entity> per_proposal = null)
		{
			CItemHolder citemHolder;
			CItem citem;
			bool flag = ctx.Require<CItemHolder>(from, out citemHolder) && ctx.Require<CItem>(citemHolder, out citem);
			CItemHolderPreventTransfer citemHolderPreventTransfer;
			if (ctx.Require<CItemHolderPreventTransfer>(from, out citemHolderPreventTransfer) && citemHolderPreventTransfer.PreventTakingFrom)
			{
				return;
			}
			if (!flag)
			{
				return;
			}
			Entity entity = TransferProposalSystem.CreateProposal(ctx, system, citemHolder, from, to, flags | TransferFlags.Holder, 0);
			if (interactor != default(Entity))
			{
				ctx.Set<CInteractionTransferProposal>(entity, new CInteractionTransferProposal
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
				per_proposal(entity);
			}
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x000206B0 File Offset: 0x0001E8B0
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
			ctx.Set<CHeldBy>(citemHolder, default(CHeldBy));
			ctx.Set<CItemHolder>(citemTransferProposal.Source, default(CItemHolder));
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00020708 File Offset: 0x0001E908
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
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
			ctx.Set<CHeldBy>(result, new CHeldBy
			{
				Holder = citemTransferProposal.Source
			});
			ctx.Set<CItemHolder>(citemTransferProposal.Source, new CItemHolder
			{
				HeldItem = result
			});
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
