using System;
using UnityEngine;
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x02000524 RID: 1316
	public class VFXWhenChildNonEmpty : MonoBehaviour
	{
		// Token: 0x06000F85 RID: 3973 RVA: 0x0004181D File Offset: 0x0003FA1D
		private void Update()
		{
			if (this.Transform == null)
			{
				return;
			}
			this.VFX.SetBool("IsHolding", this.Transform.childCount > 0);
		}

		// Token: 0x04000D2B RID: 3371
		public Transform Transform;

		// Token: 0x04000D2C RID: 3372
		public VisualEffect VFX;
	}
}
