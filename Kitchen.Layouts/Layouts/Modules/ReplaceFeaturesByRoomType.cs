using System;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000024 RID: 36
	[Node.CreateNodeMenuAttribute("Features/Replace Features By Room Type")]
	public class ReplaceFeaturesByRoomType : LayoutModule
	{
		// Token: 0x06000089 RID: 137 RVA: 0x000045D0 File Offset: 0x000027D0
		public override void ActOn(LayoutBlueprint blueprint)
		{
			blueprint.Features.ForEach(delegate(Feature f)
			{
				if ((blueprint.Tiles[f.Tile1].Type == this.MatchingType1 && blueprint.Tiles[f.Tile2].Type == this.MatchingType2) || (blueprint.Tiles[f.Tile2].Type == this.MatchingType1 && blueprint.Tiles[f.Tile1].Type == this.MatchingType2))
				{
					f.Type = this.SetToFeature;
				}
			});
		}

		// Token: 0x04000055 RID: 85
		public FeatureType SetToFeature;

		// Token: 0x04000056 RID: 86
		public RoomType MatchingType1;

		// Token: 0x04000057 RID: 87
		public RoomType MatchingType2;
	}
}
