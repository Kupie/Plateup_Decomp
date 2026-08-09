using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200017C RID: 380
	public class CreateWorkshop : FranchiseFirstFrameSystem
	{
		// Token: 0x06000455 RID: 1109 RVA: 0x00018A80 File Offset: 0x00016C80
		protected override void Initialise()
		{
			base.Initialise();
			this.Crates = base.GetEntityQuery(new ComponentType[] { typeof(CCrateAppliance) });
			this.Upgrades = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeHasGarage) });
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00018AE4 File Offset: 0x00016CE4
		protected override Entity Create(Appliance appliance, Vector3 location, Vector3 facing)
		{
			Entity entity = base.Create(appliance, location, facing);
			base.EntityManager.AddComponentData<CZonedEntity>(entity, new CZonedEntity
			{
				Zone = FranchiseZone.Garage
			});
			return entity;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00018B20 File Offset: 0x00016D20
		protected override void OnUpdate()
		{
			if (this.Crates.IsEmpty && this.Upgrades.IsEmpty)
			{
				this.Create(GameData.Main.Get<Appliance>(AssetReference.WorkshopLock), LobbyPositionAnchors.Workshop + new Vector3(-2.5f, 0f, 1f), Vector3.forward);
				return;
			}
			base.Create(AssetReference.WorkshopWall, LobbyPositionAnchors.Workshop + new Vector3(0f, 0f, 0.5f), Vector3.forward);
			base.Create(AssetReference.WorkshopWall, LobbyPositionAnchors.Workshop + new Vector3(-1f, 0f, 0.5f), Vector3.forward);
			base.Create(AssetReference.WorkshopGate, LobbyPositionAnchors.Workshop + new Vector3(-2f, 0f, 0.5f), Vector3.forward);
			base.Create(AssetReference.WorkshopWall, LobbyPositionAnchors.Workshop + new Vector3(-3f, 0f, 0.5f), Vector3.forward);
			base.Create(AssetReference.WorkshopWall, LobbyPositionAnchors.Workshop + new Vector3(-4f, 0f, 0.5f), Vector3.forward);
			base.Create(AssetReference.WorkshopWall, LobbyPositionAnchors.Workshop + new Vector3(-5f, 0f, 0.5f), Vector3.forward);
			Entity entity = default(Entity);
			entity = this.Create(GameData.Main.Get<Appliance>(AssetReference.WorkshopInputSlot), LobbyPositionAnchors.Workshop + new Vector3(-4f, 0f, 2f), Vector3.forward);
			base.EntityManager.AddComponentData<CWorkshopInput>(entity, new CWorkshopInput
			{
				Index = 0
			});
			base.Set<CPersistentItemStorageLocation>(entity, new CPersistentItemStorageLocation
			{
				Type = PersistentStorageType.Crate
			});
			base.Set<CPersistentItemSlot>(entity, new CPersistentItemSlot
			{
				SlotID = -1
			});
			entity = this.Create(GameData.Main.Get<Appliance>(AssetReference.WorkshopInputSlot), LobbyPositionAnchors.Workshop + new Vector3(-3f, 0f, 2f), Vector3.forward);
			base.EntityManager.AddComponentData<CWorkshopInput>(entity, new CWorkshopInput
			{
				Index = 1
			});
			base.Set<CPersistentItemStorageLocation>(entity, new CPersistentItemStorageLocation
			{
				Type = PersistentStorageType.Crate
			});
			base.Set<CPersistentItemSlot>(entity, new CPersistentItemSlot
			{
				SlotID = -2
			});
			entity = this.Create(GameData.Main.Get<Appliance>(AssetReference.WorkshopInputSlot), LobbyPositionAnchors.Workshop + new Vector3(-2f, 0f, 2f), Vector3.forward);
			base.EntityManager.AddComponentData<CWorkshopInput>(entity, new CWorkshopInput
			{
				Index = 2
			});
			base.Set<CPersistentItemStorageLocation>(entity, new CPersistentItemStorageLocation
			{
				Type = PersistentStorageType.Crate
			});
			base.Set<CPersistentItemSlot>(entity, new CPersistentItemSlot
			{
				SlotID = -3
			});
			entity = this.Create(GameData.Main.Get<Appliance>(AssetReference.WorkshopOutputSlot), LobbyPositionAnchors.Workshop + new Vector3(-1f, 0f, 2f), Vector3.forward);
			base.EntityManager.AddComponent<SWorkshopOutput>(entity);
			base.Set<CPersistentItemStorageLocation>(entity, new CPersistentItemStorageLocation
			{
				Type = PersistentStorageType.Crate
			});
			base.Set<CPersistentItemSlot>(entity, new CPersistentItemSlot
			{
				SlotID = -4
			});
			entity = this.Create(GameData.Main.Get<Appliance>(AssetReference.WorkshopMachine), LobbyPositionAnchors.Workshop + new Vector3(-2.5f, 0f, 3f), Vector3.right);
			base.EntityManager.AddComponent<CWorkshopMachine>(entity);
			entity = this.Create(GameData.Main.Get<Appliance>(AssetReference.WorkshopCraftButton), LobbyPositionAnchors.Workshop + new Vector3(-4f, 0f, 0f), Vector3.right);
			base.EntityManager.AddComponent<CWorkshopActivateButton>(entity);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400042C RID: 1068
		public const int WorkshopOutputSlot = -4;

		// Token: 0x0400042D RID: 1069
		private EntityQuery Crates;

		// Token: 0x0400042E RID: 1070
		private EntityQuery Upgrades;
	}
}
