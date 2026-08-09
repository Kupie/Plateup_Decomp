using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000026 RID: 38
	[Node.CreateNodeMenuAttribute("Fully Connect")]
	public class FullyConnect : LayoutModule
	{
		// Token: 0x0600008E RID: 142 RVA: 0x00004644 File Offset: 0x00002844
		public override void ActOn(LayoutBlueprint blueprint)
		{
			FullyConnect.<>c__DisplayClass2_0 CS$<>8__locals1 = new FullyConnect.<>c__DisplayClass2_0();
			CS$<>8__locals1.blueprint = blueprint;
			CS$<>8__locals1.<>4__this = this;
			HashSet<Room> hashSet = CS$<>8__locals1.blueprint.Rooms();
			CS$<>8__locals1.room_connections = hashSet.ToDictionary((Room r) => r, (Room r) => new HashSet<Feature>(CS$<>8__locals1.blueprint.Tiles.SelectMany((KeyValuePair<LayoutPosition, Room> t) => from d in LayoutHelpers.Directions
				select new LayoutPosition(d.x + t.Key.x, d.y + t.Key.y) into d
				where CS$<>8__locals1.blueprint[d].ID != t.Value.ID && CS$<>8__locals1.blueprint[d].ID == r.ID
				select new Feature(t.Key, d, FeatureType.Generic))));
			CS$<>8__locals1.room_adjacency = hashSet.ToDictionary((Room r) => r, delegate(Room r)
			{
				IEnumerable<Feature> enumerable = CS$<>8__locals1.room_connections[r];
				Func<Feature, Room> func;
				if ((func = CS$<>8__locals1.<>9__10) == null)
				{
					func = (CS$<>8__locals1.<>9__10 = (Feature c) => CS$<>8__locals1.blueprint[c.Tile2]);
				}
				return new HashSet<Room>(enumerable.Select(func));
			});
			CS$<>8__locals1.unconnected_rooms = new HashSet<Room>(hashSet);
			CS$<>8__locals1.added_connections = new List<FullyConnect.ConnectPair>();
			Room room = hashSet.First((Room r) => r.Type == CS$<>8__locals1.<>4__this.BaseRoom);
			CS$<>8__locals1.<ActOn>g__connect_from|4(room);
			using (List<FullyConnect.ConnectPair>.Enumerator enumerator = CS$<>8__locals1.added_connections.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					FullyConnect.ConnectPair connection = enumerator.Current;
					List<Feature> list = CS$<>8__locals1.room_connections[connection.Room1].Where((Feature p) => CS$<>8__locals1.blueprint[p.Tile2].ID == connection.Room2.ID).ToList<Feature>();
					Feature feature = list[global::UnityEngine.Random.Range(0, list.Count)];
					CS$<>8__locals1.blueprint.Features.Add(new Feature(feature.Tile1, feature.Tile2, FeatureType.Door));
				}
			}
		}

		// Token: 0x04000059 RID: 89
		public RoomType BaseRoom;

		// Token: 0x0200005E RID: 94
		private struct ConnectPair
		{
			// Token: 0x06000122 RID: 290 RVA: 0x0000681A File Offset: 0x00004A1A
			public ConnectPair(Room room1, Room room2)
			{
				this.Room1 = room1;
				this.Room2 = room2;
			}

			// Token: 0x040000D2 RID: 210
			public Room Room1;

			// Token: 0x040000D3 RID: 211
			public Room Room2;
		}
	}
}
