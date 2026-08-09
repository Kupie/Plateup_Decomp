using System;
using Kitchen.ShopBuilder;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001FD RID: 509
	[UpdateInGroup(typeof(EndOfDayProgressionGroup), OrderFirst = true)]
	public class CreateShopRequests : GameSystemBase
	{
		// Token: 0x06000612 RID: 1554 RVA: 0x0001DE78 File Offset: 0x0001C078
		protected override void Initialise()
		{
			base.Initialise();
			this.ShopRemover = base.GetEntityQuery(new ComponentType[] { typeof(CRemovesShopBlueprint) });
			this.ShopOptions = base.GetEntityQuery(new ComponentType[] { typeof(CShopBuilderOption) });
			this.FirstDayShops = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CGrantsFirstDayShop) }).None(new ComponentType[] { typeof(CGrantsFirstDayShop.IsGranted) }) });
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001DF3C File Offset: 0x0001C13C
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SIsRestartedDay>())
			{
				return;
			}
			if (!base.Has<SIsNightFirstUpdate>())
			{
				if (this.FirstDayShops.IsEmpty)
				{
					return;
				}
				Entity entity = this.FirstDayShops.First();
				base.Set<CGrantsFirstDayShop.IsGranted>(entity);
			}
			int day = this._SingletonEntityQuery_SDay_52.GetSingleton<SDay>().Day;
			if (day > 0 && day % 5 == 0)
			{
				int num = 0;
				using (NativeArray<CRemovesShopBlueprint> nativeArray = this.ShopRemover.ToComponentDataArray<CRemovesShopBlueprint>(Allocator.Temp))
				{
					foreach (CRemovesShopBlueprint cremovesShopBlueprint in nativeArray)
					{
						if (cremovesShopBlueprint.Count < 0)
						{
							num += cremovesShopBlueprint.Count;
						}
					}
					for (int i = 0; i < 8 - num; i++)
					{
						this.AddShop(ShoppingTags.Decoration);
					}
					for (int j = 0; j < 2; j++)
					{
						this.AddShop(ShoppingTags.SpecialEvent);
					}
					for (int k = 0; k < 6; k++)
					{
						this.AddDecorShop();
					}
					return;
				}
			}
			int num2 = 0;
			using (NativeArray<CRemovesShopBlueprint> nativeArray2 = this.ShopRemover.ToComponentDataArray<CRemovesShopBlueprint>(Allocator.Temp))
			{
				foreach (CRemovesShopBlueprint cremovesShopBlueprint2 in nativeArray2)
				{
					num2 += cremovesShopBlueprint2.Count;
				}
				ShoppingTags defaultShoppingTag = ShoppingTagsExtensions.DefaultShoppingTag;
				using (NativeArray<CShopBuilderOption> nativeArray3 = this.ShopOptions.ToComponentDataArray<CShopBuilderOption>(Allocator.Temp))
				{
					int num3 = 0;
					foreach (CShopBuilderOption cshopBuilderOption in nativeArray3)
					{
						if (cshopBuilderOption.TakesStapleSlot)
						{
							num3++;
						}
					}
					int num4 = Math.Max(1, DifficultyHelpers.TotalShopCount(day) - num2);
					int num5 = Math.Max(0, Math.Min(DifficultyHelpers.StapleCount(day), num4));
					if (num5 > num3)
					{
						num5 = num3;
					}
					int num6 = Math.Max(0, num4 - num5);
					for (int l = 0; l < num5; l++)
					{
						this.AddShop(ShoppingTags.Basic);
					}
					for (int m = 0; m < num6; m++)
					{
						this.AddShop(defaultShoppingTag);
					}
				}
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0001E39C File Offset: 0x0001C59C
		private void AddShop(ShoppingTags tags)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CNewShop) });
			base.EntityManager.AddComponentData<CNewShop>(entity, new CNewShop
			{
				Tags = tags
			});
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0001E3F8 File Offset: 0x0001C5F8
		private void AddDecorShop()
		{
			base.EntityManager.CreateEntity(new ComponentType[] { typeof(CNewDecorShop) });
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001E430 File Offset: 0x0001C630
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SDay_52 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
		}

		// Token: 0x040004B0 RID: 1200
		private EntityQuery ShopRemover;

		// Token: 0x040004B1 RID: 1201
		private EntityQuery ShopOptions;

		// Token: 0x040004B2 RID: 1202
		private EntityQuery FirstDayShops;

		// Token: 0x040004B3 RID: 1203
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_52;

		// Token: 0x020001FE RID: 510
		[Obsolete]
		public struct SGrantedFirstDayShop : IComponentData
		{
		}
	}
}
