using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000539 RID: 1337
	public abstract class GameSystemBase : GenericSystemBase
	{
		// Token: 0x06000F40 RID: 3904 RVA: 0x000410E4 File Offset: 0x0003F2E4
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SGameplayMarker>();
			this.DefaultArchetype = base.EntityManager.CreateArchetype(Array.Empty<ComponentType>());
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00041118 File Offset: 0x0003F318
		public void UnlockIngredient(int menu_item, int ingredient)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CAvailableIngredient) });
			base.EntityManager.SetComponentData<CAvailableIngredient>(entity, new CAvailableIngredient(menu_item, ingredient));
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00041168 File Offset: 0x0003F368
		public void AddPossibleExtra(int menu_item, int ingredient)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CPossibleExtra) });
			base.EntityManager.SetComponentData<CPossibleExtra>(entity, new CPossibleExtra(menu_item, ingredient));
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x000411B6 File Offset: 0x0003F3B6
		public void UnlockIngredient(Dish.IngredientUnlock unlock)
		{
			this.UnlockIngredient(unlock.MenuItem.ID, unlock.Ingredient.ID);
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x000411D4 File Offset: 0x0003F3D4
		protected void SetDecorationValue(DecorationType theme, int set_to_value)
		{
			Entity entity = base.GetEntity<SGlobalStatusList>();
			if (!base.EntityManager.HasComponent<CDecorationScore>(entity))
			{
				base.EntityManager.AddBuffer<CDecorationScore>(entity);
			}
			DynamicBuffer<CDecorationScore> buffer = base.GetBuffer<CDecorationScore>(entity);
			for (int i = 0; i < buffer.Length; i++)
			{
				if (buffer[i] == theme)
				{
					buffer[i] = new CDecorationScore
					{
						Theme = theme,
						Value = set_to_value
					};
					return;
				}
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00041258 File Offset: 0x0003F458
		protected int GetDecorationValue(DecorationType theme)
		{
			Entity entity = base.GetEntity<SGlobalStatusList>();
			if (!base.EntityManager.HasComponent<CDecorationScore>(entity))
			{
				base.EntityManager.AddBuffer<CDecorationScore>(entity);
			}
			DynamicBuffer<CDecorationScore> buffer = base.GetBuffer<CDecorationScore>(entity);
			for (int i = 0; i < buffer.Length; i++)
			{
				CDecorationScore cdecorationScore = buffer[i];
				if (cdecorationScore == theme)
				{
					return cdecorationScore;
				}
			}
			return 0;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x000412C4 File Offset: 0x0003F4C4
		protected DynamicBuffer<CDecorationScore> GetDecorationValue()
		{
			Entity entity = base.GetEntity<SGlobalStatusList>();
			if (!base.EntityManager.HasComponent<CDecorationScore>(entity))
			{
				base.EntityManager.AddBuffer<CDecorationScore>(entity);
			}
			return base.GetBuffer<CDecorationScore>(entity);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00041300 File Offset: 0x0003F500
		protected void SetTheme(DecorationType theme)
		{
			SGlobalStatusList orCreate = base.GetOrCreate<SGlobalStatusList>();
			orCreate.Theme |= theme;
			this._SingletonEntityQuery_SGlobalStatusList_13.SetSingleton<SGlobalStatusList>(orCreate);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00041340 File Offset: 0x0003F540
		protected void AddStatus(RestaurantStatus status)
		{
			SGlobalStatusList orCreate = base.GetOrCreate<SGlobalStatusList>();
			orCreate.Add(status);
			this._SingletonEntityQuery_SGlobalStatusList_13.SetSingleton<SGlobalStatusList>(orCreate);
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0004137C File Offset: 0x0003F57C
		protected void RemoveStatus(RestaurantStatus status)
		{
			SGlobalStatusList orCreate = base.GetOrCreate<SGlobalStatusList>();
			orCreate.Remove(status);
			this._SingletonEntityQuery_SGlobalStatusList_13.SetSingleton<SGlobalStatusList>(orCreate);
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x000413B5 File Offset: 0x0003F5B5
		protected void SetStatus(RestaurantStatus status, bool active)
		{
			if (active)
			{
				this.AddStatus(status);
				return;
			}
			this.RemoveStatus(status);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x000413CC File Offset: 0x0003F5CC
		protected bool HasStatus(RestaurantStatus status)
		{
			return base.GetOrCreate<SGlobalStatusList>().Has(status);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x000413E8 File Offset: 0x0003F5E8
		protected WeatherMode GetWeather()
		{
			if (base.HasSingleton<SWeatherPrecipitation>())
			{
				SWeatherPrecipitation singleton = this._SingletonEntityQuery_SWeatherPrecipitation_14.GetSingleton<SWeatherPrecipitation>();
				if (singleton.IsActive)
				{
					return singleton.Mode;
				}
			}
			return WeatherMode.None;
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00041434 File Offset: 0x0003F634
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SGlobalStatusList_13 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SGlobalStatusList>() });
			this._SingletonEntityQuery_SWeatherPrecipitation_14 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SWeatherPrecipitation>() });
		}

		// Token: 0x04000E8F RID: 3727
		protected EntityArchetype DefaultArchetype;

		// Token: 0x04000E90 RID: 3728
		private EntityQuery _SingletonEntityQuery_SGlobalStatusList_13;

		// Token: 0x04000E91 RID: 3729
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SWeatherPrecipitation_14;
	}
}
