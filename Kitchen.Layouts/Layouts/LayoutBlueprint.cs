using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using MessagePack;
using UnityEngine;

namespace Kitchen.Layouts
{
	// Token: 0x02000009 RID: 9
	[MessagePackObject(false)]
	[Serializable]
	public class LayoutBlueprint
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00002425 File Offset: 0x00000625
		public LayoutBlueprint()
		{
			this.ID = 0;
			this.Tiles = new Dictionary<LayoutPosition, Room>();
			this.Features = new List<Feature>();
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000244A File Offset: 0x0000064A
		public static LayoutBlueprint New
		{
			get
			{
				return new LayoutBlueprint
				{
					ID = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue)
				};
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002468 File Offset: 0x00000668
		public static LayoutBlueprint Blank(int width, int height, RoomType type = RoomType.NoRoom)
		{
			LayoutBlueprint @new = LayoutBlueprint.New;
			int num = width / 2;
			int num2 = height / 2;
			Room room = new Room(type);
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					@new.Tiles.Add(new LayoutPosition(i - num, j - num2), room);
				}
			}
			return @new;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000024C8 File Offset: 0x000006C8
		public LayoutBlueprint(LayoutBlueprint source)
		{
			this.ID = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			if (source != null)
			{
				this.Tiles = new Dictionary<LayoutPosition, Room>();
				this.Features = new List<Feature>();
				foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in source.Tiles)
				{
					this.Tiles.Add(keyValuePair.Key, new Room(keyValuePair.Value));
				}
				using (List<Feature>.Enumerator enumerator2 = source.Features.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Feature feature = enumerator2.Current;
						this.Features.Add(new Feature(feature));
					}
					return;
				}
			}
			this.Tiles = new Dictionary<LayoutPosition, Room>();
			this.Features = new List<Feature>();
		}

		// Token: 0x17000004 RID: 4
		public Room this[int x, int y]
		{
			get
			{
				if (!this.Tiles.ContainsKey(new LayoutPosition(x, y)))
				{
					return Room.Null;
				}
				return this.Tiles[new LayoutPosition(x, y)];
			}
			set
			{
				this.Tiles[new LayoutPosition(x, y)] = value;
			}
		}

		// Token: 0x17000005 RID: 5
		public Room this[LayoutPosition pos]
		{
			get
			{
				if (!this.Tiles.ContainsKey(pos))
				{
					return Room.Null;
				}
				return this.Tiles[pos];
			}
			set
			{
				this.Tiles[pos] = value;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002640 File Offset: 0x00000840
		public Bounds GetBounds()
		{
			int num = int.MaxValue;
			int num2 = int.MinValue;
			int num3 = int.MaxValue;
			int num4 = int.MinValue;
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in this.Tiles)
			{
				if (keyValuePair.Key.x < num)
				{
					num = keyValuePair.Key.x;
				}
				if (keyValuePair.Key.y < num3)
				{
					num3 = keyValuePair.Key.y;
				}
				if (keyValuePair.Key.x > num2)
				{
					num2 = keyValuePair.Key.x;
				}
				if (keyValuePair.Key.y > num4)
				{
					num4 = keyValuePair.Key.y;
				}
			}
			return new Bounds(new Vector3((float)(num + num2) / 2f, (float)(num3 + num4) / 2f), new Vector3((float)(num2 - num), (float)(num4 - num3)));
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002744 File Offset: 0x00000944
		public Bounds GetWorldBounds()
		{
			Bounds bounds = this.GetBounds();
			bounds.center = new Vector3(bounds.center.x, bounds.center.z, bounds.center.y);
			bounds.size = new Vector3(bounds.size.x, 10f, bounds.size.y);
			return bounds;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000027B4 File Offset: 0x000009B4
		public HashSet<Room> ConnectedRooms(Room start)
		{
			HashSet<Room> hashSet = new HashSet<Room>();
			foreach (Feature feature in this.Features)
			{
				if (feature.Type.IsDoor())
				{
					if (this[feature.Tile1].ID == start.ID)
					{
						hashSet.Add(this[feature.Tile2]);
					}
					if (this[feature.Tile2].ID == start.ID)
					{
						hashSet.Add(this[feature.Tile1]);
					}
				}
			}
			return hashSet;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000286C File Offset: 0x00000A6C
		public HashSet<Room> AdjacentRooms(Room start)
		{
			HashSet<Room> hashSet = new HashSet<Room>();
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in this.Tiles)
			{
				if (keyValuePair.Value.ID == start.ID)
				{
					foreach (LayoutPosition layoutPosition in LayoutHelpers.Directions)
					{
						Room room = this[layoutPosition.x + keyValuePair.Key.x, layoutPosition.y + keyValuePair.Key.y];
						if (room.ID != Room.Null.ID && room.ID != start.ID)
						{
							hashSet.Add(room);
						}
					}
				}
			}
			return hashSet;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002974 File Offset: 0x00000B74
		public void SetRoom(Room current, Room next)
		{
			foreach (LayoutPosition layoutPosition in this.Tiles.Keys.ToArray<LayoutPosition>())
			{
				if (this.Tiles[layoutPosition].ID == current.ID)
				{
					this.Tiles[layoutPosition] = next;
				}
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000029CE File Offset: 0x00000BCE
		public HashSet<Room> Rooms()
		{
			return new HashSet<Room>(this.Tiles.Values);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000029E0 File Offset: 0x00000BE0
		public HashSet<LayoutPosition> TilesOfRoom(Room room)
		{
			return new HashSet<LayoutPosition>(from t in this.Tiles
				where t.Value.ID == room.ID
				select t.Key);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002A3A File Offset: 0x00000C3A
		public HashSet<LayoutPosition> TilesOfRoom(LayoutPosition tile)
		{
			return this.TilesOfRoom(this[tile]);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002A4C File Offset: 0x00000C4C
		public bool IsTileOpenSpace(LayoutPosition tile)
		{
			int room = this[tile].ID;
			return LayoutHelpers.AllNearby.All((LayoutPosition n) => this[tile + n].ID == room);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002A9C File Offset: 0x00000C9C
		public bool IsTileFlatWall(LayoutPosition tile)
		{
			int room = this[tile].ID;
			return LayoutHelpers.Directions.Count((LayoutPosition n) => this[tile + n].ID == room) == 3;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002AF0 File Offset: 0x00000CF0
		public bool IsTileAccessible(LayoutPosition tile)
		{
			return LayoutHelpers.Directions.Any((LayoutPosition n) => this.IsTileOpenSpace(tile + n));
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002B27 File Offset: 0x00000D27
		public bool HasFeature(LayoutPosition tile, FeatureType type = FeatureType.Generic)
		{
			return this.GetFeatures(tile, type).Any<Feature>();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002B38 File Offset: 0x00000D38
		public bool HasReachingFeature(LayoutPosition tile, LayoutPosition neighbour)
		{
			return this.GetFeatures(tile, FeatureType.Generic).Any((Feature e) => e.Type.IsReaching() && (e.Tile1 == neighbour || e.Tile2 == neighbour));
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002B6C File Offset: 0x00000D6C
		public bool HasFeature(LayoutPosition tile1, LayoutPosition tile2)
		{
			return this.GetFeatures(tile1, FeatureType.Generic).Any((Feature f) => f.Tile1 == tile2 || f.Tile2 == tile2);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002BA0 File Offset: 0x00000DA0
		public List<Feature> GetFeatures(LayoutPosition tile, FeatureType type = FeatureType.Generic)
		{
			return this.Features.Where((Feature f) => (f.Tile1 == tile || f.Tile2 == tile) && (type == FeatureType.Generic || f.Type == type)).ToList<Feature>();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002BE0 File Offset: 0x00000DE0
		public List<Feature> GetFeaturesBetweenTypes(RoomType type1, RoomType type2, FeatureType type = FeatureType.Generic)
		{
			return this.Features.Where((Feature f) => (type == FeatureType.Generic || f.Type == type) && ((this[f.Tile1].Type == type1 && this[f.Tile2].Type == type2) || (this[f.Tile2].Type == type1 && this[f.Tile1].Type == type2))).ToList<Feature>();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002C2C File Offset: 0x00000E2C
		public List<Feature> GetFeaturesBetweenRoomAndType(Room room, RoomType type2, FeatureType type = FeatureType.Generic)
		{
			return this.Features.Where((Feature f) => (type == FeatureType.Generic || f.Type == type) && ((this[f.Tile1].ID == room.ID && this[f.Tile2].Type == type2) || (this[f.Tile2].ID == room.ID && this[f.Tile1].Type == type2))).ToList<Feature>();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002C77 File Offset: 0x00000E77
		public ValueTuple<LayoutPosition, LayoutPosition> GetOrderedTiles(Feature feature, RoomType first_type)
		{
			if (this[feature.Tile1].Type == first_type)
			{
				return new ValueTuple<LayoutPosition, LayoutPosition>(feature.Tile1, feature.Tile2);
			}
			return new ValueTuple<LayoutPosition, LayoutPosition>(feature.Tile2, feature.Tile1);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002CB0 File Offset: 0x00000EB0
		public List<LayoutPosition> GetWalls(LayoutPosition tile)
		{
			int room = this[tile].ID;
			return (from d in LayoutHelpers.Directions
				where this[tile + d].ID != room
				select d + tile).ToList<LayoutPosition>();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002D14 File Offset: 0x00000F14
		public List<LayoutPosition> GetInternalWalls(LayoutPosition tile)
		{
			return this.GetWalls(tile).FindAll((LayoutPosition t) => LayoutHelpers.IsInside(this[t].Type, false));
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002D2E File Offset: 0x00000F2E
		public List<LayoutPosition> GetExternalWalls(LayoutPosition tile)
		{
			return this.GetWalls(tile).FindAll((LayoutPosition t) => !LayoutHelpers.IsInside(this[t].Type, false));
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002D48 File Offset: 0x00000F48
		public List<LayoutPosition> AdjacentInRoom(LayoutPosition tile)
		{
			int room = this[tile].ID;
			return (from d in LayoutHelpers.Directions
				where this[tile + d].ID == room
				select tile + d).ToList<LayoutPosition>();
		}

		// Token: 0x04000028 RID: 40
		[Key(0)]
		public int ID;

		// Token: 0x04000029 RID: 41
		[Key(1)]
		public Dictionary<LayoutPosition, Room> Tiles;

		// Token: 0x0400002A RID: 42
		[Key(2)]
		public List<Feature> Features;
	}
}
