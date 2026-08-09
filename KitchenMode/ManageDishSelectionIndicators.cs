using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005A7 RID: 1447
	public class ManageDishSelectionIndicators : PlayerSpecificUIIndicator<CDishSourceCabinet, CDishSelectionInfo>
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x00044D75 File Offset: 0x00042F75
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.DishSelectorUI;
			}
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x00044D79 File Offset: 0x00042F79
		protected override void Initialise()
		{
			base.Initialise();
			this.DishUpgrades = base.GetEntityQuery(new ComponentType[] { typeof(CDishUpgrade) });
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x00044DAC File Offset: 0x00042FAC
		protected override CDishSelectionInfo GetInfo(Entity source, CDishSourceCabinet selector, CTriggerPlayerSpecificUI trigger, CPlayer player)
		{
			return new CDishSelectionInfo
			{
				Player = player,
				PlayerEntity = trigger.TriggerEntity
			};
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x00044DE0 File Offset: 0x00042FE0
		protected override bool CheckIfIndicatorShouldBeCreated(Entity trigger)
		{
			CItemHolder citemHolder;
			return (base.Require<CItemHolder>(trigger, out citemHolder) && !(citemHolder.HeldItem != default(Entity))) || this.IsReturnableItem(citemHolder.HeldItem);
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x00044E1F File Offset: 0x0004301F
		protected override bool ShouldDismiss(CDishSelectionInfo info)
		{
			if (info.Dish != 0)
			{
				this.GivePlayerDish(info.PlayerEntity, info.Dish);
				return true;
			}
			return base.ShouldDismiss(info);
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x00044E44 File Offset: 0x00043044
		private bool IsReturnableItem(Entity item)
		{
			return base.Has<CIsFromCabinet>(item);
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00044E54 File Offset: 0x00043054
		private void GivePlayerDish(Entity player, int dish)
		{
			EntityManager entityManager = base.EntityManager;
			CItemHolder citemHolder;
			if (!base.Require<CItemHolder>(player, out citemHolder) || citemHolder.HeldItem != default(Entity))
			{
				if (!this.IsReturnableItem(citemHolder.HeldItem))
				{
					return;
				}
				entityManager.DestroyEntity(citemHolder.HeldItem);
			}
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateItem),
				typeof(CHeldBy),
				typeof(CHome)
			});
			entityManager.SetComponentData<CCreateItem>(entity, new CCreateItem
			{
				ID = AssetReference.DishPaper
			});
			entityManager.SetComponentData<CHeldBy>(entity, new CHeldBy
			{
				Holder = player
			});
			entityManager.SetComponentData<CItemHolder>(player, new CItemHolder
			{
				HeldItem = entity
			});
			entityManager.AddComponentData<CDishChoice>(entity, new CDishChoice
			{
				Dish = dish
			});
			entityManager.AddComponentData<CIsFromCabinet>(entity, default(CIsFromCabinet));
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x00044F7F File Offset: 0x0004317F
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000F91 RID: 3985
		private EntityQuery DishUpgrades;
	}
}
