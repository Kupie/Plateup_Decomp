using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004F6 RID: 1270
	public struct CDrinkProvider : IComponentData
	{
		// Token: 0x06000E67 RID: 3687 RVA: 0x0003DFB2 File Offset: 0x0003C1B2
		public static implicit operator DrinkData(CDrinkProvider d)
		{
			return d.Drink;
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0003DFBC File Offset: 0x0003C1BC
		public static implicit operator CDrinkProvider(DrinkData d)
		{
			return new CDrinkProvider
			{
				Drink = d
			};
		}

		// Token: 0x04000DD2 RID: 3538
		public DrinkData Drink;

		// Token: 0x04000DD3 RID: 3539
		public bool IsVisible;
	}
}
