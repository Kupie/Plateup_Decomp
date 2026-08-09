using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000039 RID: 57
	public class EffectInfo : Localisation
	{
		// Token: 0x0600008C RID: 140 RVA: 0x000051F8 File Offset: 0x000033F8
		public void SetIcon(string icon, bool is_good = true)
		{
			string text = (is_good ? "good" : "bad");
			this.Icon = "<sprite=\"Decoration Sprite\" name=\"" + icon + text + "\">";
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000522C File Offset: 0x0000342C
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			context.Add("ICON", this.Icon);
			context.Add("NAME", this.Name);
			context.Add("DESCRIPTION", this.Description);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005268 File Offset: 0x00003468
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Icon = context.Get("ICON");
			this.Name = context.Get("NAME");
			this.Description = context.Get("DESCRIPTION");
		}

		// Token: 0x04000149 RID: 329
		public string Icon;

		// Token: 0x0400014A RID: 330
		public string Name;

		// Token: 0x0400014B RID: 331
		[TextArea(7, 10)]
		public string Description;
	}
}
