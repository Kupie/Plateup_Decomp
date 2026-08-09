using System;
using Platforms;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000518 RID: 1304
	public class Mirror : SerializedMonoBehaviour
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000F60 RID: 3936 RVA: 0x00012988 File Offset: 0x00010B88
		public MemoryManagerHandle Handle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x000410B4 File Offset: 0x0003F2B4
		public void OnEnable()
		{
			if (!PlatformSettings.ShowLobbyMirrors)
			{
				this.Camera.enabled = false;
				this.MirrorSurface.gameObject.SetActive(false);
				return;
			}
			if (this.Target == null)
			{
				this.Camera.enabled = true;
				bool flag;
				this.Target = this.Handle.Register<RenderTexture>(new RenderTexture(64, 64, 0), out flag);
			}
			this.MirrorSurface.material.SetTexture("_BaseMap", this.Target);
			this.Camera.targetTexture = this.Target;
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0004114C File Offset: 0x0003F34C
		public void OnDestroy()
		{
			global::UnityEngine.Object.Destroy(this.Target);
			this.Target = null;
			this.Handle.Dispose();
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00041179 File Offset: 0x0003F379
		public void SetActive(bool active)
		{
			if (!PlatformSettings.ShowLobbyMirrors)
			{
				this.Camera.enabled = false;
				this.MirrorSurface.gameObject.SetActive(false);
				return;
			}
			this.Camera.enabled = active;
		}

		// Token: 0x04000D06 RID: 3334
		public Camera Camera;

		// Token: 0x04000D07 RID: 3335
		public Renderer MirrorSurface;

		// Token: 0x04000D08 RID: 3336
		public RenderTexture Target;
	}
}
