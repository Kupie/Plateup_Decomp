using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200026D RID: 621
	[UpdateInGroup(typeof(ItemTransferGroup))]
	[UpdateAfter(typeof(ItemTransferSetup))]
	public class ItemTransferPropose : ComponentSystemGroup
	{
		// Token: 0x06000774 RID: 1908 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
