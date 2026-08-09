using System;

namespace KitchenData
{
	// Token: 0x02000041 RID: 65
	public class ProcessInfo : Localisation
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0000594C File Offset: 0x00003B4C
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			context.Add("NAME", this.Name);
			context.Add("ICON", this.Icon);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005977 File Offset: 0x00003B77
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Name = context.Get("NAME");
			this.Icon = context.Get("ICON");
		}

		// Token: 0x04000154 RID: 340
		public string Name;

		// Token: 0x04000155 RID: 341
		public string Icon;
	}
}
