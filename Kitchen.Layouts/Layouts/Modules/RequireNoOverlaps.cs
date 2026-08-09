using System;
using System.Collections.Generic;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000016 RID: 22
	[Node.CreateNodeMenuAttribute("Conditions/No Overlaps")]
	public class RequireNoOverlaps : LayoutCondition
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00003A18 File Offset: 0x00001C18
		protected override bool Test(LayoutBlueprint blueprint)
		{
			HashSet<LayoutPosition> hashSet = new HashSet<LayoutPosition>();
			foreach (Feature feature in blueprint.Features)
			{
				if (hashSet.Contains(feature.Tile1))
				{
					return false;
				}
				if (hashSet.Contains(feature.Tile2))
				{
					return false;
				}
				hashSet.Add(feature.Tile1);
				hashSet.Add(feature.Tile2);
			}
			return true;
		}
	}
}
