using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004F5 RID: 1269
	public struct CWantsDrink : IComponentData
	{
		// Token: 0x06000E65 RID: 3685 RVA: 0x0003DF8A File Offset: 0x0003C18A
		public static implicit operator DrinkData(CWantsDrink d)
		{
			return d.Drink;
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0003DF94 File Offset: 0x0003C194
		public static implicit operator CWantsDrink(DrinkData d)
		{
			return new CWantsDrink
			{
				Drink = d
			};
		}

		// Token: 0x04000DD0 RID: 3536
		public DrinkData Drink;

		// Token: 0x04000DD1 RID: 3537
		public float TimeToNextDrink;
	}
}
