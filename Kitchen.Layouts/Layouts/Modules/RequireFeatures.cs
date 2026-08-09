using System;
using System.Linq;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000015 RID: 21
	[Node.CreateNodeMenuAttribute("Conditions/Feature Count")]
	public class RequireFeatures : LayoutCondition
	{
		// Token: 0x0600006A RID: 106 RVA: 0x000039A4 File Offset: 0x00001BA4
		protected override bool Test(LayoutBlueprint blueprint)
		{
			int num = blueprint.Features.Count((Feature f) => f.Type == this.Type);
			if (num < this.Minimum)
			{
				throw new LayoutFailureException(string.Format("Found {0} of {1} required {2}", num, this.Minimum, this.Type));
			}
			return true;
		}

		// Token: 0x0400003C RID: 60
		public FeatureType Type;

		// Token: 0x0400003D RID: 61
		public int Minimum;
	}
}
