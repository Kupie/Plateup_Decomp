using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000682 RID: 1666
	[InternalBufferCapacity(4)]
	public struct CDecorationScore : IBufferElementData
	{
		// Token: 0x06001300 RID: 4864 RVA: 0x00051D7A File Offset: 0x0004FF7A
		public static implicit operator DecorationType(CDecorationScore s)
		{
			return s.Theme;
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x00051D82 File Offset: 0x0004FF82
		public static implicit operator int(CDecorationScore s)
		{
			return s.Value;
		}

		// Token: 0x040012BC RID: 4796
		public DecorationType Theme;

		// Token: 0x040012BD RID: 4797
		public int Value;
	}
}
