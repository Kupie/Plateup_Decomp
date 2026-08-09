using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000482 RID: 1154
	[UpdateInGroup(typeof(DestructionGroup), OrderLast = true)]
	public class DestructionGroupBarrier : GroupedEntityCommandBufferSystem
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x000399E4 File Offset: 0x00037BE4
		public override ECB ECB
		{
			get
			{
				return ECB.DestructionGroup;
			}
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000399EF File Offset: 0x00037BEF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
