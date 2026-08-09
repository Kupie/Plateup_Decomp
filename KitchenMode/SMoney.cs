using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200067C RID: 1660
	public struct SMoney : IComponentData
	{
		// Token: 0x060012F9 RID: 4857 RVA: 0x00051CA9 File Offset: 0x0004FEA9
		public static implicit operator int(SMoney m)
		{
			return m.Amount;
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x00051CB4 File Offset: 0x0004FEB4
		public static implicit operator SMoney(int m)
		{
			return new SMoney
			{
				Amount = m
			};
		}

		// Token: 0x040012B6 RID: 4790
		public int Amount;
	}
}
