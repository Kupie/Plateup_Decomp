using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using Kitchen.Layouts.Features;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002F7 RID: 759
	public class LayoutBuilder
	{
		// Token: 0x0600093A RID: 2362 RVA: 0x0002791C File Offset: 0x00025B1C
		public LayoutBuilder(LayoutBlueprint blueprint, LayoutPrefabSet prefabs, Transform parent)
		{
			this.Blueprint = blueprint;
			this.Parent = parent;
			this.Prefabs = prefabs;
			this.Materials = new LayoutMaterialSet(prefabs.Materials);
			foreach (Room room in this.Blueprint.Rooms())
			{
				if (room.Type == RoomType.Kitchen)
				{
					this.Materials.Get(room, LayoutMaterialType.Floor).CopyPropertiesFromMaterial(this.Prefabs.KitchenFloor);
				}
			}
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x000279D8 File Offset: 0x00025BD8
		public void Dispose()
		{
			LayoutMaterialSet materials = this.Materials;
			if (materials == null)
			{
				return;
			}
			materials.Dispose();
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x000279EC File Offset: 0x00025BEC
		public void SetOpenTime(bool is_open)
		{
			foreach (Door door in this.Doors)
			{
				if (door.MoveAtNight && door.DoorController != null)
				{
					door.DoorController.SetSpring(is_open);
				}
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00027A5C File Offset: 0x00025C5C
		public void SetIllusionWalls(List<ValueTuple<Vector3, Vector3>> illusion_walls)
		{
			foreach (Wall wall in this.Walls)
			{
				Vector3 vector = wall.Tile1.ToWorld();
				Vector3 vector2 = wall.Tile2.ToWorld();
				if (!wall.IsExternal)
				{
					wall.Collider.enabled = !illusion_walls.Contains(new ValueTuple<Vector3, Vector3>(vector, vector2)) && !illusion_walls.Contains(new ValueTuple<Vector3, Vector3>(vector2, vector));
				}
			}
			foreach (Door door in this.Doors)
			{
				if (!(door.DoorController == null))
				{
					Vector3 vector3 = door.Tile1.ToWorld();
					Vector3 vector4 = door.Tile2.ToWorld();
					door.DoorController.SetCollision(!illusion_walls.Contains(new ValueTuple<Vector3, Vector3>(vector3, vector4)) && !illusion_walls.Contains(new ValueTuple<Vector3, Vector3>(vector4, vector3)));
				}
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00027B90 File Offset: 0x00025D90
		public void SetDoorRemoveSet(List<Vector3> removers)
		{
			foreach (Door door in this.Doors)
			{
				Vector3 vector = door.Tile1.ToWorld();
				Vector3 vector2 = door.Tile2.ToWorld();
				door.Update(!removers.Contains(vector) && !removers.Contains(vector2), false);
			}
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00027C14 File Offset: 0x00025E14
		public void Build()
		{
			this.BuildWalls();
			this.BuildFloors();
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00027C24 File Offset: 0x00025E24
		public void BuildFloors()
		{
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in this.Blueprint.Tiles)
			{
				this.BuildFloor(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00027C8C File Offset: 0x00025E8C
		public void BuildFloor(LayoutPosition pos, Room room)
		{
			if (!LayoutHelpers.IsInside(room))
			{
				return;
			}
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>((room.Type == RoomType.Kitchen) ? this.Prefabs.KitchenFloorPrefab : this.Prefabs.FloorPrefab);
			gameObject.transform.parent = this.Parent;
			gameObject.transform.localPosition = pos;
			gameObject.transform.localScale = Vector3.one;
			foreach (MeshRenderer meshRenderer in gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				Material[] sharedMaterials = meshRenderer.sharedMaterials;
				for (int j = 0; j < meshRenderer.sharedMaterials.Length; j++)
				{
					sharedMaterials[j] = this.Materials.Get(room, LayoutMaterialType.Floor);
				}
				meshRenderer.sharedMaterials = sharedMaterials;
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00027D48 File Offset: 0x00025F48
		public void BuildWalls()
		{
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in this.Blueprint.Tiles)
			{
				foreach (LayoutPosition layoutPosition in this.Blueprint.GetInternalWalls(keyValuePair.Key))
				{
					if ((keyValuePair.Key.x < layoutPosition.x || keyValuePair.Key.y < layoutPosition.y) && !this.Blueprint.HasFeature(keyValuePair.Key, layoutPosition))
					{
						this.BuildWallBetween(keyValuePair.Key, layoutPosition, false, false, false, false);
					}
				}
				foreach (LayoutPosition layoutPosition2 in this.Blueprint.GetExternalWalls(keyValuePair.Key))
				{
					if (keyValuePair.Value.Type != RoomType.NoRoom && !this.Blueprint.HasFeature(keyValuePair.Key, layoutPosition2))
					{
						bool flag = keyValuePair.Value.Type == RoomType.Kitchen;
						bool flag2 = false;
						bool flag3 = keyValuePair.Value.Type == RoomType.Garden;
						this.BuildWallBetween(keyValuePair.Key, layoutPosition2, false, flag2, flag, flag3);
					}
				}
				foreach (Feature feature in this.Blueprint.GetFeatures(keyValuePair.Key, FeatureType.Generic))
				{
					if (feature.Tile1 == keyValuePair.Key)
					{
						if (feature.Type == FeatureType.Hatch)
						{
							this.BuildWallBetween(keyValuePair.Key, feature.Tile2, true, false, false, false);
						}
						if (feature.Type.IsDoor())
						{
							bool flag4 = !LayoutHelpers.IsInside(this.Blueprint[feature.Tile2].Type, true) || !LayoutHelpers.IsInside(keyValuePair.Value.Type, true);
							bool flag5 = this.Blueprint[feature.Tile1].Type == RoomType.Contracts || this.Blueprint[feature.Tile2].Type == RoomType.Contracts;
							bool flag6 = this.Blueprint[feature.Tile1].Type == RoomType.Trophies || this.Blueprint[feature.Tile2].Type == RoomType.Trophies;
							bool flag7 = (this.Blueprint[feature.Tile1].Type == RoomType.Office && this.Blueprint[feature.Tile2].Type == RoomType.Locations) || (this.Blueprint[feature.Tile2].Type == RoomType.Office && this.Blueprint[feature.Tile1].Type == RoomType.Locations);
							this.BuildDoorBetween(keyValuePair.Key, feature.Tile2, flag4, feature.Type == FeatureType.DoorReversed, flag5, flag7, flag6, feature.Type == FeatureType.EmployeesOnlyDoor, feature.Type == FeatureType.LightDoor, feature.Type == FeatureType.MissingDoor, feature.Type == FeatureType.GreenhouseDoor, feature.Type == FeatureType.GarageDoor);
						}
					}
				}
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00028150 File Offset: 0x00026350
		public void BuildDoorBetween(Vector2 tile1, Vector2 tile2, bool is_external, bool is_reversed, bool is_legal_door, bool is_office_door, bool is_trophy_door, bool is_employees_only_door, bool is_light_door, bool is_missing_door, bool is_greenhouse_door, bool is_garage_door)
		{
			Vector2 vector = (tile1 + tile2) * 0.5f;
			Vector3 vector2 = new Vector3(vector.x, 0f, vector.y);
			GameObject gameObject = this.Prefabs.DoorPrefab;
			if (is_reversed && this.Prefabs.DoorPrefabReversed != null)
			{
				gameObject = this.Prefabs.DoorPrefabReversed;
			}
			if (is_external)
			{
				gameObject = this.Prefabs.ExternalDoorPrefab;
			}
			if (is_legal_door)
			{
				gameObject = this.Prefabs.LegalDoorPrefab;
			}
			if (is_office_door)
			{
				gameObject = this.Prefabs.OfficeDoorPrefab;
			}
			if (is_trophy_door)
			{
				gameObject = this.Prefabs.TrophyDoorPrefab;
			}
			if (is_employees_only_door)
			{
				gameObject = this.Prefabs.EmployeesOnlyDoorPrefab;
			}
			if (is_light_door)
			{
				gameObject = this.Prefabs.LightDoorPrefab;
			}
			if (is_missing_door)
			{
				gameObject = this.Prefabs.MissingDoorPrefab;
			}
			if (is_greenhouse_door)
			{
				gameObject = this.Prefabs.GreenhouseDoorPrefab;
			}
			if (is_garage_door)
			{
				gameObject = this.Prefabs.GarageDoorPrefab;
			}
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject);
			gameObject2.transform.parent = this.Parent;
			gameObject2.transform.localPosition = vector2;
			gameObject2.transform.localRotation = Quaternion.LookRotation(new Vector3(tile1.x - tile2.x, 0f, tile1.y - tile2.y), Vector3.up);
			gameObject2.transform.localScale = Vector3.one;
			DoorController doorController;
			bool flag = gameObject2.TryGetComponent<DoorController>(out doorController);
			Door door = new Door
			{
				Tile1 = tile1,
				Tile2 = tile2,
				DoorGameObject = gameObject2,
				HatchGameObject = this.BuildWallBetween(tile1, tile2, true, false, false, false),
				DoorController = doorController,
				MoveAtNight = (is_external && flag)
			};
			door.Update(true, true);
			this.Doors.Add(door);
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00028328 File Offset: 0x00026528
		public GameObject BuildWallBetween(Vector2 tile1, Vector2 tile2, bool is_hatch = false, bool is_window = false, bool is_kitchen = false, bool is_fence = false)
		{
			Vector2 vector = (tile1 + tile2) * 0.5f;
			Vector3 vector2 = new Vector3(vector.x, 0f, vector.y);
			bool flag = false;
			if (!is_hatch)
			{
				if (tile1.x == tile2.x)
				{
					Vector2 vector3 = ((tile1.y > tile2.y) ? tile1 : tile2);
					Vector2 vector4 = ((vector2.x > 0f) ? new Vector2(1f, 0f) : new Vector2(-1f, 0f));
					flag = !LayoutHelpers.IsOutsidePlayable(this.Blueprint[vector3]) || !LayoutHelpers.IsOutsidePlayable(this.Blueprint[vector3 + vector4]);
				}
				else if (vector2.x > 0f)
				{
					flag = !LayoutHelpers.IsOutsidePlayable(this.Blueprint[(tile1.x > tile2.x) ? tile1 : tile2]);
				}
				else
				{
					flag = !LayoutHelpers.IsOutsidePlayable(this.Blueprint[(tile1.x < tile2.x) ? tile1 : tile2]);
				}
			}
			GameObject gameObject = this.Prefabs.WallPrefab;
			if (is_fence)
			{
				gameObject = this.Prefabs.FencePrefab;
			}
			else if (is_hatch)
			{
				gameObject = this.Prefabs.HatchPrefab;
			}
			else if (flag)
			{
				gameObject = this.Prefabs.ShortWallPrefab;
			}
			else if (is_window)
			{
				if (is_kitchen)
				{
					gameObject = this.Prefabs.KitchenWindowPrefab;
				}
				else
				{
					gameObject = this.Prefabs.WindowPrefab;
				}
			}
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject);
			gameObject2.transform.parent = this.Parent;
			gameObject2.transform.localPosition = vector2;
			gameObject2.transform.localRotation = Quaternion.LookRotation(new Vector3(tile1.x - tile2.x, 0f, tile1.y - tile2.y), Vector3.up);
			gameObject2.transform.localScale = Vector3.one;
			Room room = this.Blueprint[tile1];
			Room room2 = this.Blueprint[tile2];
			foreach (MeshRenderer meshRenderer in gameObject2.GetComponentsInChildren<MeshRenderer>())
			{
				Material[] sharedMaterials = meshRenderer.sharedMaterials;
				for (int j = 0; j < meshRenderer.sharedMaterials.Length; j++)
				{
					Material material = meshRenderer.sharedMaterials[j];
					if (material.name == "Wall1")
					{
						sharedMaterials[j] = this.Materials.Get(room, LayoutMaterialType.Wallpaper);
					}
					if (material.name == "Wall2")
					{
						sharedMaterials[j] = this.Materials.Get(room2, LayoutMaterialType.Wallpaper);
					}
				}
				meshRenderer.sharedMaterials = sharedMaterials;
			}
			this.Walls.Add(new Wall
			{
				Tile1 = tile1,
				Tile2 = tile2,
				Collider = gameObject2.GetComponent<BoxCollider>(),
				IsExternal = (room.Type == RoomType.NoRoom || room2.Type == RoomType.NoRoom)
			});
			return gameObject2;
		}

		// Token: 0x04000800 RID: 2048
		public LayoutBlueprint Blueprint;

		// Token: 0x04000801 RID: 2049
		public Transform Parent;

		// Token: 0x04000802 RID: 2050
		public LayoutPrefabSet Prefabs;

		// Token: 0x04000803 RID: 2051
		public LayoutMaterialSet Materials;

		// Token: 0x04000804 RID: 2052
		public List<Door> Doors = new List<Door>();

		// Token: 0x04000805 RID: 2053
		public List<Wall> Walls = new List<Wall>();
	}
}
