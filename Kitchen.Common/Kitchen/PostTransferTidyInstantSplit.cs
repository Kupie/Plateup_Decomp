using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200027C RID: 636
	[UpdateInGroup(typeof(ItemTransferPostResolve))]
	public class PostTransferTidyInstantSplit : GenericSystemBase
	{
		// Token: 0x06000785 RID: 1925 RVA: 0x0001F104 File Offset: 0x0001D304
		protected override void Initialise()
		{
			base.Initialise();
			this.Accepts = base.GetEntityQuery(new ComponentType[] { typeof(CItemTransferAccept) });
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0001F134 File Offset: 0x0001D334
		protected override void OnUpdate()
		{
			using (NativeArray<CItemTransferAccept> nativeArray = this.Accepts.ToComponentDataArray<CItemTransferAccept>(Allocator.Temp))
			{
				foreach (CItemTransferAccept citemTransferAccept in nativeArray)
				{
					CItemTransferProposal citemTransferProposal;
					CInstantlyCompleteSplit cinstantlyCompleteSplit;
					if (citemTransferAccept.Status == ItemAcceptStatus.Accepted && base.Require<CItemTransferProposal>(citemTransferAccept.Proposal, out citemTransferProposal) && base.Require<CInstantlyCompleteSplit>(citemTransferProposal.Destination, out cinstantlyCompleteSplit))
					{
						base.Set<CInstantProcessToolOnCooldown>(cinstantlyCompleteSplit.Tool);
					}
				}
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040006BB RID: 1723
		private EntityQuery Accepts;
	}
}
