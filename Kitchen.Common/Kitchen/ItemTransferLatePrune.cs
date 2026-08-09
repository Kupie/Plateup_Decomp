using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000270 RID: 624
	[UpdateAfter(typeof(ItemTransferAccept))]
	[UpdateInGroup(typeof(ItemTransferGroup))]
	public class ItemTransferLatePrune : ComponentSystemGroup
	{
		// Token: 0x0600077A RID: 1914 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
