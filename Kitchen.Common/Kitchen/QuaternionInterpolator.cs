using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200053E RID: 1342
	public struct QuaternionInterpolator : IValueInterpolator<Quaternion>
	{
		// Token: 0x06000FE1 RID: 4065 RVA: 0x0004261A File Offset: 0x0004081A
		public Quaternion Lerp(Quaternion t1, Quaternion t2, float f)
		{
			return Quaternion.Slerp(t1, t2, f);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x00042624 File Offset: 0x00040824
		public float Distance(Quaternion t1, Quaternion t2)
		{
			return Quaternion.Angle(t2, t1);
		}
	}
}
