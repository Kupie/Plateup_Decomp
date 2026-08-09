using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000489 RID: 1161
	[UpdateInGroup(typeof(SimulationSystemGroup), OrderLast = true)]
	[ExecuteAlways]
	public class EndSimBarrier : GroupedEntityCommandBufferSystem
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x00002676 File Offset: 0x00000876
		public override ECB ECB
		{
			get
			{
				return ECB.End;
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x000399EF File Offset: 0x00037BEF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
