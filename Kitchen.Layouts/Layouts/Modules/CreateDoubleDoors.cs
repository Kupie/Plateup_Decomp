using System;
using System.Collections.Generic;
using Kitchen.Layouts.Features;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200001A RID: 26
	[Node.CreateNodeMenuAttribute("Create Double Doors")]
	public class CreateDoubleDoors : LayoutModule
	{
		// Token: 0x06000075 RID: 117 RVA: 0x00003C74 File Offset: 0x00001E74
		public override void ActOn(LayoutBlueprint blueprint)
		{
			if (blueprint.Tiles.Count == 0)
			{
				return;
			}
			foreach (Feature feature in blueprint.Features)
			{
				if (feature.Type == FeatureType.Door && feature.Tile1.y == this.OffsetY)
				{
					foreach (Feature feature2 in blueprint.Features)
					{
						if (((feature.Tile1.x == feature2.Tile1.x && feature.Tile2.x == feature2.Tile2.x) || (feature.Tile2.x == feature2.Tile1.x && feature.Tile1.x == feature2.Tile2.x)) && Mathf.Abs(feature.Tile1.y - feature2.Tile2.y) <= 1)
						{
							blueprint.Features = new List<Feature>
							{
								new Feature(feature.Tile1, feature.Tile2, FeatureType.Door),
								new Feature(feature2.Tile1, feature2.Tile2, FeatureType.DoorReversed)
							};
							return;
						}
					}
				}
			}
		}

		// Token: 0x04000049 RID: 73
		public int OffsetY;
	}
}
