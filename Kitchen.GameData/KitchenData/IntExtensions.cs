using System;

namespace KitchenData
{
	// Token: 0x020000FD RID: 253
	public static class IntExtensions
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x0000B5BE File Offset: 0x000097BE
		public static bool GetBit(this int b, int pos)
		{
			return (b & (1 << pos)) != 0;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000B5CB File Offset: 0x000097CB
		public static int SetBit(this int b, int pos)
		{
			return b | (1 << pos);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000B5D8 File Offset: 0x000097D8
		public static int CountBits(this int b)
		{
			int num = 0;
			while (b > 0)
			{
				b &= b - 1;
				num++;
			}
			return num;
		}
	}
}
