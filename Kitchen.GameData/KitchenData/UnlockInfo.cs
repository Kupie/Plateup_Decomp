using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000048 RID: 72
	public class UnlockInfo : Localisation
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00005EAC File Offset: 0x000040AC
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			context.Add("NAME", this.Name);
			context.Add("DESCRIPTION", this.Description);
			context.Add("FLAVOUR", this.FlavourText);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005EE8 File Offset: 0x000040E8
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Name = context.Get("NAME");
			this.Description = context.Get("DESCRIPTION");
			this.FlavourText = context.Get("FLAVOUR");
		}

		// Token: 0x0400015B RID: 347
		public string Name;

		// Token: 0x0400015C RID: 348
		[TextArea(7, 10)]
		public string FlavourText;

		// Token: 0x0400015D RID: 349
		[TextArea(7, 10)]
		public string Description;
	}
}
