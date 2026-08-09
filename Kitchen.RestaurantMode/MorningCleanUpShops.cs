using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001F8 RID: 504
	[UpdateInGroup(typeof(DestructionGroup))]
	public class MorningCleanUpShops : DaySystem
	{
		// Token: 0x06000609 RID: 1545 RVA: 0x0001DD1C File Offset: 0x0001BF1C
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(base.GetEntityQuery(new ComponentType[] { typeof(CShopEntity) }));
			base.EntityManager.DestroyEntity(base.GetEntityQuery(new ComponentType[] { typeof(CForSale) }));
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00007FC9 File Offset: 0x000061C9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
