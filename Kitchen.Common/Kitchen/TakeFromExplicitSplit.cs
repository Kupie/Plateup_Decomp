using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200028A RID: 650
	public class TakeFromExplicitSplit : TransferInteractionProposalSystem
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000202B4 File Offset: 0x0001E4B4
		protected override bool IsPossible(ref InteractionData data)
		{
			TakeFromExplicitSplit.CreateProposal(this, this.Context, data.Target, data.Interactor, TransferFlags.Interaction, data.Interactor, null);
			TakeFromExplicitSplit.CreateProposal(this, this.Context, data.Interactor, data.Target, TransferFlags.Interaction, data.Interactor, null);
			return false;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0002030C File Offset: 0x0001E50C
		public static void CreateProposal(SystemReference system, EntityContext ctx, Entity from, Entity to, TransferFlags flags = TransferFlags.Null, Entity interactor = default(Entity), Action<Entity> per_proposal = null)
		{
			CItemHolder citemHolder;
			if (!ctx.Require<CItemHolder>(from, out citemHolder))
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
			if (csplittableItem.SplitByComponents)
			{
				return;
			}
			if (csplittableItem.CopySplit)
			{
				return;
			}
			if (csplittableItem.SubItem == 0)
			{
				return;
			}
			if (csplittableItem.AllowMergeSplit)
			{
				Entity entity = ctx.CreateItem(csplittableItem.SubItem);
				Entity entity2 = TransferProposalSystem.CreateProposal(ctx, system, entity, from, to, flags | TransferFlags.Holder | TransferFlags.RequireMerge | TransferFlags.Split, csplittableItem.RefuseSplitWith);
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
				entity2 = TransferProposalSystem.CreateProposal(ctx, system, entity, from, to, flags | TransferFlags.Holder | TransferFlags.RequireMerge | TransferFlags.Split, csplittableItem.RefuseSplitWith);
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
					return;
				}
			}
			else
			{
				if (csplittableItem.PreventExplicitSplit)
				{
					return;
				}
				if (interactor != default(Entity))
				{
					CItemUndergoingProcess citemUndergoingProcess;
					if (!ctx.Require<CItemUndergoingProcess>(citemHolder, out citemUndergoingProcess))
					{
						return;
					}
					if (!citemUndergoingProcess.IsBeingSplit || (citemUndergoingProcess.Progress < 1f && !ctx.Has<CInstantlyCompleteSplit>(to)))
					{
						return;
					}
				}
				Entity entity3 = ctx.CreateItem(csplittableItem.SubItem);
				Entity entity4 = TransferProposalSystem.CreateProposal(ctx, system, entity3, from, to, flags | TransferFlags.Holder | TransferFlags.Split, csplittableItem.RefuseSplitWith);
				if (interactor != default(Entity))
				{
					ctx.Set<CInteractionTransferProposal>(entity4, new CInteractionTransferProposal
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
					per_proposal(entity4);
				}
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00020540 File Offset: 0x0001E740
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

		// Token: 0x060007C0 RID: 1984 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0002028E File Offset: 0x0001E48E
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
			if (proposal.Status != ItemTransferStatus.Resolved && base.Has<CItem>(proposal.Item))
			{
				ctx.Destroy(proposal.Item);
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
