using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200026F RID: 623
	[UpdateAfter(typeof(ItemTransferEarlyPrune))]
	[UpdateInGroup(typeof(ItemTransferGroup))]
	public class ItemTransferAccept : ComponentSystemGroup
	{
		// Token: 0x06000778 RID: 1912 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
