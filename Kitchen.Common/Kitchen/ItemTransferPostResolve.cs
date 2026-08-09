using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000272 RID: 626
	[UpdateInGroup(typeof(ItemTransferGroup))]
	[UpdateAfter(typeof(ItemTransferResolve))]
	public class ItemTransferPostResolve : ComponentSystemGroup
	{
		// Token: 0x0600077E RID: 1918 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
