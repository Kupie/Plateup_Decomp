using System;

namespace KitchenData
{
	// Token: 0x020000E1 RID: 225
	public static class DishCustomerChangeExtensions
	{
		// Token: 0x06000251 RID: 593 RVA: 0x0000A518 File Offset: 0x00008718
		public static int Value(this DishCustomerChange dcc)
		{
			int num;
			switch (dcc)
			{
			case DishCustomerChange.None:
				num = 0;
				break;
			case DishCustomerChange.SmallIncrease:
				num = -1;
				break;
			case DishCustomerChange.LargeIncrease:
				num = -2;
				break;
			case DishCustomerChange.SmallDecrease:
				num = 1;
				break;
			case DishCustomerChange.LargeDecrease:
				num = 2;
				break;
			case DishCustomerChange.FranchiseTier:
				num = -2;
				break;
			default:
				num = 0;
				break;
			}
			return num;
		}
	}
}
