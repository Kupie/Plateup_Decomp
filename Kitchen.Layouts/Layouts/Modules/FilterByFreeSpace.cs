using System;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200001D RID: 29
	[Node.CreateNodeMenuAttribute("Features/Filters/Free Space")]
	public class FilterByFreeSpace : LayoutModule
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00003FFC File Offset: 0x000021FC
		public override void ActOn(LayoutBlueprint blueprint)
		{
			blueprint.Features.RemoveAll((Feature f) => !blueprint.IsTileFlatWall(f.Tile1) || !blueprint.IsTileFlatWall(f.Tile2));
		}
	}
}
