using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200002D RID: 45
	[Node.CreateNodeMenuAttribute("Recentre Layout")]
	public class RecentreLayout : LayoutModule
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00004E68 File Offset: 0x00003068
		public override void ActOn(LayoutBlueprint blueprint)
		{
			if (blueprint.Tiles.Count == 0)
			{
				return;
			}
			Dictionary<LayoutPosition, Room> tiles = blueprint.Tiles;
			Vector2 min = new Vector2((float)tiles.Select((KeyValuePair<LayoutPosition, Room> r) => r.Key.x).Min(), (float)tiles.Select((KeyValuePair<LayoutPosition, Room> r) => r.Key.y).Min());
			Vector2 vector = new Vector2((float)tiles.Select((KeyValuePair<LayoutPosition, Room> r) => r.Key.x).Max(), (float)tiles.Select((KeyValuePair<LayoutPosition, Room> r) => r.Key.y).Max());
			Vector2 new_min = -(vector - min) / 2f;
			new_min = new Vector2((float)Mathf.FloorToInt(new_min.x), (float)Mathf.FloorToInt(new_min.y));
			blueprint.Tiles = tiles.ToDictionary((KeyValuePair<LayoutPosition, Room> r) => base.<ActOn>g__translate|4(r.Key), (KeyValuePair<LayoutPosition, Room> r) => r.Value);
			blueprint.Features = blueprint.Features.Select((Feature f) => new Feature(base.<ActOn>g__translate|4(f.Tile1), base.<ActOn>g__translate|4(f.Tile2), f.Type)).ToList<Feature>();
		}
	}
}
