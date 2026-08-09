using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200001C RID: 28
	[Node.CreateNodeMenuAttribute("Features/Filters/Adjacent Pair")]
	public class FilterAdjacentPair : LayoutModule
	{
		// Token: 0x06000079 RID: 121 RVA: 0x00003EDC File Offset: 0x000020DC
		public override void ActOn(LayoutBlueprint blueprint)
		{
			using (List<Feature>.Enumerator enumerator = blueprint.Features.OrderBy((Feature f) => global::UnityEngine.Random.value).ToList<Feature>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Feature f1 = enumerator.Current;
					using (List<Feature>.Enumerator enumerator2 = blueprint.Features.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Feature f2 = enumerator2.Current;
							if (LayoutHelpers.Directions.Any((LayoutPosition d) => (f2.Tile1 == f1.Tile1 + d && f2.Tile2 == f1.Tile2 + d) || (f2.Tile2 == f1.Tile1 + d && f2.Tile1 == f1.Tile2 + d)))
							{
								blueprint.Features = new List<Feature> { f1, f2 };
								return;
							}
						}
					}
				}
			}
		}
	}
}
