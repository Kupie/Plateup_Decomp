using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000043 RID: 67
	public class CreateGreenhouse : FranchiseFirstFrameSystem
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x000059AF File Offset: 0x00003BAF
		protected override void Initialise()
		{
			base.Initialise();
			this.Plants = base.GetEntityQuery(new ComponentType[] { typeof(CPlant) });
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000059E0 File Offset: 0x00003BE0
		protected override void OnUpdate()
		{
			if (!Achievements.HasEverHadPlant() && this.Plants.IsEmpty)
			{
				this.CreateNonGreenhouse(GameData.Main.Get<Appliance>(AssetReference.GreenhouseLocked), LobbyPositionAnchors.Workshop + new Vector3(-2.5f, 0f, 1f), Vector3.forward);
				return;
			}
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 12; j++)
				{
					base.Create(AssetReference.GreenhouseTile, new Vector3((float)(-11 + i), 0f, (float)(-4 + j)), Vector3.forward);
				}
			}
			base.Create(AssetReference.GreenhouseSunEffects, new Vector3(-10f, 0f, -4.5f), Vector3.forward);
			base.Create(AssetReference.GreenhouseComposter, new Vector3(-11f, 0f, 6f), Vector3.left);
			for (int k = 0; k < 12; k++)
			{
				base.Create(AssetReference.GreenhouseWindow, new Vector3(-11f, 0f, (float)(-4 + k)), Vector3.right);
			}
			for (int l = 0; l < 6; l++)
			{
				base.Create(AssetReference.GreenhouseWindow, new Vector3((float)(-11 + l), 0f, 7f), Vector3.back);
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CZoneTrigger)
			});
			base.EntityManager.AddComponentData<CZoneTrigger>(entity, new CZoneTrigger
			{
				Zone = FranchiseZone.Greenhouse
			});
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition
			{
				Position = new Vector3(-10f, 0f, -5f)
			});
			Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CZoneTrigger)
			});
			base.EntityManager.AddComponentData<CZoneTrigger>(entity2, new CZoneTrigger
			{
				Zone = FranchiseZone.Garage
			});
			base.EntityManager.AddComponentData<CPosition>(entity2, new CPosition
			{
				Position = new Vector3(-7f, 0f, -5f)
			});
			Entity entity3 = base.Create(AssetReference.GreenhouseInbox, LobbyPositionAnchors.Garage + new Vector3(1.5f, 0f, 9.75f), Vector3.forward);
			base.Set<CPersistentItemStorageLocation>(entity3, new CPersistentItemStorageLocation
			{
				Type = PersistentStorageType.GreenhousePlant
			});
			base.Set<CPersistentItemSlot>(entity3, new CPersistentItemSlot
			{
				SlotID = 0
			});
			base.Set<CCrateInbox>(entity3, new CCrateInbox
			{
				InboxAmount = 0
			});
			base.Set<CItemHolder>(entity3, default(CItemHolder));
			int num = 1;
			foreach (int num2 in new int[] { 0, 2, 3, 5 })
			{
				for (int n = 0; n < 7; n++)
				{
					int num3 = ((n == 0 || n == 6) ? AssetReference.GreenhouseShelfCapped : AssetReference.GreenhouseShelf);
					Vector3 vector = ((n == 0) ? Vector3.back : Vector3.forward);
					Entity entity4 = this.Create(GameData.Main.Get<Appliance>(num3), LobbyPositionAnchors.Garage + new Vector3((float)(num2 - 2), 0f, (float)(n + 1)), vector);
					base.Set<CPersistentItemStorageLocation>(entity4, new CPersistentItemStorageLocation
					{
						Type = PersistentStorageType.GreenhousePlant
					});
					base.Set<CItemHolder>(entity4, default(CItemHolder));
					base.Set<CPersistentItemSlot>(entity4, new CPersistentItemSlot
					{
						SlotID = num++
					});
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005DF0 File Offset: 0x00003FF0
		protected override Entity Create(Appliance appliance, Vector3 location, Vector3 facing)
		{
			Entity entity = base.Create(appliance, location, facing);
			base.EntityManager.AddComponentData<CZonedEntity>(entity, new CZonedEntity
			{
				Zone = FranchiseZone.Greenhouse
			});
			return entity;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000051C1 File Offset: 0x000033C1
		protected Entity CreateNonGreenhouse(Appliance appliance, Vector3 location, Vector3 facing)
		{
			return base.Create(appliance, location, facing);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000A6 RID: 166
		private EntityQuery Plants;
	}
}
