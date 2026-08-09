using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001CE RID: 462
	public static class EffectExtensions
	{
		// Token: 0x060005AF RID: 1455 RVA: 0x0001C020 File Offset: 0x0001A220
		public static void Apply(this StartBonusEffect effect, EntityContext ctx)
		{
			if (effect.Appliance != null)
			{
				Entity entity = ctx.CreateEntity();
				ctx.Set<CGrantsExtraBlueprint>(entity, new CGrantsExtraBlueprint
				{
					ID = effect.Appliance.ID,
					IsFree = true
				});
				ctx.Add<CDestroyAfterUsage>(entity);
			}
			if (effect.Money != 0)
			{
				SMoney smoney = ctx.Get<SMoney>();
				smoney.Amount += effect.Money;
				ctx.Set<SMoney>(smoney);
			}
		}
	}
}
