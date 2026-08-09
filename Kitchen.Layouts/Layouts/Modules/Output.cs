using System;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000037 RID: 55
	[Node.CreateNodeMenuAttribute("Output")]
	public class Output : LayoutModule
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00005AD8 File Offset: 0x00003CD8
		public override void ActOn(LayoutBlueprint blueprint)
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005ADA File Offset: 0x00003CDA
		public LayoutBlueprint GetResult()
		{
			base.UpdateAll();
			return this.Result;
		}
	}
}
