using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004F3 RID: 1267
	public struct CDrink : IComponentData
	{
		// Token: 0x06000E63 RID: 3683 RVA: 0x0003DF62 File Offset: 0x0003C162
		public static implicit operator DrinkData(CDrink d)
		{
			return d.Data;
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0003DF6C File Offset: 0x0003C16C
		public static implicit operator CDrink(DrinkData d)
		{
			return new CDrink
			{
				Data = d
			};
		}

		// Token: 0x04000DCD RID: 3533
		public DrinkData Data;
	}
}
