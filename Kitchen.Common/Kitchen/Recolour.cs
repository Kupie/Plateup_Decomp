using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200051D RID: 1309
	public class Recolour : MonoBehaviour
	{
		// Token: 0x06000F73 RID: 3955 RVA: 0x0004146C File Offset: 0x0003F66C
		private void Start()
		{
			if (this.Renderer == null)
			{
				return;
			}
			MemoryManager.Handle(this).Register<Material>(this.Renderer.material).SetColor(Recolour.Property, Color.HSVToRGB(global::UnityEngine.Random.value, 0.25f, 0.75f));
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x000414C0 File Offset: 0x0003F6C0
		private void OnDestroy()
		{
			MemoryManager.Handle(this).Dispose();
		}

		// Token: 0x04000D16 RID: 3350
		public MeshRenderer Renderer;

		// Token: 0x04000D17 RID: 3351
		private static readonly int Property = Shader.PropertyToID("_Color0");
	}
}
