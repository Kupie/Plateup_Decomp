using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000288 RID: 648
	public class TakeFromComponentSplit : TransferInteractionProposalSystem
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0001FC64 File Offset: 0x0001DE64
		protected override bool IsPossible(ref InteractionData data)
		{
			CInteractionTransferProposal cinteractionTransferProposal = default(CInteractionTransferProposal);
			cinteractionTransferProposal.RequireHeld = true;
			cinteractionTransferProposal.RequirePress = false;
			cinteractionTransferProposal.Interactor = data.Interactor;
			cinteractionTransferProposal.AllowAct = true;
			cinteractionTransferProposal.AllowGrab = false;
			TakeFromComponentSplit.CreateProposal(this, this.Context, data.Target, data.Interactor, TransferFlags.Interaction, data.Interactor, null);
			TakeFromComponentSplit.CreateProposal(this, this.Context, data.Interactor, data.Target, TransferFlags.Interaction, data.Interactor, null);
			return false;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0001FCF4 File Offset: 0x0001DEF4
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
			CItem citem;
			if (!ctx.Require<CItem>(citemHolder, out citem))
			{
				return;
			}
			if (csplittableItem.RemainingCount <= 0)
			{
				return;
			}
			if (!csplittableItem.SplitByComponents)
			{
				return;
			}
			ItemList itemList = default(ItemList);
			foreach (int num in citem.Items)
			{
				if (num != csplittableItem.SplitByComponentsHolder)
				{
					itemList.Add(num);
				}
			}
			if (csplittableItem.SplitByComponentsWrapper != 0)
			{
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
				Entity entity = ctx.CreateItemGroup(csplittableItem.SplitByComponentsWrapper, itemList, false, false);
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
					return;
				}
			}
			else if (csplittableItem.AllowMergeSplit)
			{
				Entity entity3 = ctx.CreateItemSet(itemList);
				Entity entity4 = TransferProposalSystem.CreateProposal(ctx, system, entity3, from, to, flags | TransferFlags.Holder | TransferFlags.RequireMerge | TransferFlags.Split, csplittableItem.RefuseSplitWith);
				if (interactor != default(Entity))
				{
					ctx.Set<CInteractionTransferProposal>(entity4, new CInteractionTransferProposal
					{
						RequireHeld = false,
						RequirePress = true,
						Interactor = interactor,
						AllowAct = true,
						AllowGrab = true
					});
				}
				if (per_proposal != null)
				{
					per_proposal(entity4);
					return;
				}
			}
			else
			{
				CItemUndergoingProcess citemUndergoingProcess2;
				if (!ctx.Require<CItemUndergoingProcess>(citemHolder, out citemUndergoingProcess2))
				{
					return;
				}
				if (citemUndergoingProcess2.Process != -1 || citemUndergoingProcess2.Progress < 1f)
				{
					return;
				}
				Entity entity5 = ctx.CreateItemSet(itemList);
				Entity entity6 = TransferProposalSystem.CreateProposal(ctx, system, entity5, from, to, flags | TransferFlags.Holder | TransferFlags.RequireMerge | TransferFlags.Split, csplittableItem.RefuseSplitWith);
				if (interactor != default(Entity))
				{
					ctx.Set<CInteractionTransferProposal>(entity6, new CInteractionTransferProposal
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
					per_proposal(entity6);
				}
			}
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0001FFC8 File Offset: 0x0001E1C8
		public static void SendComponentSplitTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!ctx.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CItemHolder citemHolder;
			if (!ctx.Require<CItemHolder>(citemTransferProposal.Source, out citemHolder))
			{
				return;
			}
			CSplittableItem csplittableItem;
			if (!ctx.Require<CSplittableItem>(citemHolder, out csplittableItem))
			{
				return;
			}
			csplittableItem.RemainingCount--;
			ctx.Set<CSplittableItem>(citemHolder, csplittableItem);
			ctx.Remove<CItemUndergoingProcess>(citemHolder);
			if (csplittableItem.RemainingCount > 0)
			{
				return;
			}
			ctx.Destroy(citemHolder);
			Entity entity = ctx.CreateItem(csplittableItem.SplitByComponentsHolder);
			ctx.Set<CHeldBy>(entity, new CHeldBy
			{
				Holder = citemTransferProposal.Source
			});
			ctx.Set<CItemHolder>(citemTransferProposal.Source, new CItemHolder
			{
				HeldItem = entity
			});
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0002008F File Offset: 0x0001E28F
		public override void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
			TakeFromComponentSplit.SendComponentSplitTransfer(transfer, acceptance, ctx);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0001F874 File Offset: 0x0001DA74
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
			if (proposal.Status != ItemTransferStatus.Resolved)
			{
				ctx.Destroy(proposal.Item);
			}
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
