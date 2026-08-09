using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000267 RID: 615
	[UpdateInGroup(typeof(ItemTransferAccept))]
	public abstract class TransferAcceptSystem : GenericSystemBase, IAcceptTransfers
	{
		// Token: 0x06000762 RID: 1890 RVA: 0x0001EB0D File Offset: 0x0001CD0D
		public static Entity Accept(EntityManager em, GenericSystemBase system, Entity proposal, TransferFlags flags)
		{
			return TransferAcceptSystem.Accept(new EntityContext(em), system, proposal, flags);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0001EB20 File Offset: 0x0001CD20
		public static Entity Accept(EntityContext ctx, GenericSystemBase system, Entity proposal, TransferFlags flags)
		{
			Entity entity = ctx.CreateEntity();
			ctx.Set<CItemTransferAccept>(entity, new CItemTransferAccept
			{
				ResolutionSystem = system,
				Proposal = proposal,
				Flags = flags,
				Status = ItemAcceptStatus.Accepted
			});
			return entity;
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0001EB6C File Offset: 0x0001CD6C
		public Entity Accept(Entity proposal, TransferFlags flags = TransferFlags.Null)
		{
			return TransferAcceptSystem.Accept(base.EntityManager, this, proposal, flags);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0001EB7C File Offset: 0x0001CD7C
		public Entity Accept(EntityContext ctx, Entity proposal, TransferFlags flags = TransferFlags.Null)
		{
			return TransferAcceptSystem.Accept(ctx, this, proposal, flags);
		}

		// Token: 0x06000766 RID: 1894
		public abstract void AcceptTransfer(Entity proposal, Entity acceptance, EntityContext ctx, out Entity return_item);

		// Token: 0x06000768 RID: 1896 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
