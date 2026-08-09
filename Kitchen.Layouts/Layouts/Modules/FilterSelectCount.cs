using System;
using System.Linq;
using Kitchen.Layouts.Features;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000021 RID: 33
	[Node.CreateNodeMenuAttribute("Features/Filters/Count")]
	public class FilterSelectCount : LayoutModule
	{
		// Token: 0x06000083 RID: 131 RVA: 0x000043A8 File Offset: 0x000025A8
		public override void ActOn(LayoutBlueprint blueprint)
		{
			blueprint.Features = blueprint.Features.OrderBy((Feature r) => global::UnityEngine.Random.value).Take(this.Count).ToList<Feature>();
		}

		// Token: 0x04000050 RID: 80
		public int Count = 1;
	}
}
