using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x02000007 RID: 7
public class VertexColourFeature : ScriptableRendererFeature
{
	// Token: 0x06000013 RID: 19 RVA: 0x000027F4 File Offset: 0x000009F4
	public override void Create()
	{
		this.depthNormalsPass = new VertexColourFeature.VertexColourPass(this.depthNormalsMaterial, this.Ghosts, this.Statics, this.Food);
		this.depthNormalsPass.renderPassEvent = RenderPassEvent.AfterRenderingPrePasses;
		this.depthNormalsTexture.Init("_CameraVertexColourTexture");
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002844 File Offset: 0x00000A44
	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
		cameraTargetDescriptor.useMipMap = true;
		this.depthNormalsPass.Setup(cameraTargetDescriptor, this.depthNormalsTexture);
		renderer.EnqueuePass(this.depthNormalsPass);
	}

	// Token: 0x04000009 RID: 9
	private VertexColourFeature.VertexColourPass depthNormalsPass;

	// Token: 0x0400000A RID: 10
	private RenderTargetHandle depthNormalsTexture;

	// Token: 0x0400000B RID: 11
	public Material depthNormalsMaterial;

	// Token: 0x0400000C RID: 12
	public LayerMask Ghosts;

	// Token: 0x0400000D RID: 13
	public LayerMask Statics;

	// Token: 0x0400000E RID: 14
	public LayerMask Food;

	// Token: 0x02000066 RID: 102
	private class VertexColourPass : ScriptableRenderPass
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0000EFC1 File Offset: 0x0000D1C1
		// (set) Token: 0x06000346 RID: 838 RVA: 0x0000EFC9 File Offset: 0x0000D1C9
		private RenderTargetHandle colourAttachmentHandle { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000EFD2 File Offset: 0x0000D1D2
		// (set) Token: 0x06000348 RID: 840 RVA: 0x0000EFDA File Offset: 0x0000D1DA
		internal RenderTextureDescriptor descriptor { get; private set; }

		// Token: 0x06000349 RID: 841 RVA: 0x0000EFE4 File Offset: 0x0000D1E4
		public VertexColourPass(Material material, LayerMask ghosts, LayerMask statics, LayerMask food)
		{
			this.depthNormalsMaterial = material;
			this.Ghosts = ghosts;
			this.Statics = statics;
			this.Food = food;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000F037 File Offset: 0x0000D237
		public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle colourAttachmentHandle)
		{
			this.colourAttachmentHandle = colourAttachmentHandle;
			baseDescriptor.colorFormat = RenderTextureFormat.ARGB32;
			baseDescriptor.depthBufferBits = this.kDepthBufferBits;
			this.descriptor = baseDescriptor;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000F05C File Offset: 0x0000D25C
		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			cmd.GetTemporaryRT(this.colourAttachmentHandle.id, this.descriptor, FilterMode.Trilinear);
			base.ConfigureTarget(this.colourAttachmentHandle.Identifier());
			base.ConfigureClear(ClearFlag.All, Color.black);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000F0A4 File Offset: 0x0000D2A4
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(this.m_ProfilerTag);
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			SortingCriteria defaultOpaqueSortFlags = renderingData.cameraData.defaultOpaqueSortFlags;
			FilteringSettings filteringSettings = new FilteringSettings(new RenderQueueRange?(RenderQueueRange.opaque), this.Statics, uint.MaxValue, 0);
			FilteringSettings filteringSettings2 = new FilteringSettings(new RenderQueueRange?(RenderQueueRange.opaque), ~this.Statics & ~this.Ghosts & ~this.Food, uint.MaxValue, 0);
			FilteringSettings filteringSettings3 = new FilteringSettings(new RenderQueueRange?(RenderQueueRange.all), this.Ghosts, uint.MaxValue, 0);
			new FilteringSettings(new RenderQueueRange?(RenderQueueRange.all), this.Food, uint.MaxValue, 0);
			DrawingSettings drawingSettings = base.CreateDrawingSettings(this.m_ShaderTagId, ref renderingData, defaultOpaqueSortFlags);
			drawingSettings.perObjectData = PerObjectData.None;
			drawingSettings.enableDynamicBatching = true;
			drawingSettings.overrideMaterial = this.depthNormalsMaterial;
			drawingSettings.overrideMaterialPassIndex = 1;
			DrawingSettings drawingSettings2 = base.CreateDrawingSettings(this.m_ShaderTagId, ref renderingData, defaultOpaqueSortFlags);
			drawingSettings2.perObjectData = PerObjectData.None;
			drawingSettings2.enableDynamicBatching = true;
			drawingSettings2.overrideMaterial = this.depthNormalsMaterial;
			drawingSettings2.overrideMaterialPassIndex = 0;
			DrawingSettings drawingSettings3 = base.CreateDrawingSettings(this.m_ShaderTagId, ref renderingData, defaultOpaqueSortFlags);
			drawingSettings3.perObjectData = PerObjectData.None;
			drawingSettings3.enableDynamicBatching = true;
			drawingSettings3.overrideMaterial = this.depthNormalsMaterial;
			drawingSettings3.overrideMaterialPassIndex = 2;
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings2, ref filteringSettings2);
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings3, ref filteringSettings3);
			commandBuffer.SetGlobalTexture("_CameraVertexColourTexture", this.colourAttachmentHandle.id);
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000F268 File Offset: 0x0000D468
		public override void FrameCleanup(CommandBuffer cmd)
		{
			if (this.colourAttachmentHandle != RenderTargetHandle.CameraTarget)
			{
				cmd.ReleaseTemporaryRT(this.colourAttachmentHandle.id);
				this.colourAttachmentHandle = RenderTargetHandle.CameraTarget;
			}
		}

		// Token: 0x04000299 RID: 665
		private int kDepthBufferBits = 32;

		// Token: 0x0400029C RID: 668
		private Material depthNormalsMaterial;

		// Token: 0x0400029D RID: 669
		private string m_ProfilerTag = "Vertex Colour Texture Prepass";

		// Token: 0x0400029E RID: 670
		private ShaderTagId m_ShaderTagId = new ShaderTagId("DepthOnly");

		// Token: 0x0400029F RID: 671
		private LayerMask Ghosts;

		// Token: 0x040002A0 RID: 672
		private LayerMask Statics;

		// Token: 0x040002A1 RID: 673
		private LayerMask Food;
	}
}
