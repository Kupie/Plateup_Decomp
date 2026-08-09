using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000446 RID: 1094
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class CustomerAssignmentGroup : ComponentSystemGroup
	{
		// Token: 0x06000C22 RID: 3106 RVA: 0x00030BBC File Offset: 0x0002EDBC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
