using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000020 RID: 32
	[Node.CreateNodeMenuAttribute("Features/Filters/Opposite Pair")]
	public class FilterOppositePair : LayoutModule
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00004124 File Offset: 0x00002324
		public override void ActOn(LayoutBlueprint blueprint)
		{
			foreach (Feature feature in blueprint.Features.OrderBy((Feature f) => global::UnityEngine.Random.value).ToList<Feature>())
			{
				foreach (Feature feature2 in blueprint.Features)
				{
					int id = blueprint[feature.Tile1.x, feature.Tile1.y].ID;
					int id2 = blueprint[feature.Tile2.x, feature.Tile2.y].ID;
					int id3 = blueprint[feature2.Tile1.x, feature2.Tile1.y].ID;
					int id4 = blueprint[feature2.Tile2.x, feature2.Tile2.y].ID;
					if (id != Room.Null.ID && id2 != Room.Null.ID && id3 != Room.Null.ID && id4 != Room.Null.ID && (id != id3 || id2 != id4) && (id == id3 || id == id4 || id2 == id3 || id2 == id4) && feature.Tile2.x - feature.Tile1.x == feature2.Tile2.x - feature2.Tile1.x && feature.Tile2.y - feature.Tile1.y == feature2.Tile2.y - feature2.Tile1.y && (feature.Tile1.x == feature2.Tile1.x || feature.Tile1.y == feature2.Tile1.y))
					{
						blueprint.Features = new List<Feature> { feature, feature2 };
						return;
					}
				}
			}
		}
	}
}
