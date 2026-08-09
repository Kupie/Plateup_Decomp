using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200047D RID: 1149
	[UpdateInGroup(typeof(SimulationSystemGroup), OrderLast = true)]
	[UpdateAfter(typeof(EndSimulationEntityCommandBufferSystem))]
	public class EndOfFrameGroup : ComponentSystemGroup
	{
		// Token: 0x06000CB1 RID: 3249 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
