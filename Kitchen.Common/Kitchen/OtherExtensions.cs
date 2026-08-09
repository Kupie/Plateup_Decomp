using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004D7 RID: 1239
	public static class OtherExtensions
	{
		// Token: 0x06000E52 RID: 3666 RVA: 0x0003DC2D File Offset: 0x0003BE2D
		public static string ToShortString(this Resolution r)
		{
			return string.Format("{0} x {1}", r.width, r.height);
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0003DC54 File Offset: 0x0003BE54
		public static int ProbabilisticRound(this float f)
		{
			int num = (int)f;
			float num2 = f % 1f;
			if (global::UnityEngine.Random.value < num2)
			{
				num++;
			}
			return num;
		}
	}
}
