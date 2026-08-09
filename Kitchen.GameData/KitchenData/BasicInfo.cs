using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000034 RID: 52
	public class BasicInfo : Localisation
	{
		// Token: 0x0600007C RID: 124 RVA: 0x00004D31 File Offset: 0x00002F31
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			context.Add("NAME", this.Name);
			context.Add("DESCRIPTION", this.Description);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004D5C File Offset: 0x00002F5C
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Name = context.Get("NAME");
			this.Description = context.Get("DESCRIPTION");
		}

		// Token: 0x04000142 RID: 322
		public string Name;

		// Token: 0x04000143 RID: 323
		[TextArea(7, 10)]
		public string Description;
	}
}
