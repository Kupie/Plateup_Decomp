using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000499 RID: 1177
	[UpdateAfter(typeof(EndOfFrameGroup))]
	[UpdateInGroup(typeof(SimulationSystemGroup), OrderLast = true)]
	public class ViewSystemsGroup : ComponentSystemGroup
	{
		// Token: 0x06000CEE RID: 3310 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
