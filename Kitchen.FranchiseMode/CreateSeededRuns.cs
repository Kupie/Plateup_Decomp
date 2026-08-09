using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using KitchenData;
using Platforms;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000B5 RID: 181
	public class CreateSeededRuns : FranchiseFirstFrameSystem
	{
		// Token: 0x060001EF RID: 495 RVA: 0x0000CBAC File Offset: 0x0000ADAC
		protected override void OnUpdate()
		{
			Season season = Seasons.GetSeason();
			SPlayerLevel splayerLevel;
			if (season == Season.Normal && (!base.Require<SPlayerLevel>(out splayerLevel) || splayerLevel.Level < 2))
			{
				return;
			}
			Vector3 vector = LobbyPositionAnchors.Office + new Vector3(-3f, 0f, -5f);
			Entity entity = base.Create(AssetReference.LayoutPedestal, vector + new Vector3(2.5f, 0f, 0f), Vector3.forward);
			Entity entity2 = base.Create(AssetReference.LayoutPedestal, vector + new Vector3(3.5f, 0f, 0f), Vector3.forward);
			base.Create(AssetReference.FixedRunVisual, vector + new Vector3(3f, 0f, 0f), Vector3.forward);
			bool flag = false;
			LayoutSeed layoutSeed = this.DetermineFixedDailyRunSeed(null);
			LayoutSeed layoutSeed2 = this.DetermineFixedWeeklyRunSeed(null);
			if (season != Season.Normal)
			{
				using (new FixedSeedContext(layoutSeed.FixedSeed, 1285380))
				{
					flag |= this.CreateSeasonalOverride(season, entity, new Func<int[], LayoutSeed>(this.DetermineFixedWeeklyRunSeed));
				}
				using (new FixedSeedContext(layoutSeed2.FixedSeed, 1285382))
				{
					flag |= this.CreateSeasonalOverride(season, entity2, new Func<int[], LayoutSeed>(this.DetermineFixedWeeklyRunSeed));
				}
			}
			if (!flag)
			{
				int num;
				using (new FixedSeedContext(layoutSeed2.FixedSeed, 1238979))
				{
					num = AssetReference.FixedRunSetting.Random<int>();
				}
				RestaurantSetting restaurantSetting;
				if (GameData.Main.TryGet<RestaurantSetting>(num, out restaurantSetting, false))
				{
					this.CreateSeededRun(layoutSeed, entity, restaurantSetting);
					this.CreateSeededRun(layoutSeed2, entity2, restaurantSetting);
				}
			}
			if (!PlatformSettings.IsDemoMode)
			{
				Entity entity3 = base.Create(AssetReference.SeededRunIndicator, vector + new Vector3(1f, 0f, 5f), Vector3.forward);
				base.EntityManager.AddComponent<CSeededRunInfo>(entity3);
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000CDD0 File Offset: 0x0000AFD0
		private bool CreateSeasonalOverride(Season season, Entity pedestal_day, Func<int[], LayoutSeed> determine)
		{
			bool flag = false;
			foreach (RestaurantSetting restaurantSetting in GameData.Main.Get<RestaurantSetting>().ToList<RestaurantSetting>().Shuffle<RestaurantSetting>())
			{
				if (restaurantSetting.FixedRunSeason == season)
				{
					List<int> list = new List<int>();
					if (restaurantSetting.ForceLayout != null)
					{
						list.Add(restaurantSetting.ForceLayout.ID);
					}
					else
					{
						foreach (LayoutProfile layoutProfile in GameData.Main.Get<LayoutProfile>().ToList<LayoutProfile>().Shuffle<LayoutProfile>())
						{
							if (layoutProfile.FixedRunSeason == season)
							{
								list.Add(layoutProfile.ID);
								flag = true;
							}
						}
					}
					if (list.Count > 0)
					{
						flag = true;
						LayoutSeed layoutSeed = determine(list.ToArray());
						this.CreateSeededRun(layoutSeed, pedestal_day, restaurantSetting);
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
		private void CreateSeededRun(LayoutSeed ls, Entity pedestal, RestaurantSetting setting)
		{
			Entity entity = ls.GenerateMap(base.EntityManager, setting.ID);
			base.EntityManager.AddComponentData<CItemHolder>(pedestal, entity);
			base.EntityManager.SetComponentData<CHeldBy>(entity, pedestal);
			base.EntityManager.AddComponentData<CHome>(entity, pedestal);
			if (setting.FixedDish != null)
			{
				base.EntityManager.AddComponentData<CSettingDish>(entity, new CSettingDish
				{
					DishID = setting.FixedDish.ID
				});
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000CF8C File Offset: 0x0000B18C
		private LayoutSeed DetermineFixedWeeklyRunSeed(int[] valid_layout_ids = null)
		{
			GregorianCalendar gregorianCalendar = new GregorianCalendar();
			int weekOfYear = gregorianCalendar.GetWeekOfYear(DateTime.UtcNow, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
			return new LayoutSeed(gregorianCalendar.GetYear(DateTime.UtcNow) * 100 + weekOfYear, valid_layout_ids);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000CFC4 File Offset: 0x0000B1C4
		private LayoutSeed DetermineFixedDailyRunSeed(int[] valid_layout_ids = null)
		{
			GregorianCalendar gregorianCalendar = new GregorianCalendar();
			int dayOfYear = gregorianCalendar.GetDayOfYear(DateTime.UtcNow);
			return new LayoutSeed(gregorianCalendar.GetYear(DateTime.UtcNow) * 1000 + dayOfYear, valid_layout_ids);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
