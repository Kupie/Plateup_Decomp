using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000017 RID: 23
	[CreateAssetMenu(fileName = "LayoutPrefabSet", menuName = "Kitchen/Layout Prefab Set", order = 1)]
	public class LayoutPrefabSet : KitchenObject
	{
		// Token: 0x0400001D RID: 29
		public GameObject WallPrefab;

		// Token: 0x0400001E RID: 30
		public GameObject ShortWallPrefab;

		// Token: 0x0400001F RID: 31
		public GameObject HatchPrefab;

		// Token: 0x04000020 RID: 32
		public GameObject FloorPrefab;

		// Token: 0x04000021 RID: 33
		public GameObject KitchenFloorPrefab;

		// Token: 0x04000022 RID: 34
		public GameObject OutsideFloorPrefab;

		// Token: 0x04000023 RID: 35
		public GameObject DoorPrefab;

		// Token: 0x04000024 RID: 36
		public GameObject DoorPrefabReversed;

		// Token: 0x04000025 RID: 37
		public GameObject ExternalDoorPrefab;

		// Token: 0x04000026 RID: 38
		public GameObject WindowPrefab;

		// Token: 0x04000027 RID: 39
		public GameObject KitchenWindowPrefab;

		// Token: 0x04000028 RID: 40
		public GameObject LegalDoorPrefab;

		// Token: 0x04000029 RID: 41
		public GameObject OfficeDoorPrefab;

		// Token: 0x0400002A RID: 42
		public GameObject TrophyDoorPrefab;

		// Token: 0x0400002B RID: 43
		public GameObject EmployeesOnlyDoorPrefab;

		// Token: 0x0400002C RID: 44
		public GameObject LightDoorPrefab;

		// Token: 0x0400002D RID: 45
		public GameObject MissingDoorPrefab;

		// Token: 0x0400002E RID: 46
		public GameObject FencePrefab;

		// Token: 0x0400002F RID: 47
		public Material DefaultWall;

		// Token: 0x04000030 RID: 48
		public Material DefaultFloor;

		// Token: 0x04000031 RID: 49
		public Material KitchenFloor;

		// Token: 0x04000032 RID: 50
		public GameObject GreenhouseDoorPrefab;

		// Token: 0x04000033 RID: 51
		public GameObject GarageDoorPrefab;

		// Token: 0x04000034 RID: 52
		public Dictionary<LayoutPrefabSet.MaterialType, Material> Materials;

		// Token: 0x02000114 RID: 276
		[Serializable]
		public struct MaterialType
		{
			// Token: 0x040004D2 RID: 1234
			public RoomType Room;

			// Token: 0x040004D3 RID: 1235
			public LayoutMaterialType Type;
		}
	}
}
