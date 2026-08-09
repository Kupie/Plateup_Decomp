using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200026C RID: 620
	[UpdateInGroup(typeof(ItemTransferGroup))]
	public class ItemTransferSetup : ComponentSystemGroup
	{
		// Token: 0x06000772 RID: 1906 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
