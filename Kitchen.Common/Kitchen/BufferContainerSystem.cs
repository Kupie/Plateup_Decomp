using System;
using System.Collections.Generic;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004A1 RID: 1185
	public class BufferContainerSystem : ComponentSystemBase
	{
		// Token: 0x06000D4E RID: 3406 RVA: 0x0003AC09 File Offset: 0x00038E09
		public void ReportECBUse(ECB ecb)
		{
			this.Buffers.Remove(ecb);
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0003AC18 File Offset: 0x00038E18
		public EntityCommandBuffer GetCommandBuffer(ECB ecb)
		{
			EntityCommandBuffer entityCommandBuffer;
			if (!this.Buffers.TryGetValue(ecb, out entityCommandBuffer) || !entityCommandBuffer.IsCreated || !entityCommandBuffer.ShouldPlayback)
			{
				entityCommandBuffer = this.ECBs[ecb].CreateCommandBuffer();
				this.Buffers[ecb] = entityCommandBuffer;
			}
			return entityCommandBuffer;
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x0003AC68 File Offset: 0x00038E68
		protected override void OnCreate()
		{
			GroupedEntityCommandBufferSystem[] array = new GroupedEntityCommandBufferSystem[]
			{
				base.World.GetOrCreateSystem<EndSimBarrier>(),
				base.World.GetOrCreateSystem<PostInteractionBarrier>(),
				base.World.GetOrCreateSystem<CustomerStateChangesBarrier>(),
				base.World.GetOrCreateSystem<DestructionGroupBarrier>(),
				base.World.GetOrCreateSystem<PostCreationBarrier>(),
				base.World.GetOrCreateSystem<PostViewSystemsBarrier>()
			};
			this.ECBs = new Dictionary<ECB, EntityCommandBufferSystem>(array.Length);
			foreach (GroupedEntityCommandBufferSystem groupedEntityCommandBufferSystem in array)
			{
				this.ECBs.Add(groupedEntityCommandBufferSystem.ECB, groupedEntityCommandBufferSystem);
			}
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void Update()
		{
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x0003AD17 File Offset: 0x00038F17
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000C04 RID: 3076
		protected Dictionary<ECB, EntityCommandBufferSystem> ECBs;

		// Token: 0x04000C05 RID: 3077
		private Dictionary<ECB, EntityCommandBuffer> Buffers = new Dictionary<ECB, EntityCommandBuffer>();
	}
}
