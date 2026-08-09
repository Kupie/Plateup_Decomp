using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000472 RID: 1138
	[RequireComponent(typeof(Camera))]
	public class ScreenshotCamera : MonoBehaviour
	{
		// Token: 0x06000C85 RID: 3205 RVA: 0x00038F02 File Offset: 0x00037102
		private void Awake()
		{
			ScreenshotCamera.PrimaryCamera = this;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00038F0C File Offset: 0x0003710C
		private void LateUpdate()
		{
			if (!this.ShouldTakeScreenshot)
			{
				return;
			}
			this.ShouldTakeScreenshot = false;
			if (ScreenshotCamera.Screenshot != null)
			{
				global::UnityEngine.Object.Destroy(ScreenshotCamera.Screenshot);
			}
			Camera component = base.GetComponent<Camera>();
			RenderTexture temporary = RenderTexture.GetTemporary(component.pixelWidth, component.pixelHeight, 0, RenderTextureFormat.ARGB32);
			RenderTexture targetTexture = component.targetTexture;
			RenderTexture.active = temporary;
			component.targetTexture = temporary;
			component.Render();
			component.targetTexture = targetTexture;
			Texture2D texture2D = new Texture2D(temporary.width, temporary.height);
			texture2D.ReadPixels(new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), 0, 0);
			texture2D.Apply();
			RenderTexture.ReleaseTemporary(temporary);
			RenderTexture.active = targetTexture;
			ScreenshotCamera.Screenshot = texture2D;
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00038FCB File Offset: 0x000371CB
		public void RequestScreenshot()
		{
			this.ShouldTakeScreenshot = true;
		}

		// Token: 0x04000BD1 RID: 3025
		public static Texture2D Screenshot;

		// Token: 0x04000BD2 RID: 3026
		public static ScreenshotCamera PrimaryCamera;

		// Token: 0x04000BD3 RID: 3027
		private bool ShouldTakeScreenshot;
	}
}
