using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200049A RID: 1178
	[UpdateAfter(typeof(ViewSystemsGroup))]
	[UpdateInGroup(typeof(SimulationSystemGroup), OrderLast = true)]
	public class PostViewSystemsBarrier : GroupedEntityCommandBufferSystem
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x000399FA File Offset: 0x00037BFA
		public override ECB ECB
		{
			get
			{
				return ECB.ViewSystems;
			}
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x000399EF File Offset: 0x00037BEF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
