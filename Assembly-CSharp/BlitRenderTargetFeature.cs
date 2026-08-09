using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x02000005 RID: 5
public class BlitRenderTargetFeature : ScriptableRendererFeature
{
	// Token: 0x0600000D RID: 13 RVA: 0x000026C9 File Offset: 0x000008C9
	public override void Create()
	{
		this.outlinePass = new BlitRenderTargetFeature.BlitRenderTargetPass(this.settings.Texture);
		this.outlinePass.renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
		this.targetTexture.Init("_OutlineTexture");
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002701 File Offset: 0x00000901
	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if ((renderingData.cameraData.cameraType & CameraType.Preview) == (CameraType)0)
		{
			this.outlinePass.Setup(renderer.cameraColorTarget, RenderTargetHandle.CameraTarget);
			renderer.EnqueuePass(this.outlinePass);
		}
	}

	// Token: 0x04000003 RID: 3
	public BlitRenderTargetFeature.OutlineSettings settings = new BlitRenderTargetFeature.OutlineSettings();

	// Token: 0x04000004 RID: 4
	private BlitRenderTargetFeature.BlitRenderTargetPass outlinePass;

	// Token: 0x04000005 RID: 5
	private RenderTargetHandle targetTexture;

	// Token: 0x02000062 RID: 98
	private class BlitRenderTargetPass : ScriptableRenderPass
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000EDA9 File Offset: 0x0000CFA9
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000EDB1 File Offset: 0x0000CFB1
		private RenderTargetIdentifier source { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000EDBA File Offset: 0x0000CFBA
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0000EDC2 File Offset: 0x0000CFC2
		private RenderTargetHandle destination { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000EDCB File Offset: 0x0000CFCB
		// (set) Token: 0x06000332 RID: 818 RVA: 0x0000EDD3 File Offset: 0x0000CFD3
		private RenderTextureDescriptor descriptor { get; set; }

		// Token: 0x06000333 RID: 819 RVA: 0x0000EDDC File Offset: 0x0000CFDC
		public void Setup(RenderTargetIdentifier source, RenderTargetHandle destination)
		{
			this.source = source;
			this.destination = destination;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000EDEC File Offset: 0x0000CFEC
		public BlitRenderTargetPass(RenderTexture texture)
		{
			this.Texture = texture;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000EDFB File Offset: 0x0000CFFB
		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000EE00 File Offset: 0x0000D000
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get("_BlitRenderTarget");
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.depthBufferBits = 0;
			base.Blit(commandBuffer, this.Texture, this.source, null, 0);
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000EE54 File Offset: 0x0000D054
		public override void FrameCleanup(CommandBuffer cmd)
		{
			if (this.destination == RenderTargetHandle.CameraTarget)
			{
				cmd.ReleaseTemporaryRT(this.pingTexture.id);
			}
		}

		// Token: 0x0400028E RID: 654
		public RenderTexture Texture;

		// Token: 0x0400028F RID: 655
		private RenderTargetHandle pingTexture;

		// Token: 0x04000290 RID: 656
		private RenderTargetHandle pongTexture;
	}

	// Token: 0x02000063 RID: 99
	[Serializable]
	public class OutlineSettings
	{
		// Token: 0x04000291 RID: 657
		public RenderTexture Texture;
	}
}
