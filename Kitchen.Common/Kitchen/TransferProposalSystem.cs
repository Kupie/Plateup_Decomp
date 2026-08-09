using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000293 RID: 659
	[UpdateInGroup(typeof(ItemTransferPropose))]
	public abstract class TransferProposalSystem : GenericSystemBase, ISendTransfers
	{
		// Token: 0x060007FF RID: 2047 RVA: 0x00021340 File Offset: 0x0001F540
		public static Entity CreateProposal(EntityContext ctx, GenericSystemBase system, Entity item, CItem item_component, MergeCondition item_merge_condition, Entity source, Entity destination, TransferFlags flags = TransferFlags.Null, int refuse_merge_with = 0)
		{
			Entity entity = ctx.CreateEntity();
			ctx.Set<CItemTransferProposal>(entity, new CItemTransferProposal
			{
				ResolutionSystem = system,
				Flags = flags,
				Item = item,
				Status = ItemTransferStatus.Proposed,
				Source = source,
				Destination = destination,
				ItemData = item_component,
				ItemType = item_component.ID,
				ItemComponents = item_component.Items,
				MergeCondition = item_merge_condition,
				RefuseMergeWith = refuse_merge_with
			});
			return entity;
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x000213D4 File Offset: 0x0001F5D4
		public static Entity CreateProposal(EntityContext ctx, SystemReference system, Entity item, Entity source, Entity destination, TransferFlags flags = TransferFlags.Null, int refuse_merge_with = 0)
		{
			CItem citem;
			if (!ctx.Require<CItem>(item, out citem))
			{
				return default(Entity);
			}
			MergeCondition mergeCondition = MergeCondition.All;
			CPreventItemMerge cpreventItemMerge;
			if (ctx.Require<CPreventItemMerge>(item, out cpreventItemMerge))
			{
				mergeCondition = cpreventItemMerge.Condition;
			}
			Entity entity = ctx.CreateEntity();
			ctx.Set<CItemTransferProposal>(entity, new CItemTransferProposal
			{
				ResolutionSystem = system,
				Flags = flags,
				Item = item,
				Status = ItemTransferStatus.Proposed,
				Source = source,
				Destination = destination,
				ItemData = citem,
				ItemType = citem.ID,
				ItemComponents = citem.Items,
				MergeCondition = mergeCondition,
				RefuseMergeWith = refuse_merge_with
			});
			return entity;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0002148D File Offset: 0x0001F68D
		protected Entity CreateProposal(EntityContext ctx, Entity item, Entity source, Entity destination, TransferFlags flags = TransferFlags.Null, int refuse_merge_with = 0)
		{
			return TransferProposalSystem.CreateProposal(ctx, this, item, source, destination, flags, refuse_merge_with);
		}

		// Token: 0x06000802 RID: 2050
		public abstract void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx);

		// Token: 0x06000803 RID: 2051
		public abstract void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx);

		// Token: 0x06000804 RID: 2052
		public abstract void Tidy(EntityContext ctx, CItemTransferProposal proposal);

		// Token: 0x06000806 RID: 2054 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
