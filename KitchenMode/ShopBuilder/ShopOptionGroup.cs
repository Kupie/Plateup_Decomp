using System;
using Unity.Entities;

namespace Kitchen.ShopBuilder
{
	// Token: 0x020006E3 RID: 1763
	[UpdateInGroup(typeof(EndOfDayProgressionGroup), OrderFirst = true)]
	public class ShopOptionGroup : ComponentSystemGroup
	{
		// Token: 0x060013C4 RID: 5060 RVA: 0x00030BBC File Offset: 0x0002EDBC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
