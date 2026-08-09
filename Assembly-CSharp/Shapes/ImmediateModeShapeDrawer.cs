using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shapes
{
	// Token: 0x02000020 RID: 32
	public class ImmediateModeShapeDrawer : MonoBehaviour
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00005D7B File Offset: 0x00003F7B
		public virtual void DrawShapes(Camera cam)
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005D80 File Offset: 0x00003F80
		private void OnCameraPreRender(Camera cam)
		{
			CameraType cameraType = cam.cameraType;
			if (cameraType == CameraType.Preview || cameraType == CameraType.Reflection)
			{
				return;
			}
			this.DrawShapes(cam);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00005DA5 File Offset: 0x00003FA5
		public virtual void OnEnable()
		{
			RenderPipelineManager.beginCameraRendering += this.DrawShapesSRP;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005DB8 File Offset: 0x00003FB8
		public virtual void OnDisable()
		{
			RenderPipelineManager.beginCameraRendering -= this.DrawShapesSRP;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005DCB File Offset: 0x00003FCB
		private void DrawShapesSRP(ScriptableRenderContext ctx, Camera cam)
		{
			this.OnCameraPreRender(cam);
		}
	}
}
