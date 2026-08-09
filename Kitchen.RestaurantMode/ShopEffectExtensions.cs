using System;
using Kitchen.ShopBuilder;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001D2 RID: 466
	public static class ShopEffectExtensions
	{
		// Token: 0x060005B0 RID: 1456 RVA: 0x0001C0A0 File Offset: 0x0001A2A0
		public static void Apply(this ShopEffect effect, EntityContext ctx)
		{
			if (effect.AddStaple != null)
			{
				ShopEffectExtensions.AddStaple(effect, ctx);
			}
			if (effect.BlueprintDeskAddition > 0)
			{
				ShopEffectExtensions.BlueprintDeskAddition(effect, ctx);
			}
			if (effect.ExtraShopBlueprints != 0)
			{
				ShopEffectExtensions.ExtraShopBlueprints(effect, ctx);
			}
			if (effect.ShopCostDecrease != 0f)
			{
				ShopEffectExtensions.ShopCostDecrease(effect, ctx);
			}
			if (effect.RandomiseShopPrices)
			{
				ShopEffectExtensions.RandomiseShopPrices(effect, ctx);
			}
			if (effect.ExtraStartingBlueprints > 0)
			{
				ShopEffectExtensions.ExtraStartingBlueprints(effect, ctx);
			}
			if (effect.UpgradedShopChance > 0f)
			{
				ShopEffectExtensions.UpgradedShopChance(effect, ctx);
			}
			if (effect.BlueprintRefreshChance > 0f)
			{
				ShopEffectExtensions.BlueprintRefreshChance(effect, ctx);
			}
			if (effect.BlueprintRebuyableChance > 0f)
			{
				ShopEffectExtensions.BlueprintRebuyableChance(effect, ctx);
			}
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001C150 File Offset: 0x0001A350
		private static void AddStaple(ShopEffect effect, EntityContext ctx)
		{
			ctx.Set<CShopStaple>(ctx.CreateEntity(), new CShopStaple
			{
				Appliance = effect.AddStaple.ID
			});
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001C188 File Offset: 0x0001A388
		private static void BlueprintDeskAddition(ShopEffect effect, EntityContext ctx)
		{
			for (int i = 0; i < effect.BlueprintDeskAddition; i++)
			{
				ctx.Add<CBlueprintGrantDuplicator>(ctx.CreateEntity());
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001C1B4 File Offset: 0x0001A3B4
		private static void ExtraStartingBlueprints(ShopEffect effect, EntityContext ctx)
		{
			for (int i = 0; i < effect.ExtraStartingBlueprints; i++)
			{
				Entity entity = ctx.CreateEntity();
				ctx.Set<CNewShop>(entity, new CNewShop
				{
					Tags = (ShoppingTags.Technology | ShoppingTags.FrontOfHouse | ShoppingTags.Plumbing | ShoppingTags.Cooking | ShoppingTags.Automation | ShoppingTags.Misc | ShoppingTags.Office),
					IsFree = true
				});
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001C200 File Offset: 0x0001A400
		private static void ExtraShopBlueprints(ShopEffect effect, EntityContext ctx)
		{
			ctx.Set<CRemovesShopBlueprint>(ctx.CreateEntity(), new CRemovesShopBlueprint
			{
				Count = -effect.ExtraShopBlueprints
			});
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001C234 File Offset: 0x0001A434
		private static void UpgradedShopChance(ShopEffect effect, EntityContext ctx)
		{
			ctx.Set<CUpgradedShopChance>(ctx.CreateEntity(), new CUpgradedShopChance
			{
				Chance = effect.UpgradedShopChance
			});
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001C268 File Offset: 0x0001A468
		private static void ShopCostDecrease(ShopEffect effect, EntityContext ctx)
		{
			ctx.Set<CGrantsShopDiscount>(ctx.CreateEntity(), new CGrantsShopDiscount
			{
				Amount = effect.ShopCostDecrease
			});
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001C299 File Offset: 0x0001A499
		private static void RandomiseShopPrices(ShopEffect effect, EntityContext ctx)
		{
			ctx.Add<CRandomiseShopPrices>(ctx.CreateEntity());
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001C2AC File Offset: 0x0001A4AC
		private static void BlueprintRefreshChance(ShopEffect effect, EntityContext ctx)
		{
			ctx.Set<CBlueprintRefreshChance>(ctx.CreateEntity(), new CBlueprintRefreshChance
			{
				Chance = effect.BlueprintRefreshChance
			});
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001C2E0 File Offset: 0x0001A4E0
		private static void BlueprintRebuyableChance(ShopEffect effect, EntityContext ctx)
		{
			ctx.Set<CBlueprintRebuyableChance>(ctx.CreateEntity(), new CBlueprintRebuyableChance
			{
				Chance = effect.BlueprintRebuyableChance
			});
		}
	}
}
