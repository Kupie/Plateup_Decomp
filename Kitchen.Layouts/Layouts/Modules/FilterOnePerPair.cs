using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200001F RID: 31
	[Node.CreateNodeMenuAttribute("Features/Filters/One Per Room Pair")]
	public class FilterOnePerPair : LayoutModule
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00004084 File Offset: 0x00002284
		public override void ActOn(LayoutBlueprint blueprint)
		{
			List<ValueTuple<int, int>> pairs = blueprint.Rooms().SelectMany((Room r) => from r2 in blueprint.Rooms()
				where r.ID < r2.ID
				select new ValueTuple<int, int>(r.ID, r2.ID)).ToList<ValueTuple<int, int>>();
			List<Feature> list = blueprint.Features.OrderBy((Feature r) => global::UnityEngine.Random.value).ToList<Feature>();
			list.RemoveAll(delegate(Feature x)
			{
				ValueTuple<int, int> valueTuple = new ValueTuple<int, int>(Mathf.Min(blueprint[x.Tile1].ID, blueprint[x.Tile2].ID), Mathf.Max(blueprint[x.Tile1].ID, blueprint[x.Tile2].ID));
				if (pairs.Contains(valueTuple))
				{
					pairs.Remove(valueTuple);
					return false;
				}
				return true;
			});
			blueprint.Features = list;
		}
	}
}
