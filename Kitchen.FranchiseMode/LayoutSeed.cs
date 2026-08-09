using System;
using System.Linq;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000088 RID: 136
	public class LayoutSeed
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00009BAD File Offset: 0x00007DAD
		public Seed FixedSeed { get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00009BB5 File Offset: 0x00007DB5
		public int LayoutID { get; }

		// Token: 0x06000190 RID: 400 RVA: 0x00009BBD File Offset: 0x00007DBD
		public LayoutSeed(Seed seed)
		{
			this.FixedSeed = seed;
			this.LayoutID = this.LayoutIDFromSeed();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00009BD8 File Offset: 0x00007DD8
		public LayoutSeed(int source, int[] valid_layout_ids = null)
		{
			bool flag = valid_layout_ids != null && valid_layout_ids.Length != 0;
			if (!flag || valid_layout_ids.Intersect(AssetReference.FixedRunLayout).Any<int>())
			{
				for (int i = 0; i < 1000; i++)
				{
					this.FixedSeed = Seed.Generate(source + i * 1000 * 10);
					this.LayoutID = this.LayoutIDFromSeed();
					if (!flag || Array.IndexOf<int>(valid_layout_ids, this.LayoutID) > -1)
					{
						return;
					}
				}
				Debug.LogWarning("failed to generate layout seed in a reasonable number of attempts");
			}
			this.FixedSeed = Seed.Generate(source);
			using (FixedSeedContext fixedSeedContext = new FixedSeedContext(this.FixedSeed, 883498))
			{
				using (fixedSeedContext.UseSubcontext(0))
				{
					this.LayoutID = (flag ? valid_layout_ids.Random<int>() : AssetReference.FixedRunLayout.Random<int>());
				}
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00009CD8 File Offset: 0x00007ED8
		public Entity GenerateMap(EntityManager em, int setting_id)
		{
			RestaurantSetting restaurantSetting = GameData.Main.Get<RestaurantSetting>(setting_id);
			int num = ((this.LayoutID == 0) ? this.LayoutIDFromSeed() : this.LayoutID);
			bool flag = num == this.LayoutIDFromSeed();
			if (flag && restaurantSetting.ForceLayout != null)
			{
				num = restaurantSetting.ForceLayout.ID;
			}
			LayoutProfile layoutProfile = GameData.Main.Get<LayoutProfile>(num);
			Entity entity2;
			using (FixedSeedContext fixedSeedContext = new FixedSeedContext(this.FixedSeed, 98234234))
			{
				using (fixedSeedContext.UseSubcontext(0))
				{
					int num2 = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue);
					Entity entity = CreateLayoutHelper.ConstructLayout(em, layoutProfile, restaurantSetting, num2);
					entity2 = LayoutSeed.CreateMapItem(em, entity, restaurantSetting, this.FixedSeed, flag);
				}
			}
			return entity2;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00009DC4 File Offset: 0x00007FC4
		private static Entity CreateMapItem(EntityManager em, Entity layout, RestaurantSetting setting, Seed seed, bool show_seed)
		{
			Entity entity = em.CreateEntity(new ComponentType[]
			{
				typeof(CCreateItem),
				typeof(CHeldBy),
				typeof(CHome)
			});
			em.SetComponentData<CCreateItem>(entity, new CCreateItem
			{
				ID = AssetReference.MapItem
			});
			em.AddComponentData<CItemLayoutMap>(entity, new CItemLayoutMap
			{
				Layout = layout
			});
			em.AddComponentData<CSetting>(entity, new CSetting
			{
				RestaurantSetting = setting.ID,
				FixedSeed = seed
			});
			if (show_seed)
			{
				em.AddComponent<CShowSeed>(entity);
			}
			return entity;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00009E90 File Offset: 0x00008090
		private int LayoutIDFromSeed()
		{
			int num;
			using (FixedSeedContext fixedSeedContext = new FixedSeedContext(this.FixedSeed, 5078598))
			{
				using (fixedSeedContext.UseSubcontext(0))
				{
					num = AssetReference.FixedRunLayout.Random<int>();
				}
			}
			return num;
		}

		// Token: 0x04000158 RID: 344
		private const int MaxSeedGenerationAttempts = 1000;
	}
}
