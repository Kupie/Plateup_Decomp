using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000266 RID: 614
	public interface IAcceptTransfers
	{
		// Token: 0x06000761 RID: 1889
		void AcceptTransfer(Entity proposal, Entity acceptance, EntityContext ctx, out Entity return_item);
	}
}
