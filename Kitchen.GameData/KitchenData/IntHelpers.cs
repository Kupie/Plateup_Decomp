using System;

namespace KitchenData
{
	// Token: 0x020000FE RID: 254
	public static class IntHelpers
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x0000B5FC File Offset: 0x000097FC
		public static int Band(float input, float[] bands)
		{
			for (int i = 0; i < bands.Length; i++)
			{
				if (input <= bands[i])
				{
					return i;
				}
			}
			return bands.Length;
		}
	}
}
