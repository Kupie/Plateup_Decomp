using System;
using System.Linq;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000014 RID: 20
	[Node.CreateNodeMenuAttribute("Conditions/Feature Count Even")]
	public class RequireFeatureCountEven : LayoutCondition
	{
		// Token: 0x06000067 RID: 103 RVA: 0x0000392C File Offset: 0x00001B2C
		protected override bool Test(LayoutBlueprint blueprint)
		{
			int num = blueprint.Features.Count((Feature f) => f.Type == this.Type);
			if (num % 2 == 0 != this.RequireEven)
			{
				throw new LayoutFailureException(string.Format("Found {0} wanted even {1} required {2}", num, this.RequireEven, this.Type));
			}
			return true;
		}

		// Token: 0x0400003A RID: 58
		public FeatureType Type;

		// Token: 0x0400003B RID: 59
		public bool RequireEven;
	}
}
