using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000022 RID: 34
	[Node.CreateNodeMenuAttribute("Features/Find All Connections")]
	public class FindAllFeatures : LayoutModule
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00004404 File Offset: 0x00002604
		public override void ActOn(LayoutBlueprint blueprint)
		{
			foreach (Feature feature in new List<Feature>(blueprint.Tiles.SelectMany((KeyValuePair<LayoutPosition, Room> t) => from d in LayoutHelpers.Directions
				select new LayoutPosition(d.x + t.Key.x, d.y + t.Key.y) into d
				where blueprint[d].ID != t.Value.ID
				select new Feature(t.Key, d, FeatureType.Generic))).OrderBy((Feature t) => t.Tile1.x * 1000 + t.Tile2.y))
			{
				blueprint.Features.Add(new Feature(feature.Tile1, feature.Tile2, this.Feature));
			}
		}

		// Token: 0x04000051 RID: 81
		public FeatureType Feature;
	}
}
