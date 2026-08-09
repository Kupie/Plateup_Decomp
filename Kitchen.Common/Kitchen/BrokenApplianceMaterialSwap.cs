using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000530 RID: 1328
	public class BrokenApplianceMaterialSwap : MonoBehaviour, IViewModifier
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000FAC RID: 4012 RVA: 0x00012988 File Offset: 0x00010B88
		private MemoryManagerHandle Handle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x000420A8 File Offset: 0x000402A8
		private void OnDestroy()
		{
			this.Handle.Dispose();
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x000420C4 File Offset: 0x000402C4
		public void UpdateState(ApplianceView.ViewData view_data)
		{
			this.Handle.Register<Material>(this.Renderer.material);
			this.Renderer.material = (view_data.Broken ? this.Broken : this.Default);
		}

		// Token: 0x04000D51 RID: 3409
		public Material Default;

		// Token: 0x04000D52 RID: 3410
		public Material Broken;

		// Token: 0x04000D53 RID: 3411
		public Renderer Renderer;
	}
}
