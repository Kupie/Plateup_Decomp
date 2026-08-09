using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000FE RID: 254
	public static class PostHelpers
	{
		// Token: 0x06000362 RID: 866 RVA: 0x0000ECE0 File Offset: 0x0000CEE0
		public static Entity CreateBlueprintLetter(EntityContext ctx, CPosition position, CLetterBlueprint letter)
		{
			Entity entity = ctx.CreateEntity();
			ctx.Set<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = letter.BlueprintID
			});
			ctx.Set<CPosition>(entity, new CPosition(position));
			ctx.Set<CApplianceBlueprint>(entity, new CApplianceBlueprint
			{
				Appliance = letter.ApplianceID
			});
			ctx.Set<CForSale>(entity, new CForSale
			{
				Price = letter.Price
			});
			ctx.Set<CShopEntity>(entity, default(CShopEntity));
			return entity;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000ED78 File Offset: 0x0000CF78
		public static Entity OpenBlueprintLetter(EntityContext ctx, Entity letter_ent)
		{
			CLetterBlueprint cletterBlueprint;
			if (!ctx.Require<CLetterBlueprint>(letter_ent, out cletterBlueprint))
			{
				return default(Entity);
			}
			CPosition cposition;
			if (!ctx.Require<CPosition>(letter_ent, out cposition))
			{
				return default(Entity);
			}
			return PostHelpers.CreateBlueprintLetter(ctx, cposition, cletterBlueprint);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000EDBC File Offset: 0x0000CFBC
		public static Entity CreateOpenedLetter(EntityContext ctx, Vector3 position, int appliance_id, float price_multiplier = 1f, int force_price = -1)
		{
			int num = 0;
			Appliance appliance;
			if (force_price >= 0)
			{
				num = force_price;
			}
			else if (GameData.Main.TryGet<Appliance>(appliance_id, out appliance, true))
			{
				num = appliance.PurchaseCost;
			}
			return PostHelpers.CreateBlueprintLetter(ctx, position, new CLetterBlueprint
			{
				BlueprintID = AssetReference.Blueprint,
				ApplianceID = appliance_id,
				Price = Mathf.CeilToInt((float)num * price_multiplier)
			});
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000EE28 File Offset: 0x0000D028
		public static Entity CreateBlueprintLetter(EntityManager em, Vector3 position, int appliance_id, float price_multiplier = 1f, int force_price = -1, bool use_red = false)
		{
			Entity entity = em.CreateEntity();
			em.AddComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = (use_red ? (-707206359) : 1553046198)
			});
			em.AddComponentData<CPosition>(entity, new CPosition(position));
			em.AddComponentData<CLetter>(entity, default(CLetter));
			int num = 0;
			Appliance appliance;
			if (force_price >= 0)
			{
				num = force_price;
			}
			else if (GameData.Main.TryGet<Appliance>(appliance_id, out appliance, true))
			{
				num = appliance.PurchaseCost;
			}
			em.AddComponentData<CLetterBlueprint>(entity, new CLetterBlueprint
			{
				BlueprintID = AssetReference.Blueprint,
				ApplianceID = appliance_id,
				Price = Mathf.CeilToInt((float)num * price_multiplier)
			});
			em.AddComponentData<CShopEntity>(entity, default(CShopEntity));
			return entity;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000EEF8 File Offset: 0x0000D0F8
		public static Entity CreateApplianceParcel(EntityManager em, Vector3 position, int appliance_id)
		{
			Entity entity = em.CreateEntity();
			em.AddComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = -1936421857
			});
			em.AddComponentData<CPosition>(entity, new CPosition(position));
			em.AddComponentData<CLetter>(entity, default(CLetter));
			em.AddComponentData<CPreventStartDayPost>(entity, default(CPreventStartDayPost));
			em.AddComponentData<CLetterAppliance>(entity, new CLetterAppliance
			{
				ApplianceID = appliance_id
			});
			return entity;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000EF7C File Offset: 0x0000D17C
		public static Entity CreateIngredientParcel(EntityContext ctx, Vector3 position, int ingredient_id)
		{
			Entity entity = ctx.CreateEntity();
			ctx.Set<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = -1936421857
			});
			ctx.Set<CPosition>(entity, new CPosition(position));
			ctx.Set<CLetter>(entity, default(CLetter));
			ctx.Set<CPreventStartDayPost>(entity, default(CPreventStartDayPost));
			ctx.Set<CLetterIngredient>(entity, new CLetterIngredient
			{
				IngredientID = ingredient_id
			});
			return entity;
		}
	}
}
