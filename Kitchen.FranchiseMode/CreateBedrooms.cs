using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000007 RID: 7
	public class CreateBedrooms : FranchiseFirstFrameSystem
	{
		// Token: 0x0600000E RID: 14 RVA: 0x0000246C File Offset: 0x0000066C
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CPosition)
			});
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024C0 File Offset: 0x000006C0
		protected override void OnUpdate()
		{
			NativeArray<Entity> nativeArray = this.Players.ToEntityArray(Allocator.Temp);
			List<Vector3> bedrooms = LobbyPositionAnchors.Bedrooms;
			for (int i = 0; i < 4; i++)
			{
				Entity entity = this.CreateAssigned(i, GameData.Main.Get<Appliance>(AssetReference.Bed), bedrooms[i] + new Vector3(0f, 0f, 1f), Vector3.forward);
				Entity entity2 = this.CreateAssigned(i, GameData.Main.Get<Appliance>(AssetReference.InteractionProxy), bedrooms[i] + new Vector3(0f, 0f, 0f), Vector3.forward);
				EntityManager entityManager = base.EntityManager;
				entityManager.AddComponentData<CInteractionProxy>(entity2, new CInteractionProxy
				{
					Target = entity,
					IsActive = true
				});
				Entity entity3 = this.CreateAssigned(i, GameData.Main.Get<Appliance>(AssetReference.OutfitStation), bedrooms[i] + new Vector3(-2f, 0f, 0.5f), Vector3.forward);
				entityManager = base.EntityManager;
				entityManager.AddComponent<CCosmeticSelector>(entity3);
				entityManager = base.EntityManager;
				entityManager.SetComponentData<CCosmeticSelector>(entity3, new CCosmeticSelector
				{
					Type = CosmeticType.Outfit,
					DrawLocation = new Vector3((i == 3) ? (-1f) : (-0.25f), 0f, 0f)
				});
				this.CreateAssigned(i, GameData.Main.Get<Appliance>(AssetReference.OccupationIndicator), bedrooms[i] + new Vector3(1f, 0f, 0f), Vector3.forward);
				this.PlaceSpawnMarker(i, bedrooms[i] + new Vector3(-1f, 0f, 0f));
				foreach (Entity entity4 in nativeArray)
				{
					if (i == base.GetComponent<CPlayer>(entity4).Index)
					{
						entityManager = base.EntityManager;
						entityManager.SetComponentData<CPosition>(entity4, new CPosition(bedrooms[i] + new Vector3(-1f, 0f, 0f)));
						break;
					}
				}
			}
			nativeArray.Dispose();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002720 File Offset: 0x00000920
		protected void PlaceSpawnMarker(int index, Vector3 location)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CPlayerSpawnLocation) });
			base.EntityManager.SetComponentData<CPlayerSpawnLocation>(entity, new CPlayerSpawnLocation
			{
				Index = index,
				Location = location
			});
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002780 File Offset: 0x00000980
		protected Entity CreateAssigned(int bedroom, Appliance appliance, Vector3 location, Vector3 facing)
		{
			Entity entity = this.Create(appliance, location, facing);
			base.EntityManager.AddComponentData<CBedroomPart>(entity, new CBedroomPart
			{
				Room = bedroom
			});
			base.EntityManager.AddComponentData<COwnedByPlayer>(entity, new COwnedByPlayer
			{
				Player = default(Entity)
			});
			base.EntityManager.AddComponentData<CColourByOwner>(entity, default(CColourByOwner));
			return entity;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000012 RID: 18
		private EntityQuery Players;
	}
}
