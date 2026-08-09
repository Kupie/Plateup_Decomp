using System;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000023 RID: 35
	[Node.CreateNodeMenuAttribute("Features/Move Feature In Direction")]
	public class MoveFeatureInDirection : LayoutModule
	{
		// Token: 0x06000087 RID: 135 RVA: 0x000044C8 File Offset: 0x000026C8
		public override void ActOn(LayoutBlueprint blueprint)
		{
			LayoutPosition layoutPosition = new LayoutPosition(this.OffsetX, this.OffsetY);
			foreach (Feature feature in blueprint.Features)
			{
				LayoutPosition layoutPosition2 = feature.Tile1;
				LayoutPosition layoutPosition3 = feature.Tile2;
				int id = blueprint[feature.Tile1].ID;
				int id2 = blueprint[feature.Tile2].ID;
				for (int i = 0; i < this.MaxSteps; i++)
				{
					layoutPosition2 += layoutPosition;
					layoutPosition3 += layoutPosition;
					int id3 = blueprint[layoutPosition2].ID;
					int id4 = blueprint[layoutPosition3].ID;
					if (id3 != id || id4 != id2)
					{
						break;
					}
					feature.Tile1 = layoutPosition2;
					feature.Tile2 = layoutPosition3;
				}
			}
		}

		// Token: 0x04000052 RID: 82
		public int OffsetX;

		// Token: 0x04000053 RID: 83
		public int OffsetY;

		// Token: 0x04000054 RID: 84
		public int MaxSteps = 3;
	}
}
