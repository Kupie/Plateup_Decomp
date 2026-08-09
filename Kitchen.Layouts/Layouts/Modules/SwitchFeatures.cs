using System;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000025 RID: 37
	[Node.CreateNodeMenuAttribute("Features/Switch Features")]
	public class SwitchFeatures : LayoutModule
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00004615 File Offset: 0x00002815
		public override void ActOn(LayoutBlueprint blueprint)
		{
			blueprint.Features.ForEach(delegate(Feature f)
			{
				f.Type = this.SetToFeature;
			});
		}

		// Token: 0x04000058 RID: 88
		public FeatureType SetToFeature;
	}
}
