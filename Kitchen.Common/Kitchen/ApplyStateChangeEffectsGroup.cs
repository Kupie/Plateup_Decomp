using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000494 RID: 1172
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup), OrderLast = true)]
	[UpdateAfter(typeof(CustomerStateChangesBarrier))]
	public class ApplyStateChangeEffectsGroup : ComponentSystemGroup
	{
		// Token: 0x06000CE4 RID: 3300 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
