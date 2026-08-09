using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000CC RID: 204
	public class RequestKitchenUpdates : FranchiseSystem
	{
		// Token: 0x0600022F RID: 559 RVA: 0x0000E065 File Offset: 0x0000C265
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SDishPedestal>();
			base.RequireSingletonForUpdate<RebuildKitchen.SCurrentKitchen>();
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000E07C File Offset: 0x0000C27C
		protected override void OnUpdate()
		{
			int dish = this._SingletonEntityQuery_SCurrentKitchen_6.GetSingleton<RebuildKitchen.SCurrentKitchen>().Dish;
			bool flag = base.HasSingleton<SFranchiseSelector>() && base.GetOrDefault<SFranchiseSelector>().SelectedFranchise != default(Entity) && base.HasSingleton<SFixedDishPedestal>();
			bool flag2 = flag && base.Has<CHideView>(this._SingletonEntityQuery_SFixedDishPedestal_7.GetSingletonEntity());
			CDishChoice cdishChoice;
			bool flag3 = base.GetComponentOfHeld<CDishChoice>(this._SingletonEntityQuery_SFixedDishPedestal_7.GetSingletonEntity(), out cdishChoice) && cdishChoice.Dish != 0;
			if (!flag3)
			{
				CDishChoice cdishChoice2;
				flag3 = base.GetComponentOfHeld<CDishChoice>(this._SingletonEntityQuery_SDishPedestal_8.GetSingletonEntity(), out cdishChoice2);
				cdishChoice = cdishChoice2;
			}
			if (flag && (!flag2 || !flag3))
			{
				CDishChoice cdishChoice3;
				base.GetComponentOfHeld<CDishChoice>(this._SingletonEntityQuery_SFixedDishPedestal_7.GetSingletonEntity(), out cdishChoice3);
				if (cdishChoice3.Dish != dish)
				{
					base.EntityManager.AddComponentData<RebuildKitchen.CRebuildKitchen>(base.EntityManager.CreateEntity(), new RebuildKitchen.CRebuildKitchen
					{
						Dish = cdishChoice3.Dish
					});
				}
				return;
			}
			int num = cdishChoice.Dish;
			if (num == 0)
			{
				num = AssetReference.DishSteak;
			}
			if (num != dish)
			{
				base.EntityManager.AddComponentData<RebuildKitchen.CRebuildKitchen>(base.EntityManager.CreateEntity(), new RebuildKitchen.CRebuildKitchen
				{
					Dish = num
				});
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000E288 File Offset: 0x0000C488
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCurrentKitchen_6 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<RebuildKitchen.SCurrentKitchen>() });
			this._SingletonEntityQuery_SFixedDishPedestal_7 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SFixedDishPedestal>() });
			this._SingletonEntityQuery_SDishPedestal_8 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDishPedestal>() });
		}

		// Token: 0x04000209 RID: 521
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCurrentKitchen_6;

		// Token: 0x0400020A RID: 522
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SFixedDishPedestal_7;

		// Token: 0x0400020B RID: 523
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDishPedestal_8;
	}
}
