using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004EF RID: 1263
	public class IntPreference : Preference<int>
	{
		// Token: 0x06000ECB RID: 3787 RVA: 0x0003F39D File Offset: 0x0003D59D
		public IntPreference(Pref key, int default_value, Action<int> action = null)
			: base(key, default_value, action)
		{
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x0003F3A8 File Offset: 0x0003D5A8
		public override void Save()
		{
			PlayerPrefs.SetInt(base.Key, base.Value);
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x0003F3C0 File Offset: 0x0003D5C0
		public override void Load()
		{
			if (PlayerPrefs.HasKey(base.Key))
			{
				base.Value = PlayerPrefs.GetInt(base.Key);
				return;
			}
			base.Value = this.Default;
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x0003F3F8 File Offset: 0x0003D5F8
		public override string SaveAsString()
		{
			return base.Value.ToString();
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0003F414 File Offset: 0x0003D614
		public override void LoadFromString(string value)
		{
			int num;
			if (!int.TryParse(value, out num))
			{
				base.Value = 0;
				return;
			}
			base.Value = num;
		}
	}
}
