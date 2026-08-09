using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x02000004 RID: 4
public class BlitOutlineFeature : ScriptableRendererFeature
{
	// Token: 0x0600000A RID: 10 RVA: 0x00002620 File Offset: 0x00000820
	public override void Create()
	{
		this.outlinePass = new BlitOutlineFeature.BlitOutlinePass(this.settings.outlineMaterial);
		this.outlinePass.renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002648 File Offset: 0x00000848
	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (this.settings.outlineMaterial == null)
		{
			Debug.LogWarningFormat("Missing Outline Material", Array.Empty<object>());
			return;
		}
		if (renderingData.cameraData.renderType == CameraRenderType.Base && (renderingData.cameraData.cameraType & CameraType.Preview) == (CameraType)0)
		{
			this.outlinePass.Setup(renderer.cameraColorTarget, RenderTargetHandle.CameraTarget);
			renderer.EnqueuePass(this.outlinePass);
		}
	}

	// Token: 0x04000001 RID: 1
	public BlitOutlineFeature.OutlineSettings settings = new BlitOutlineFeature.OutlineSettings();

	// Token: 0x04000002 RID: 2
	private BlitOutlineFeature.BlitOutlinePass outlinePass;

	// Token: 0x02000060 RID: 96
	private class BlitOutlinePass : ScriptableRenderPass
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000EC8D File Offset: 0x0000CE8D
		// (set) Token: 0x06000322 RID: 802 RVA: 0x0000EC95 File Offset: 0x0000CE95
		private RenderTargetIdentifier source { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000EC9E File Offset: 0x0000CE9E
		// (set) Token: 0x06000324 RID: 804 RVA: 0x0000ECA6 File Offset: 0x0000CEA6
		private RenderTargetHandle destination { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000ECAF File Offset: 0x0000CEAF
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000ECB7 File Offset: 0x0000CEB7
		private RenderTextureDescriptor descriptor { get; set; }

		// Token: 0x06000327 RID: 807 RVA: 0x0000ECC0 File Offset: 0x0000CEC0
		public void Setup(RenderTargetIdentifier source, RenderTargetHandle destination)
		{
			this.source = source;
			this.destination = destination;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000ECD0 File Offset: 0x0000CED0
		public BlitOutlinePass(Material outlineMaterial)
		{
			this.outlineMaterial = outlineMaterial;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000ECDF File Offset: 0x0000CEDF
		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000ECE4 File Offset: 0x0000CEE4
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get("_BlitOutlinePass");
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.depthBufferBits = 0;
			if (this.destination == RenderTargetHandle.CameraTarget)
			{
				commandBuffer.GetTemporaryRT(this.pingTexture.id, cameraTargetDescriptor, FilterMode.Point);
				base.Blit(commandBuffer, this.source, this.pingTexture.Identifier(), this.outlineMaterial, 0);
				base.Blit(commandBuffer, this.pingTexture.Identifier(), this.source, null, 0);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000ED7C File Offset: 0x0000CF7C
		public override void FrameCleanup(CommandBuffer cmd)
		{
			if (this.destination == RenderTargetHandle.CameraTarget)
			{
				cmd.ReleaseTemporaryRT(this.pingTexture.id);
			}
		}

		// Token: 0x04000287 RID: 647
		public Material outlineMaterial;

		// Token: 0x04000288 RID: 648
		private RenderTargetHandle pingTexture;

		// Token: 0x04000289 RID: 649
		private RenderTargetHandle pongTexture;
	}

	// Token: 0x02000061 RID: 97
	[Serializable]
	public class OutlineSettings
	{
		// Token: 0x0400028A RID: 650
		public Material outlineMaterial;
	}
}
