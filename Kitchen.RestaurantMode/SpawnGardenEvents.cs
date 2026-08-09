using System;
using System.Linq;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000FD RID: 253
	[UpdateAfter(typeof(DestroyAppliancesAtNight))]
	public class SpawnGardenEvents : StartOfNightSystem
	{
		// Token: 0x0600035E RID: 862 RVA: 0x0000EB16 File Offset: 0x0000CD16
		protected override void Initialise()
		{
			base.Initialise();
			base.Enabled = false;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000EB28 File Offset: 0x0000CD28
		protected override void OnUpdate()
		{
			GardenProfile gardenProfile = base.Data.Get<GardenProfile>().ToList<GardenProfile>().Random<GardenProfile>();
			if (gardenProfile.Spawns.Count == 0)
			{
				return;
			}
			NativeArray<CLayoutRoomTile> getTiles = base.GetTiles;
			foreach (CLayoutRoomTile clayoutRoomTile in getTiles)
			{
				if (clayoutRoomTile.Type == RoomType.Garden && global::UnityEngine.Random.value < 0.1f && base.TileManager.GetOccupant(clayoutRoomTile.Position, OccupancyLayer.Default) == default(Entity))
				{
					Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
					{
						typeof(CCreateAppliance),
						typeof(CPosition),
						typeof(CItemProvider)
					});
					base.EntityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
					{
						ID = gardenProfile.SpawnHolder.ID
					});
					CItemProvider citemProvider = new CItemProvider
					{
						Available = 1,
						Maximum = 1,
						DestroyOnEmpty = true
					};
					citemProvider.SetAsItem(gardenProfile.GetSpawn());
					base.EntityManager.SetComponentData<CItemProvider>(entity, citemProvider);
					base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(clayoutRoomTile.Position));
				}
			}
			getTiles.Dispose();
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00006739 File Offset: 0x00004939
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
