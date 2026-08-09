using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000271 RID: 625
	[UpdateAfter(typeof(ItemTransferLatePrune))]
	[UpdateInGroup(typeof(ItemTransferGroup))]
	public class ItemTransferResolve : ComponentSystemGroup
	{
		// Token: 0x0600077C RID: 1916 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
