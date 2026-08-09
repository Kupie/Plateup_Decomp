using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004D9 RID: 1241
	public static class QuaternionExtensions
	{
		// Token: 0x06000E5A RID: 3674 RVA: 0x0003DCFC File Offset: 0x0003BEFC
		public static bool IsChangedFrom(this Quaternion q, Quaternion other)
		{
			return Mathf.Abs(q.w - other.w) > 0.001f || Mathf.Abs(q.x - other.x) > 0.001f || Mathf.Abs(q.y - other.y) > 0.001f || Mathf.Abs(q.z - other.z) > 0.001f;
		}
	}
}
