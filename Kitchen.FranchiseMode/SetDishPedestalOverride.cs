using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000E2 RID: 226
	public class SetDishPedestalOverride : FranchiseSystem
	{
		// Token: 0x06000274 RID: 628 RVA: 0x0000F4BC File Offset: 0x0000D6BC
		protected override void OnUpdate()
		{
			EntityContext entityContext = new EntityContext(base.EntityManager);
			base.Set<SPrimaryDish>(default(SPrimaryDish));
			if (!entityContext.Has<SDishPedestal>())
			{
				return;
			}
			if (!entityContext.Has<SFixedDishPedestal>())
			{
				return;
			}
			if (!entityContext.Has<SLayoutPedestal>())
			{
				return;
			}
			Entity entity = entityContext.GetEntity<SFixedDishPedestal>();
			Entity entity2 = entityContext.GetEntity<SDishPedestal>();
			Entity entity3 = entityContext.GetEntity<SLayoutPedestal>();
			CItemHolder citemHolder;
			if (!entityContext.Require<CItemHolder>(entity3, out citemHolder))
			{
				return;
			}
			CItemHolder citemHolder2;
			if (!entityContext.Require<CItemHolder>(entity2, out citemHolder2))
			{
				return;
			}
			SFranchiseSelector orCreate = base.GetOrCreate<SFranchiseSelector>();
			Entity selectedFranchise = orCreate.SelectedFranchise;
			CSpeedrun cspeedrun;
			bool flag = base.Require<CSpeedrun>(citemHolder.HeldItem, out cspeedrun);
			CSettingDish csettingDish;
			bool flag2 = base.Require<CSettingDish>(citemHolder.HeldItem, out csettingDish);
			CFranchiseItem cfranchiseItem;
			bool flag3 = base.Require<CFranchiseItem>(selectedFranchise, out cfranchiseItem);
			bool flag4 = (flag3 && !orCreate.RequiresAdditionalBase) || flag || flag2;
			int num = 0;
			if (flag3)
			{
				for (int i = cfranchiseItem.Cards.Count - 1; i >= 0; i--)
				{
					int num2 = cfranchiseItem.Cards[i];
					Unlock unlock;
					if (GameData.Main.TryGet<Unlock>(num2, out unlock, false))
					{
						Dish dish = unlock as Dish;
						if (dish != null && dish.Type == DishType.Base)
						{
							num = dish.ID;
							break;
						}
					}
				}
				if (!orCreate.RequiresAdditionalBase && flag2 && num == csettingDish.DishID)
				{
					flag2 = false;
				}
			}
			entityContext.Ensure<CHideView>(entity2, flag4);
			entityContext.Ensure<CPreventItemTransfer>(entity2, flag4);
			entityContext.Ensure<CHideView>(entity, !flag4);
			if ((flag || flag2) && flag3 && orCreate.SelectedFranchise != Entity.Null)
			{
				orCreate.SelectedFranchise = Entity.Null;
				orCreate.SelectedIndex = 0;
				entityContext.Ensure<SFranchiseSelector>(orCreate, true);
			}
			int num3 = 0;
			FixedDishReason fixedDishReason = FixedDishReason.None;
			if (flag)
			{
				num3 = cspeedrun.DishID;
				fixedDishReason = FixedDishReason.Speedrun;
			}
			else if (flag2)
			{
				num3 = csettingDish.DishID;
				fixedDishReason = FixedDishReason.Setting;
			}
			else if (num != 0 && !orCreate.RequiresAdditionalBase)
			{
				num3 = num;
				fixedDishReason = FixedDishReason.Franchise;
			}
			CItemHolder citemHolder3 = entityContext.Get<CItemHolder>(entity);
			CDishChoice cdishChoice;
			if (flag3)
			{
				base.Set<SPrimaryDish>(new SPrimaryDish
				{
					Dish = num
				});
			}
			else if (num3 != 0)
			{
				base.Set<SPrimaryDish>(new SPrimaryDish
				{
					Dish = num3
				});
			}
			else if (base.Require<CDishChoice>(citemHolder2, out cdishChoice))
			{
				base.Set<SPrimaryDish>(new SPrimaryDish
				{
					Dish = cdishChoice.Dish
				});
			}
			if (citemHolder3.HeldItem != Entity.Null)
			{
				if (base.GetComponent<CDishChoice>(citemHolder3.HeldItem).Dish == num3)
				{
					return;
				}
				entityContext.Destroy(citemHolder3.HeldItem);
				if (citemHolder2.HeldItem != Entity.Null)
				{
					HolderHelpers.GoHome(base.EntityManager, citemHolder2.HeldItem);
				}
			}
			Entity entity4 = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateItem),
				typeof(RebuildKitchen.CNonKitchen),
				typeof(CHeldBy)
			});
			entityContext.Set<CCreateItem>(entity4, AssetReference.DishPaper);
			entityContext.Set<CHeldBy>(entity4, entity);
			entityContext.Set<CItemHolder>(entity, entity4);
			entityContext.Set<CDishChoice>(entity4, new CDishChoice
			{
				Dish = num3,
				Reason = fixedDishReason
			});
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
