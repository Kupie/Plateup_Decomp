using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000A9 RID: 169
	public class ResearchLocalisation : Localisation
	{
		// Token: 0x060001DC RID: 476 RVA: 0x00009138 File Offset: 0x00007338
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			context.Add("NAME", this.Name);
			context.Add("DESCRIPTION", this.Description);
			context.Add("FLAVOUR", this.FlavourText);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00009174 File Offset: 0x00007374
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Name = context.Get("NAME");
			this.Description = context.Get("DESCRIPTION");
			this.FlavourText = context.Get("FLAVOUR");
		}

		// Token: 0x04000371 RID: 881
		public string Name;

		// Token: 0x04000372 RID: 882
		[TextArea(7, 10)]
		public string FlavourText;

		// Token: 0x04000373 RID: 883
		[TextArea(7, 10)]
		public string Description;
	}
}
