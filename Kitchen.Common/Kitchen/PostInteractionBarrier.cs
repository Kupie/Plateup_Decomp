using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200048F RID: 1167
	[UpdateInGroup(typeof(InteractionGroup), OrderLast = true)]
	public class PostInteractionBarrier : GroupedEntityCommandBufferSystem
	{
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x000031ED File Offset: 0x000013ED
		public override ECB ECB
		{
			get
			{
				return ECB.PostInteraction;
			}
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x000399EF File Offset: 0x00037BEF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
