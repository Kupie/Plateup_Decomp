using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200050F RID: 1295
	public class FadeAtNight : MonoBehaviour
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x00012988 File Offset: 0x00010B88
		private MemoryManagerHandle Handle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x000407F4 File Offset: 0x0003E9F4
		public void Start()
		{
			foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
			{
				Material material = this.Handle.Register<Material>(renderer.material);
				if (material.shader.name == this.ReplaceShader)
				{
					material.shader = this.ReplaceWith.shader;
				}
			}
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0004085C File Offset: 0x0003EA5C
		private void OnDestroy()
		{
			this.Handle.Dispose();
		}

		// Token: 0x04000CE8 RID: 3304
		public string ReplaceShader = "Simple Flat";

		// Token: 0x04000CE9 RID: 3305
		public Material ReplaceWith;
	}
}
