using System;
using UnityEngine;

namespace Kitchen.Subview
{
	// Token: 0x02000054 RID: 84
	public class ApplyScreenshot : MonoBehaviour
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x00007108 File Offset: 0x00005308
		private void Awake()
		{
			this.Handle = this;
			if (ScreenshotCamera.Screenshot != null)
			{
				this.Handle.Register<Material>(this.Photo.material);
				this.Photo.material.SetTexture(ApplyScreenshot.Photograph, ScreenshotCamera.Screenshot);
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000715F File Offset: 0x0000535F
		private void OnDestroy()
		{
			this.Handle.Dispose();
		}

		// Token: 0x040000F0 RID: 240
		public MeshRenderer Photo;

		// Token: 0x040000F1 RID: 241
		private static readonly int Photograph = Shader.PropertyToID("_Photograph");

		// Token: 0x040000F2 RID: 242
		private MemoryManagerHandle Handle;
	}
}
