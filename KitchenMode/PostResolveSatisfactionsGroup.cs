using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000427 RID: 1063
	[UpdateInGroup(typeof(ItemTransferPostResolve), OrderFirst = true)]
	public class PostResolveSatisfactionsGroup : ComponentSystemGroup
	{
		// Token: 0x06000BB2 RID: 2994 RVA: 0x00030BBC File Offset: 0x0002EDBC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
