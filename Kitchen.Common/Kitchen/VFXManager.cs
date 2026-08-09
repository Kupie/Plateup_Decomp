using System;
using Sirenix.OdinInspector;
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x02000527 RID: 1319
	public class VFXManager : SerializedMonoBehaviour
	{
		// Token: 0x06000F90 RID: 3984 RVA: 0x000418D7 File Offset: 0x0003FAD7
		private void OnEnable()
		{
			if (this.Effect == null)
			{
				this.FindEffect();
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x000418ED File Offset: 0x0003FAED
		private void FindEffect()
		{
			this.Effect = base.GetComponentInChildren<VisualEffect>(true);
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x000418FC File Offset: 0x0003FAFC
		public void OnDestroy()
		{
			if (VFXPool.Pool == null)
			{
				return;
			}
			if (this.Effect == null)
			{
				this.FindEffect();
				if (this.Effect == null)
				{
					return;
				}
			}
			this.Effect.enabled = false;
			VFXPool.Pool.CommitToPool(this.Effect.transform);
		}

		// Token: 0x04000D31 RID: 3377
		public VisualEffect Effect;
	}
}
