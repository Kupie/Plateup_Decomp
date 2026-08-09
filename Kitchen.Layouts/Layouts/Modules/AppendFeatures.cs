using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000019 RID: 25
	[Node.CreateNodeMenuAttribute("Features/Append Features")]
	public class AppendFeatures : LayoutModule
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00003BCC File Offset: 0x00001DCC
		public override void ActOn(LayoutBlueprint blueprint)
		{
			List<LayoutBlueprint> list;
			if (base.TryGetInput<LayoutBlueprint>("AppendFrom", out list))
			{
				Func<Feature, bool> <>9__0;
				foreach (LayoutBlueprint layoutBlueprint in list)
				{
					List<Feature> features = blueprint.Features;
					IEnumerable<Feature> features2 = layoutBlueprint.Features;
					Func<Feature, bool> func;
					if ((func = <>9__0) == null)
					{
						func = (<>9__0 = (Feature f) => !blueprint.HasFeature(f.Tile1, f.Tile2));
					}
					features.AddRange(features2.Where(func));
				}
			}
		}

		// Token: 0x04000048 RID: 72
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public LayoutGraphConnection AppendFrom;
	}
}
