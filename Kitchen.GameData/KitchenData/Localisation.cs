using System;

namespace KitchenData
{
	// Token: 0x0200003C RID: 60
	public abstract class Localisation : ChildDataObject
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00005538 File Offset: 0x00003738
		protected virtual void SetContext(LocalisationContext context)
		{
			context.CurrentLocale = this.Locale;
		}

		// Token: 0x06000097 RID: 151
		public abstract void Export(LocalisationContext context);

		// Token: 0x06000098 RID: 152
		public abstract void Import(LocalisationContext context);

		// Token: 0x0400014E RID: 334
		public static Locale CurrentLocale = Locale.English;

		// Token: 0x0400014F RID: 335
		public static Locale FallbackLocale = Locale.English;

		// Token: 0x04000150 RID: 336
		public Locale Locale = Locale.English;
	}
}
