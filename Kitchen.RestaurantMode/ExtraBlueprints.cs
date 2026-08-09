using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200024F RID: 591
	[UpdateInGroup(typeof(EndOfDayProgressionGroup), OrderFirst = true)]
	public class ExtraBlueprints : StartOfNightSystem
	{
		// Token: 0x0600071A RID: 1818 RVA: 0x00023194 File Offset: 0x00021394
		protected override void OnUpdate()
		{
			if (!base.HasStatus(RestaurantStatus.HalloweenTreatExtraBlueprints))
			{
				return;
			}
			if (base.HasSingleton<SIsRestartedDay>())
			{
				return;
			}
			if (this._SingletonEntityQuery_SDay_57.GetSingleton<SDay>().Day > 0)
			{
				for (int i = 0; i < 3; i++)
				{
					Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CNewShop) });
					base.EntityManager.AddComponentData<CNewShop>(entity, new CNewShop
					{
						Tags = ShoppingTagsExtensions.DefaultShoppingTag
					});
				}
			}
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00023280 File Offset: 0x00021480
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SDay_57 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
		}

		// Token: 0x040005B1 RID: 1457
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_57;
	}
}
