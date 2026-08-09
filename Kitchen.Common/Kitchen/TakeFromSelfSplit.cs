using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200028E RID: 654
	public class TakeFromSelfSplit : TransferInteractionProposalSystem
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Act;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool RequireHold
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00020C34 File Offset: 0x0001EE34
		protected override bool IsPossible(ref InteractionData data)
		{
			TakeFromSelfSplit.CreateProposal(this, this.Context, data.Target, data.Interactor, TransferFlags.Interaction, data.Interactor, null);
			TakeFromSelfSplit.CreateProposal(this, this.Context, data.Interactor, data.Target, TransferFlags.Interaction | TransferFlags.Drop, data.Interactor, null);
			return false;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00020C8C File Offset: 0x0001EE8C
		public static void CreateProposal(SystemReference system, EntityContext ctx, Entity from, Entity to, TransferFlags flags = TransferFlags.Null, Entity interactor = default(Entity), Action<Entity> per_proposal = null)
		{
			CItemHolder citemHolder;
			CItem citem;
			bool flag = ctx.Require<CItemHolder>(from, out citemHolder) && ctx.Require<CItem>(citemHolder, out citem);
			CSplittableItem csplittableItem;
			if (!ctx.Require<CSplittableItem>(citemHolder, out csplittableItem) || !csplittableItem.SplitAsSelf)
			{
				return;
			}
			if (!flag)
			{
				return;
			}
			Entity entity = TransferProposalSystem.CreateProposal(ctx, system, citemHolder, from, to, flags | TransferFlags.Holder | TransferFlags.Split, 0);
			if (interactor != default(Entity))
			{
				ctx.Set<CInteractionTransferProposal>(entity, new CInteractionTransferProposal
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
				per_proposal(entity);
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00020D4C File Offset: 0x0001EF4C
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
			ctx.Remove<CSplittableItem>(citemTransferProposal.Item);
			ctx.Set<CHeldBy>(citemHolder, default(CHeldBy));
			ctx.Set<CItemHolder>(citemTransferProposal.Source, default(CItemHolder));
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00020DB0 File Offset: 0x0001EFB0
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

		// Token: 0x060007E2 RID: 2018 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
