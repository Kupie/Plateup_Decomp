using System;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200001E RID: 30
	[Node.CreateNodeMenuAttribute("Features/Filters/By Room")]
	public class FilterByRoom : LayoutModule
	{
		// Token: 0x0600007D RID: 125 RVA: 0x0000403C File Offset: 0x0000223C
		public override void ActOn(LayoutBlueprint blueprint)
		{
			blueprint.Features.RemoveAll((Feature f) => this.RemoveMode != ((blueprint[f.Tile1].Type != this.Type1 || (blueprint[f.Tile2].Type != this.Type2 && this.FilterSecond)) && ((blueprint[f.Tile1].Type != this.Type2 && this.FilterSecond) || blueprint[f.Tile2].Type != this.Type1)));
		}

		// Token: 0x0400004C RID: 76
		public bool RemoveMode;

		// Token: 0x0400004D RID: 77
		public RoomType Type1;

		// Token: 0x0400004E RID: 78
		public bool FilterSecond;

		// Token: 0x0400004F RID: 79
		public RoomType Type2;
	}
}
