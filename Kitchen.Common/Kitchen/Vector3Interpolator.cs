using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200053D RID: 1341
	public struct Vector3Interpolator : IValueInterpolator<Vector3>
	{
		// Token: 0x06000FDF RID: 4063 RVA: 0x00042607 File Offset: 0x00040807
		public Vector3 Lerp(Vector3 t1, Vector3 t2, float f)
		{
			return Vector3.Lerp(t1, t2, f);
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00042611 File Offset: 0x00040811
		public float Distance(Vector3 t1, Vector3 t2)
		{
			return Vector3.Distance(t1, t2);
		}
	}
}
