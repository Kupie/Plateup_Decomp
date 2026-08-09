using System;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200007A RID: 122
	public abstract class LocalisedGameDataObject<T> : GameDataObject, ILocalised where T : Localisation
	{
		// Token: 0x06000128 RID: 296 RVA: 0x00007226 File Offset: 0x00005426
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			this.Localisation = this.Info.Get(locale);
			if (this.Localisation == null)
			{
				return false;
			}
			this.ProcessLocalisation(subs);
			return true;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007261 File Offset: 0x00005461
		protected virtual void ProcessLocalisation(StringSubstitutor subs)
		{
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007264 File Offset: 0x00005464
		public virtual void Export(LocalisationContext context)
		{
			context.CurrentSourceID = this.ID;
			context.CurrentSourceName = base.name;
			foreach (Locale locale in context.Locales)
			{
				T t = this.Info.Get(locale);
				if (t != null)
				{
					t.Export(context);
				}
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000072F0 File Offset: 0x000054F0
		public virtual void Import(LocalisationContext context)
		{
		}

		// Token: 0x04000279 RID: 633
		[OdinSerialize]
		public LocalisationObject<T> Info;

		// Token: 0x0400027A RID: 634
		[HideInInspector]
		[NonSerialized]
		public T Localisation;
	}
}
