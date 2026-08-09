using System;

namespace Kitchen
{
	// Token: 0x020004E4 RID: 1252
	public static class MathsHelpers
	{
		// Token: 0x06000E83 RID: 3715 RVA: 0x0003E520 File Offset: 0x0003C720
		public static int Wrap(int current, int min, int max)
		{
			if (current < min)
			{
				return max;
			}
			if (current <= max)
			{
				return current;
			}
			return min;
		}
	}
}
