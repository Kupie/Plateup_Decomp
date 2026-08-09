using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001C0 RID: 448
	[UpdateAfter(typeof(CreateNewKitchen))]
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class CreateCardSetsFromSetting : GameSystemBase
	{
		// Token: 0x0600058D RID: 1421 RVA: 0x0001AA3C File Offset: 0x00018C3C
		protected override void OnUpdate()
		{
			if (base.Has<CreateCardSetsFromSetting.CHasCreated>())
			{
				return;
			}
			Entity entity;
			CSetting csetting;
			RestaurantSetting restaurantSetting;
			if (!base.RequireEntity<SLayout>(out entity) || !base.Require<CSetting>(entity, out csetting) || !GameData.Main.TryGet<RestaurantSetting>(csetting.RestaurantSetting, out restaurantSetting, false))
			{
				return;
			}
			base.Set<CreateCardSetsFromSetting.CHasCreated>();
			if (restaurantSetting.UnlockPack != null)
			{
				Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(CreateCardSetsFromSetting.SSettingUnlockPack),
					typeof(CUnlockPack)
				});
				base.Set<CUnlockPack>(entity2, new CUnlockPack
				{
					ActiveUnlockPack = restaurantSetting.UnlockPack.ID
				});
			}
			if (restaurantSetting.StartingUnlock != null)
			{
				Entity entity3 = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CProgressionOption) });
				base.EntityManager.SetComponentData<CProgressionOption>(entity3, new CProgressionOption
				{
					ID = restaurantSetting.StartingUnlock.ID
				});
				base.Set<CUnlockSelectPopupType>(entity3, new CUnlockSelectPopupType
				{
					RewardType = UnlockRewardType.Setting
				});
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00006578 File Offset: 0x00004778
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x020001C1 RID: 449
		public struct SSettingUnlockPack : IComponentData
		{
		}

		// Token: 0x020001C2 RID: 450
		public struct CHasCreated : IComponentData
		{
		}
	}
}
