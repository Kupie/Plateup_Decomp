using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200026E RID: 622
	[UpdateAfter(typeof(ItemTransferPropose))]
	[UpdateInGroup(typeof(ItemTransferGroup))]
	public class ItemTransferEarlyPrune : ComponentSystemGroup
	{
		// Token: 0x06000776 RID: 1910 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
