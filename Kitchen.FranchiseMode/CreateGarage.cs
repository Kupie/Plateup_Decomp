using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200003C RID: 60
	public class CreateGarage : FranchiseFirstFrameSystem
	{
		// Token: 0x060000BE RID: 190 RVA: 0x00005124 File Offset: 0x00003324
		protected override void Initialise()
		{
			base.Initialise();
			this.Crates = base.GetEntityQuery(new ComponentType[] { typeof(CCrateAppliance) });
			this.Upgrades = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeHasGarage) });
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005188 File Offset: 0x00003388
		protected override Entity Create(Appliance appliance, Vector3 location, Vector3 facing)
		{
			Entity entity = base.Create(appliance, location, facing);
			base.EntityManager.AddComponentData<CZonedEntity>(entity, new CZonedEntity
			{
				Zone = FranchiseZone.Garage
			});
			return entity;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000051C1 File Offset: 0x000033C1
		protected Entity CreateNonGarage(Appliance appliance, Vector3 location, Vector3 facing)
		{
			return base.Create(appliance, location, facing);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000051CC File Offset: 0x000033CC
		protected override void OnUpdate()
		{
			Entity entity = default(Entity);
			entity = this.CreateNonGarage(GameData.Main.Get<Appliance>(AssetReference.LoadoutPedestal), LobbyPositionAnchors.Garage + new Vector3(1f, 0f, -2f), Vector3.right);
			base.EntityManager.AddComponent<CItemPedestal>(entity);
			entity = this.CreateNonGarage(GameData.Main.Get<Appliance>(AssetReference.LoadoutPedestal), LobbyPositionAnchors.Garage + new Vector3(0f, 0f, -2f), Vector3.right);
			base.EntityManager.AddComponent<CItemPedestal>(entity);
			if (this.Crates.IsEmpty && this.Upgrades.IsEmpty)
			{
				return;
			}
			this.Create(GameData.Main.Get<Appliance>(AssetReference.GarageDecorations), LobbyPositionAnchors.Garage, Vector3.forward);
			Entity entity2 = base.Create(AssetReference.GarageInbox, LobbyPositionAnchors.Garage + new Vector3(2f, 0f, 7f), Vector3.forward);
			base.Set<CPersistentItemStorageLocation>(entity2, new CPersistentItemStorageLocation
			{
				Type = PersistentStorageType.Crate
			});
			base.Set<CPersistentItemSlot>(entity2, new CPersistentItemSlot
			{
				SlotID = 0
			});
			base.Set<CCrateInbox>(entity2, new CCrateInbox
			{
				InboxAmount = 0
			});
			base.Set<CItemHolder>(entity2, default(CItemHolder));
			int num = 1;
			for (int i = 0; i < 6; i++)
			{
				if (i != 1 && i != 4)
				{
					Entity entity3 = base.Create(AssetReference.GarageShelf, LobbyPositionAnchors.Garage + new Vector3((float)(3 - i), 0f, -1f), Vector3.back);
					base.Set<CPersistentItemStorageLocation>(entity3, new CPersistentItemStorageLocation
					{
						Type = PersistentStorageType.Crate
					});
					base.Set<CPersistentItemSlot>(entity3, new CPersistentItemSlot
					{
						SlotID = num++
					});
					base.Set<CItemHolder>(entity3, default(CItemHolder));
				}
				if (i != 2)
				{
					for (int j = 0; j < 6; j++)
					{
						Vector3 vector = ((j % 2 == 1) ? Vector3.forward : Vector3.back);
						Entity entity4 = this.Create(GameData.Main.Get<Appliance>(AssetReference.GarageShelf), LobbyPositionAnchors.Garage + new Vector3((float)(3 - i), 0f, (float)(5 - j)), vector);
						base.Set<CPersistentItemStorageLocation>(entity4, new CPersistentItemStorageLocation
						{
							Type = PersistentStorageType.Crate
						});
						base.Set<CPersistentItemSlot>(entity4, new CPersistentItemSlot
						{
							SlotID = num++
						});
						base.Set<CItemHolder>(entity4, default(CItemHolder));
						if (j % 2 == 1)
						{
							Entity entity5 = this.Create(GameData.Main.Get<Appliance>(AssetReference.GarageDivider), LobbyPositionAnchors.Garage + new Vector3((float)(3 - i), 0f, (float)(5 - j)), Vector3.forward);
							base.Set<CDoesNotOccupy>(entity5);
						}
					}
				}
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000092 RID: 146
		private EntityQuery Crates;

		// Token: 0x04000093 RID: 147
		private EntityQuery Upgrades;
	}
}
