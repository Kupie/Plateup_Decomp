using System;

namespace KitchenData
{
	// Token: 0x02000098 RID: 152
	public abstract class LocalisationSet<T> : GameDataObject, ILocalised where T : Localisation
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001AD RID: 429 RVA: 0x000088D6 File Offset: 0x00006AD6
		public int LocalisationID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001AE RID: 430
		public abstract LocalisationObject<T> LocalisationInfo { get; }

		// Token: 0x060001AF RID: 431 RVA: 0x000088DE File Offset: 0x00006ADE
		protected virtual void SetContext(LocalisationContext context)
		{
			context.CurrentSourceID = this.LocalisationID;
			context.CurrentSourceName = base.name;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000088F8 File Offset: 0x00006AF8
		public virtual void Export(LocalisationContext context)
		{
			this.SetContext(context);
			foreach (Locale locale in context.Locales)
			{
				this.LocalisationInfo.Get(locale).Export(context);
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00008964 File Offset: 0x00006B64
		public virtual void Import(LocalisationContext context)
		{
			this.SetContext(context);
		}
	}
}
