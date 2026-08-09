using System;
using KitchenData;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000028 RID: 40
	public abstract class FranchiseSystem : GameSystemBase
	{
		// Token: 0x0600007A RID: 122 RVA: 0x000043F8 File Offset: 0x000025F8
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SFranchiseMarker>();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004406 File Offset: 0x00002606
		protected Entity Create(int id, Vector3 location, Vector3 facing)
		{
			return this.Create(GameData.Main.Get<Appliance>(id), location, facing);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000441C File Offset: 0x0000261C
		protected virtual Entity Create(Appliance appliance, Vector3 location, Vector3 facing)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = appliance.ID
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location, (facing != Vector3.zero) ? quaternion.LookRotation(facing, new float3(0f, 1f, 0f)) : quaternion.identity));
			base.TileManager.SetOccupant(location, entity, OccupancyLayer.Default);
			return entity;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000044E5 File Offset: 0x000026E5
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
