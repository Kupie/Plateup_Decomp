using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200028D RID: 653
	public class TakeFromProvider : TransferInteractionProposalSystem
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool RequireHold
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool RequirePress
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000209B0 File Offset: 0x0001EBB0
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
			CItemProvider citemProvider;
			if (!base.Require<CItemProvider>(data.Target, out citemProvider))
			{
				return false;
			}
			TransferFlags transferFlags = TransferFlags.Interaction | TransferFlags.NoReturns | TransferFlags.Provider;
			if (citemProvider.Maximum == 0)
			{
				transferFlags |= TransferFlags.AllowSourceDuplication;
			}
			if (citemProvider.ProvidedItem == 0)
			{
				return false;
			}
			if (citemProvider.Maximum != 0 && citemProvider.Available == 0)
			{
				return false;
			}
			CInteractionTransferProposal cinteractionTransferProposal = base.InteractionTransferProposal(data.Interactor);
			if (citemProvider.DirectInsertionOnly)
			{
				cinteractionTransferProposal.AllowAct = true;
				cinteractionTransferProposal.AllowGrab = true;
				transferFlags |= TransferFlags.RequireMerge;
			}
			else
			{
				cinteractionTransferProposal.AllowAct = false;
				cinteractionTransferProposal.AllowGrab = true;
			}
			this.Context.Set<CInteractionTransferProposal>(TransferProposalSystem.CreateProposal(this.Context, this, this.Context.CreateItemGroup(citemProvider.ProvidedItem, citemProvider.ProvidedComponents, false, false), data.Attempt.Target, data.Interactor, transferFlags, 0), cinteractionTransferProposal);
			return false;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00020AA4 File Offset: 0x0001ECA4
		public static void CreateProposal(SystemReference system, EntityContext ctx, Entity from, Entity to, TransferFlags flags = TransferFlags.Null, Entity interactor = default(Entity), Action<Entity> per_proposal = null)
		{
			if (ctx.Has<CPreventUse>(from))
			{
				return;
			}
			if (ctx.Has<CPreventItemTransfer>(from))
			{
				return;
			}
			CItemProvider citemProvider;
			if (!ctx.Require<CItemProvider>(from, out citemProvider))
			{
				return;
			}
			flags |= TransferFlags.Interaction | TransferFlags.Holder | TransferFlags.NoReturns | TransferFlags.Provider;
			if (citemProvider.Maximum == 0)
			{
				flags |= TransferFlags.AllowSourceDuplication;
			}
			if (citemProvider.ProvidedItem == 0)
			{
				return;
			}
			if (citemProvider.Maximum != 0 && citemProvider.Available == 0)
			{
				return;
			}
			Entity entity = TransferProposalSystem.CreateProposal(ctx, system, ctx.CreateItemGroup(citemProvider.ProvidedItem, citemProvider.ProvidedComponents, false, false), from, to, flags, 0);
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

		// Token: 0x060007D7 RID: 2007 RVA: 0x00020B80 File Offset: 0x0001ED80
		public override void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CItemProvider citemProvider;
			if (!base.Require<CItemProvider>(citemTransferProposal.Source, out citemProvider))
			{
				return;
			}
			if (citemProvider.Maximum > 0)
			{
				citemProvider.Available--;
				base.SetComponent<CItemProvider>(citemTransferProposal.Source, citemProvider);
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00020BCC File Offset: 0x0001EDCC
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CItemProvider citemProvider;
			if (!base.Require<CItemProvider>(citemTransferProposal.Source, out citemProvider))
			{
				return;
			}
			CItem citem;
			if (!base.Require<CItem>(result, out citem))
			{
				return;
			}
			if (citem.ID != citemProvider.ProvidedItem)
			{
				return;
			}
			if (citemProvider.Maximum > 0)
			{
				citemProvider.Available++;
				base.SetComponent<CItemProvider>(citemTransferProposal.Source, citemProvider);
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0001F874 File Offset: 0x0001DA74
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
			if (proposal.Status != ItemTransferStatus.Resolved)
			{
				ctx.Destroy(proposal.Item);
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
