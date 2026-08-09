using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200049E RID: 1182
	public abstract class GroupedEntityCommandBufferSystem : EntityCommandBufferSystem
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000D3D RID: 3389
		public abstract ECB ECB { get; }

		// Token: 0x06000D3E RID: 3390 RVA: 0x0003A9D9 File Offset: 0x00038BD9
		protected override void OnUpdate()
		{
			base.OnUpdate();
			base.World.GetOrCreateSystem<BufferContainerSystem>().ReportECBUse(this.ECB);
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0003A9FF File Offset: 0x00038BFF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
