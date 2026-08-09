using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200053C RID: 1340
	public struct FloatInterpolator : IValueInterpolator<float>
	{
		// Token: 0x06000FDD RID: 4061 RVA: 0x000425F3 File Offset: 0x000407F3
		public float Lerp(float t1, float t2, float f)
		{
			return Mathf.Lerp(t1, t2, f);
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x000425FD File Offset: 0x000407FD
		public float Distance(float t1, float t2)
		{
			return Mathf.Abs(t2 - t1);
		}
	}
}
