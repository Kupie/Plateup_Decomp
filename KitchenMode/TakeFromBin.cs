using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001FD RID: 509
	public class TakeFromBin : TransferInteractionProposalSystem
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00003F02 File Offset: 0x00002102
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00002827 File Offset: 0x00000A27
		protected override bool RequireHold
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x00003F02 File Offset: 0x00002102
		protected override bool RequirePress
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00015B94 File Offset: 0x00013D94
		protected override bool IsPossible(ref InteractionData data)
		{
			if (base.Has<CPreventUse>(data.Target))
			{
				return false;
			}
			if (base.Has<CPreventItemTransfer>(data.Target))
			{
				return false;
			}
			CApplianceBin capplianceBin;
			if (!base.Require<CApplianceBin>(data.Target, out capplianceBin) || capplianceBin.CurrentAmount == 0 || capplianceBin.EmptyBinItem == 0)
			{
				return false;
			}
			CInteractionTransferProposal cinteractionTransferProposal = base.InteractionTransferProposal(data.Interactor);
			TransferFlags transferFlags = TransferFlags.Interaction | TransferFlags.NoReturns;
			if (capplianceBin.CurrentAmount >= capplianceBin.Capacity)
			{
				transferFlags |= TransferFlags.AllowAutomatedInteraction;
			}
			this.Context.Set<CInteractionTransferProposal>(TransferProposalSystem.CreateProposal(this.Context, this, this.Context.CreateItem(capplianceBin.EmptyBinItem), data.Attempt.Target, data.Interactor, transferFlags, 0), cinteractionTransferProposal);
			return false;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00015C4C File Offset: 0x00013E4C
		public override void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CApplianceBin capplianceBin;
			if (!base.Require<CApplianceBin>(citemTransferProposal.Source, out capplianceBin))
			{
				return;
			}
			capplianceBin.CurrentAmount = 0;
			ctx.Set<CApplianceBin>(citemTransferProposal.Source, capplianceBin);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0000224F File Offset: 0x0000044F
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00015C8C File Offset: 0x00013E8C
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
			if (proposal.Status != ItemTransferStatus.Resolved)
			{
				ctx.Destroy(proposal.Item);
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00015CAC File Offset: 0x00013EAC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
