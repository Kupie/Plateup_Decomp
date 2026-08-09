using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200001B RID: 27
	[Node.CreateNodeMenuAttribute("Create Front Door")]
	public class CreateFrontDoor : LayoutModule
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00003E14 File Offset: 0x00002014
		public override void ActOn(LayoutBlueprint blueprint)
		{
			if (blueprint.Tiles.Count == 0)
			{
				return;
			}
			Bounds bounds = blueprint.GetBounds();
			float min_y = bounds.min.y;
			List<KeyValuePair<LayoutPosition, Room>> list = blueprint.Tiles.Where((KeyValuePair<LayoutPosition, Room> t) => Math.Abs((float)t.Key.y - min_y) < 0.05f && t.Value.Type == this.Type && (!this.ForceFirstHalf || (float)t.Key.x < bounds.center.x)).ToList<KeyValuePair<LayoutPosition, Room>>();
			if (!list.Any<KeyValuePair<LayoutPosition, Room>>())
			{
				throw new ModuleException("No suitable front door");
			}
			LayoutPosition key = list[global::UnityEngine.Random.Range(0, list.Count)].Key;
			LayoutPosition layoutPosition = new LayoutPosition(key.x, key.y - 1);
			blueprint.Features.Add(new Feature(key, layoutPosition, FeatureType.FrontDoor));
		}

		// Token: 0x0400004A RID: 74
		public RoomType Type;

		// Token: 0x0400004B RID: 75
		public bool ForceFirstHalf;
	}
}
