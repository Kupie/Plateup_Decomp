using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000292 RID: 658
	public interface ISendTransfers
	{
		// Token: 0x060007FC RID: 2044
		void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx);

		// Token: 0x060007FD RID: 2045
		void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx);

		// Token: 0x060007FE RID: 2046
		void Tidy(EntityContext ctx, CItemTransferProposal proposal);
	}
}
