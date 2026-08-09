using System;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004ED RID: 1261
	public class LocalePreference : Preference<Locale>
	{
		// Token: 0x06000EC1 RID: 3777 RVA: 0x0003F230 File Offset: 0x0003D430
		public LocalePreference(Pref key, Action<Locale> action = null)
			: base(key, Locale.Default, action)
		{
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0003F23B File Offset: 0x0003D43B
		public override void Save()
		{
			PlayerPrefs.SetString(base.Key, this.SaveAsString());
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0003F254 File Offset: 0x0003D454
		public override void Load()
		{
			if (PlayerPrefs.HasKey(base.Key))
			{
				string @string = PlayerPrefs.GetString(base.Key);
				this.LoadFromString(@string);
				return;
			}
			base.Value = this.Default;
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0003F298 File Offset: 0x0003D498
		public override string SaveAsString()
		{
			return base.Value.ToString();
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0003F2B9 File Offset: 0x0003D4B9
		public override void LoadFromString(string value)
		{
			if (Enum.IsDefined(typeof(Locale), value))
			{
				base.Value = (Locale)Enum.Parse(typeof(Locale), value);
				return;
			}
			base.Value = this.Default;
		}
	}
}
