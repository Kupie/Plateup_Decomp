using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200003D RID: 61
	public class ManageDarknessWeather : RestaurantSystem
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00005A98 File Offset: 0x00003C98
		protected override void OnUpdate()
		{
			ref STime singleton = this._SingletonEntityQuery_STime_11.GetSingleton<STime>();
			bool flag = false;
			Entity entity;
			CSetting csetting;
			RestaurantSetting restaurantSetting;
			if (base.RequireEntity<SLayout>(out entity) && base.Require<CSetting>(entity, out csetting) && GameData.Main.TryGet<RestaurantSetting>(csetting.RestaurantSetting, out restaurantSetting, false))
			{
				flag = restaurantSetting.AlwaysLight;
			}
			if ((double)singleton.TimeOfDay > 0.75 && !flag)
			{
				if (!base.HasSingleton<SWeatherDarkness>())
				{
					base.EntityManager.CreateEntity(new ComponentType[] { typeof(SWeatherDarkness) });
					return;
				}
			}
			else if (base.HasSingleton<SWeatherDarkness>())
			{
				base.EntityManager.DestroyEntity(this._SingletonEntityQuery_SWeatherDarkness_12.GetSingletonEntity());
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005BAC File Offset: 0x00003DAC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_STime_11 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<STime>() });
			this._SingletonEntityQuery_SWeatherDarkness_12 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SWeatherDarkness>() });
		}

		// Token: 0x04000085 RID: 133
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_STime_11;

		// Token: 0x04000086 RID: 134
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SWeatherDarkness_12;
	}
}
