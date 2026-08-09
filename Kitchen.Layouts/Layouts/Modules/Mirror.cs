using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200002A RID: 42
	[Node.CreateNodeMenuAttribute("Mirror")]
	public class Mirror : LayoutModule
	{
		// Token: 0x0600009A RID: 154 RVA: 0x000049DC File Offset: 0x00002BDC
		public override void ActOn(LayoutBlueprint blueprint)
		{
			Mirror.<>c__DisplayClass1_0 CS$<>8__locals1;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.max = (this.IsVertical ? ((int)blueprint.GetBounds().max.y) : ((int)blueprint.GetBounds().max.x));
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in blueprint.Tiles.ToList<KeyValuePair<LayoutPosition, Room>>())
			{
				blueprint[this.<ActOn>g__mirror|1_0(keyValuePair.Key, ref CS$<>8__locals1)] = keyValuePair.Value;
			}
			for (int i = blueprint.Features.Count - 1; i >= 0; i--)
			{
				Feature feature = blueprint.Features[i];
				if (feature.Type != FeatureType.FrontDoor)
				{
					Feature feature2 = new Feature(feature);
					feature2.Tile1 = this.<ActOn>g__mirror|1_0(feature2.Tile1, ref CS$<>8__locals1);
					feature2.Tile2 = this.<ActOn>g__mirror|1_0(feature2.Tile2, ref CS$<>8__locals1);
					blueprint.Features.Add(feature2);
				}
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004B0C File Offset: 0x00002D0C
		[CompilerGenerated]
		private LayoutPosition <ActOn>g__mirror|1_0(LayoutPosition p, ref Mirror.<>c__DisplayClass1_0 A_2)
		{
			if (!this.IsVertical)
			{
				return new LayoutPosition(A_2.max + (A_2.max + 1 - p.x), p.y);
			}
			return new LayoutPosition(p.x, A_2.max + (A_2.max + 1 - p.y));
		}

		// Token: 0x0400005D RID: 93
		public bool IsVertical;
	}
}
