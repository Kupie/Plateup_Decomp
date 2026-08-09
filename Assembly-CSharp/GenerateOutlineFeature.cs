using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x02000006 RID: 6
public class GenerateOutlineFeature : ScriptableRendererFeature
{
	// Token: 0x06000010 RID: 16 RVA: 0x00002747 File Offset: 0x00000947
	public override void Create()
	{
		this.outlinePass = new GenerateOutlineFeature.GenerateOutlinePass(this.settings.outlineMaterial);
		this.outlinePass.renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
		this.targetTexture.Init("_OutlineTexture");
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002780 File Offset: 0x00000980
	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (this.settings.outlineMaterial == null)
		{
			Debug.LogWarningFormat("Missing Outline Material", Array.Empty<object>());
			return;
		}
		if ((renderingData.cameraData.cameraType & CameraType.Preview) == (CameraType)0)
		{
			this.outlinePass.Setup(renderer.cameraColorTarget, RenderTargetHandle.CameraTarget);
			renderer.EnqueuePass(this.outlinePass);
		}
	}

	// Token: 0x04000006 RID: 6
	public GenerateOutlineFeature.OutlineSettings settings = new GenerateOutlineFeature.OutlineSettings();

	// Token: 0x04000007 RID: 7
	private GenerateOutlineFeature.GenerateOutlinePass outlinePass;

	// Token: 0x04000008 RID: 8
	private RenderTargetHandle targetTexture;

	// Token: 0x02000064 RID: 100
	private class GenerateOutlinePass : ScriptableRenderPass
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000EE81 File Offset: 0x0000D081
		// (set) Token: 0x0600033A RID: 826 RVA: 0x0000EE89 File Offset: 0x0000D089
		private RenderTargetIdentifier source { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000EE92 File Offset: 0x0000D092
		// (set) Token: 0x0600033C RID: 828 RVA: 0x0000EE9A File Offset: 0x0000D09A
		private RenderTargetHandle destination { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000EEA3 File Offset: 0x0000D0A3
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0000EEAB File Offset: 0x0000D0AB
		private RenderTextureDescriptor descriptor { get; set; }

		// Token: 0x0600033F RID: 831 RVA: 0x0000EEB4 File Offset: 0x0000D0B4
		public void Setup(RenderTargetIdentifier source, RenderTargetHandle destination)
		{
			this.source = source;
			this.destination = destination;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000EEC4 File Offset: 0x0000D0C4
		public GenerateOutlinePass(Material outlineMaterial)
		{
			this.outlineMaterial = outlineMaterial;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000EED3 File Offset: 0x0000D0D3
		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000EED8 File Offset: 0x0000D0D8
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get("_GenerateOutlinePass");
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.depthBufferBits = 0;
			if (this.destination == RenderTargetHandle.CameraTarget)
			{
				commandBuffer.GetTemporaryRT(this.pingTexture.id, cameraTargetDescriptor, FilterMode.Bilinear);
				base.Blit(commandBuffer, this.source, this.pingTexture.Identifier(), this.outlineMaterial, 0);
				base.Blit(commandBuffer, this.pingTexture.Identifier(), this.source, null, 0);
			}
			else
			{
				base.Blit(commandBuffer, this.source, this.destination.Identifier(), this.outlineMaterial, 0);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000EF94 File Offset: 0x0000D194
		public override void FrameCleanup(CommandBuffer cmd)
		{
			if (this.destination == RenderTargetHandle.CameraTarget)
			{
				cmd.ReleaseTemporaryRT(this.pingTexture.id);
			}
		}

		// Token: 0x04000295 RID: 661
		public Material outlineMaterial;

		// Token: 0x04000296 RID: 662
		private RenderTargetHandle pingTexture;

		// Token: 0x04000297 RID: 663
		private RenderTargetHandle pongTexture;
	}

	// Token: 0x02000065 RID: 101
	[Serializable]
	public class OutlineSettings
	{
		// Token: 0x04000298 RID: 664
		public Material outlineMaterial;
	}
}
