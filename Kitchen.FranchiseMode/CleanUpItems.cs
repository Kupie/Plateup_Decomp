using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000F1 RID: 241
	public class CleanUpItems : FranchiseCleanupSystem
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x000106CC File Offset: 0x0000E8CC
		protected override void OnUpdate()
		{
			EntityQuery entityQuery = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CUpgrade),
				typeof(CItem),
				typeof(CHeldBy)
			});
			base.EntityManager.RemoveComponent<CItem>(entityQuery);
			base.EntityManager.RemoveComponent<CHeldBy>(entityQuery);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0001074E File Offset: 0x0000E94E
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
