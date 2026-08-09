using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using Kitchen.Layouts.Features;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000301 RID: 769
	public static class LayoutExtensions
	{
		// Token: 0x06000948 RID: 2376 RVA: 0x00028870 File Offset: 0x00026A70
		public static void FromEntity(this LayoutBlueprint bp, EntityManager em, Entity ent)
		{
			bp.Tiles.Clear();
			bp.Features.Clear();
			if (em.HasComponent<CLayoutRoomTile>(ent))
			{
				foreach (CLayoutRoomTile clayoutRoomTile in em.GetBuffer<CLayoutRoomTile>(ent))
				{
					Room room = new Room
					{
						ID = clayoutRoomTile.RoomID,
						Type = clayoutRoomTile.Type
					};
					bp.Tiles.Add(clayoutRoomTile.Position, room);
				}
			}
			if (em.HasComponent<CLayoutFeature>(ent))
			{
				foreach (CLayoutFeature clayoutFeature in em.GetBuffer<CLayoutFeature>(ent))
				{
					bp.Features.Add(new Feature(clayoutFeature.Tile1, clayoutFeature.Tile2, clayoutFeature.Type));
				}
			}
			bp.ID = ent.Index * 6997 + ent.Version;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x000289B4 File Offset: 0x00026BB4
		public static void ToEntity(this LayoutBlueprint bp, EntityManager em, Entity ent)
		{
			DynamicBuffer<CLayoutRoomTile> buffer = em.GetBuffer<CLayoutRoomTile>(ent);
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in bp.Tiles)
			{
				CLayoutRoomTile clayoutRoomTile = new CLayoutRoomTile
				{
					Position = keyValuePair.Key,
					Type = keyValuePair.Value.Type,
					RoomID = keyValuePair.Value.ID,
					HasFeature = bp.HasFeature(keyValuePair.Key, FeatureType.Generic),
					Reachability = bp.GetReachability(keyValuePair.Key.x, keyValuePair.Key.y)
				};
				buffer.Add(clayoutRoomTile);
			}
			em.AddComponentData<CBounds>(ent, new CBounds
			{
				Bounds = bp.GetWorldBounds()
			});
			em.AddComponent<CFrontDoorMarker>(ent);
			em.AddComponent<CRoadMarker>(ent);
			DynamicBuffer<CLayoutFeature> buffer2 = em.GetBuffer<CLayoutFeature>(ent);
			foreach (Feature feature in bp.Features)
			{
				buffer2.Add(new CLayoutFeature
				{
					Tile1 = feature.Tile1,
					Tile2 = feature.Tile2,
					Type = feature.Type
				});
			}
			Vector3 frontDoor = bp.GetFrontDoor();
			em.SetComponentData<CFrontDoorMarker>(ent, new CFrontDoorMarker
			{
				Location = frontDoor
			});
			frontDoor.z -= 2f;
			em.SetComponentData<CRoadMarker>(ent, new CRoadMarker
			{
				Location = frontDoor
			});
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00028BA4 File Offset: 0x00026DA4
		private static bool CanDirectReach(this LayoutBlueprint bp, LayoutPosition a, LayoutPosition b)
		{
			Room room;
			Room room2;
			return bp.Tiles.TryGetValue(a, out room) && bp.Tiles.TryGetValue(b, out room2) && (room.ID == room2.ID || bp.HasReachingFeature(a, b));
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00028BF0 File Offset: 0x00026DF0
		private static Reachability GetReachability(this LayoutBlueprint bp, int x, int y)
		{
			Reachability reachability = default(Reachability);
			reachability[0, 0] = true;
			Reachability reachability2 = reachability;
			LayoutPosition layoutPosition = new LayoutPosition(x, y);
			Room room;
			if (!bp.Tiles.TryGetValue(layoutPosition, out room))
			{
				return reachability2;
			}
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if ((i != 0 || j != 0) && (i == 0 || j == 0))
					{
						LayoutPosition layoutPosition2 = new LayoutPosition(x + i, y + j);
						reachability2[i, j] = bp.CanDirectReach(layoutPosition, layoutPosition2);
					}
				}
			}
			for (int k = -1; k <= 1; k++)
			{
				for (int l = -1; l <= 1; l++)
				{
					if (k != 0 && l != 0)
					{
						LayoutPosition layoutPosition3 = new LayoutPosition(x + k, y + l);
						for (int m = 0; m <= 1; m++)
						{
							int num = m * k;
							int num2 = (1 - m) * l;
							LayoutPosition layoutPosition4 = new LayoutPosition(x + num, y + num2);
							if (reachability2[num, num2])
							{
								ref Reachability ptr = ref reachability2;
								int num3 = k;
								int num4 = l;
								ptr[num3, num4] |= bp.CanDirectReach(layoutPosition3, layoutPosition4);
							}
						}
					}
				}
			}
			for (int n = -2; n <= 2; n++)
			{
				for (int num5 = -2; num5 <= 2; num5++)
				{
					if ((n >= 2 || n <= -2 || num5 >= 2 || num5 <= -2) && ((n != 2 && n != -2) || (num5 != 2 && num5 != -2)))
					{
						LayoutPosition layoutPosition5 = new LayoutPosition(x + n, y + num5);
						LayoutPosition layoutPosition6 = new LayoutPosition(x + Mathf.Clamp(n, -1, 1), y + Mathf.Clamp(num5, -1, 1));
						ref Reachability ptr = ref reachability2;
						int num4 = n;
						int num3 = num5;
						ptr[num4, num3] |= reachability2[Mathf.Clamp(n, -1, 1), Mathf.Clamp(num5, -1, 1)] && bp.CanDirectReach(layoutPosition5, layoutPosition6);
					}
				}
			}
			return reachability2;
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00028E00 File Offset: 0x00027000
		public static Vector3 GetFrontDoor(this LayoutBlueprint bp)
		{
			foreach (Feature feature in bp.Features)
			{
				if (feature.Type == FeatureType.FrontDoor)
				{
					Vector3 vector = feature.Tile1;
					vector.x = (float)Mathf.Min(feature.Tile1.x, feature.Tile2.x);
					vector.z = (float)(Mathf.Min(feature.Tile1.y, feature.Tile2.y) + 1);
					return vector;
				}
			}
			return default(Vector3);
		}
	}
}
