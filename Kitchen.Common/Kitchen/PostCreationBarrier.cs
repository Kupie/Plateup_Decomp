using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000488 RID: 1160
	[UpdateInGroup(typeof(CreationGroup), OrderLast = true)]
	public class PostCreationBarrier : GroupedEntityCommandBufferSystem
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x000399F7 File Offset: 0x00037BF7
		public override ECB ECB
		{
			get
			{
				return ECB.PostCreation;
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x000399EF File Offset: 0x00037BEF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
