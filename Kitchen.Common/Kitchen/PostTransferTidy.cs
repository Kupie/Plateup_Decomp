using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200027B RID: 635
	[UpdateInGroup(typeof(ItemTransferPostResolve), OrderLast = true)]
	public class PostTransferTidy : GenericSystemBase
	{
		// Token: 0x06000780 RID: 1920 RVA: 0x0001EFC0 File Offset: 0x0001D1C0
		protected override void Initialise()
		{
			base.Initialise();
			this.Proposals = base.GetEntityQuery(new ComponentType[] { typeof(CItemTransferProposal) });
			this.Accepts = base.GetEntityQuery(new ComponentType[] { typeof(CItemTransferAccept) });
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0001F023 File Offset: 0x0001D223
		public override void PostInitialisation()
		{
			base.PostInitialisation();
			this.ResolveTransfers = base.World.GetExistingSystem<ResolveTransfers>();
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0001F03C File Offset: 0x0001D23C
		protected override void OnUpdate()
		{
			using (NativeArray<CItemTransferProposal> nativeArray = this.Proposals.ToComponentDataArray<CItemTransferProposal>(Allocator.Temp))
			{
				EntityContext entityContext = new EntityContext(base.EntityManager);
				foreach (CItemTransferProposal citemTransferProposal in nativeArray)
				{
					ISendTransfers sendTransfers;
					if (this.ResolveTransfers.ResolveSend(citemTransferProposal.ResolutionSystem, out sendTransfers))
					{
						sendTransfers.Tidy(entityContext, citemTransferProposal);
					}
				}
				base.EntityManager.DestroyEntity(this.Proposals);
				base.EntityManager.DestroyEntity(this.Accepts);
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040006B8 RID: 1720
		private EntityQuery Proposals;

		// Token: 0x040006B9 RID: 1721
		private EntityQuery Accepts;

		// Token: 0x040006BA RID: 1722
		private ResolveTransfers ResolveTransfers;
	}
}
