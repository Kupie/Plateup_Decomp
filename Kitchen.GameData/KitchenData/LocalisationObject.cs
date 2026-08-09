using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200003D RID: 61
	public class LocalisationObject<T> where T : Localisation
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00005563 File Offset: 0x00003763
		public LocalisationObject()
		{
			this.Dictionary = new Dictionary<Locale, T>();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005578 File Offset: 0x00003778
		public void Add(Locale l, T v)
		{
			if (this.Dictionary == null)
			{
				this.Dictionary = new Dictionary<Locale, T>();
			}
			if (this.Has(l))
			{
				Debug.LogError(string.Format("Overwriting {0} {1}", v.Parent.name, l));
			}
			this.Dictionary[l] = v;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000055D3 File Offset: 0x000037D3
		public List<Locale> GetLocales()
		{
			return this.Dictionary.Keys.ToList<Locale>();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000055E8 File Offset: 0x000037E8
		public bool Has(Locale l)
		{
			T t;
			return this.Dictionary.TryGetValue(l, out t) && t != null;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005614 File Offset: 0x00003814
		public T Get(Locale l = Locale.Default)
		{
			if (l == Locale.Default)
			{
				l = Localisation.CurrentLocale;
			}
			T t;
			if (this.Dictionary.TryGetValue(l, out t) && t != null)
			{
				if (t.Locale != l)
				{
					Debug.LogWarning("Had to fix locale");
					t.Locale = l;
				}
				return t;
			}
			T t2;
			if (this.Dictionary.TryGetValue(Localisation.FallbackLocale, out t2))
			{
				return t2;
			}
			return default(T);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00005690 File Offset: 0x00003890
		public bool ContainsNulls()
		{
			using (Dictionary<Locale, T>.ValueCollection.Enumerator enumerator = this.Dictionary.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == null)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04000151 RID: 337
		[OdinSerialize]
		private Dictionary<Locale, T> Dictionary;
	}
}
