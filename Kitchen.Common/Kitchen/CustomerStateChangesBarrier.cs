using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000493 RID: 1171
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup), OrderLast = true)]
	public class CustomerStateChangesBarrier : GroupedEntityCommandBufferSystem
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		public override ECB ECB
		{
			get
			{
				return ECB.StateChanges;
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x000399EF File Offset: 0x00037BEF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
