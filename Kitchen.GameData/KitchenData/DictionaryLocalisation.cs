using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000091 RID: 145
	[CreateAssetMenu(fileName = "Dictionary Localisation", menuName = "Kitchen/Localisation/Dictionary")]
	public class DictionaryLocalisation : LocalisationSet<DictionaryInfo>
	{
		// Token: 0x06000167 RID: 359 RVA: 0x00007E1C File Offset: 0x0000601C
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00007E1E File Offset: 0x0000601E
		public override LocalisationObject<DictionaryInfo> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x1700003F RID: 63
		public virtual string this[string i]
		{
			get
			{
				string text;
				if (this.Text.TryGetValue(i, out text))
				{
					return text;
				}
				return i;
			}
		}

		// Token: 0x17000040 RID: 64
		public string this[string key, params object[] args]
		{
			get
			{
				return string.Format(this[key], args);
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00007E58 File Offset: 0x00006058
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			DictionaryInfo dictionaryInfo = this.Info.Get(locale);
			if (dictionaryInfo == null)
			{
				return false;
			}
			this.Text = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> keyValuePair in dictionaryInfo.Text)
			{
				this.Text.Add(keyValuePair.Key, subs.Parse(keyValuePair.Value));
			}
			return true;
		}

		// Token: 0x040002FF RID: 767
		[OdinSerialize]
		public LocalisationObject<DictionaryInfo> Info;

		// Token: 0x04000300 RID: 768
		[HideInInspector]
		[NonSerialized]
		public Dictionary<string, string> Text;
	}
}
