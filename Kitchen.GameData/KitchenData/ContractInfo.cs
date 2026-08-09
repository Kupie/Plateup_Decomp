using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000035 RID: 53
	public class ContractInfo : Localisation
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00004D8F File Offset: 0x00002F8F
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			context.Add("NAME", this.Name);
			context.Add("DESCRIPTION", this.Description);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004DBA File Offset: 0x00002FBA
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Name = context.Get("NAME");
			this.Description = context.Get("DESCRIPTION");
		}

		// Token: 0x04000144 RID: 324
		public string Name;

		// Token: 0x04000145 RID: 325
		[TextArea(7, 10)]
		public string Description;
	}
}
