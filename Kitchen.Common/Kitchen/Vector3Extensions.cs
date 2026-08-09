using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004DB RID: 1243
	public static class Vector3Extensions
	{
		// Token: 0x06000E60 RID: 3680 RVA: 0x0003DE3C File Offset: 0x0003C03C
		public static float Chebyshev(this Vector3 vec)
		{
			return Mathf.Max(Mathf.Abs(vec.x), Mathf.Max(Mathf.Abs(vec.y), Mathf.Abs(vec.z)));
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0003DE69 File Offset: 0x0003C069
		public static Vector3 ToWorld(this Vector2 vec)
		{
			return new Vector3(vec.x, 0f, vec.y);
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0003DE81 File Offset: 0x0003C081
		public static Vector3 ToWorld(this Vector3 vec)
		{
			return new Vector3(vec.x, 0f, vec.y);
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0003DE99 File Offset: 0x0003C099
		public static Vector3 ToFlat(this Vector3 vec)
		{
			return new Vector2(vec.x, vec.y);
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0003DEB1 File Offset: 0x0003C0B1
		public static Vector3 Rounded(this Vector3 vec)
		{
			return new Vector3((float)Mathf.RoundToInt(vec.x), (float)Mathf.RoundToInt(vec.y), (float)Mathf.RoundToInt(vec.z));
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0003DEDC File Offset: 0x0003C0DC
		public static Vector3 XZY(this Vector3 vec)
		{
			return new Vector3(vec.x, vec.z, vec.y);
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0003DEF5 File Offset: 0x0003C0F5
		public static bool IsSameTile(this Vector3 vec, Vector3 other)
		{
			return (vec.Rounded() - other.Rounded()).Chebyshev() < 0.1f;
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0003DF14 File Offset: 0x0003C114
		public static bool ApproximatelyEqual(this Vector3 vec, Vector3 other)
		{
			return Mathf.Abs(vec.x - other.x) < 0.001f && Mathf.Abs(vec.y - other.y) < 0.001f && Mathf.Abs(vec.z - other.z) < 0.001f;
		}
	}
}
