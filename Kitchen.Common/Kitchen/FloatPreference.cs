using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004F0 RID: 1264
	public class FloatPreference : Preference<float>
	{
		// Token: 0x06000ED0 RID: 3792 RVA: 0x0003F43A File Offset: 0x0003D63A
		public FloatPreference(Pref key, float default_value, Action<float> action = null)
			: base(key, default_value, action)
		{
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0003F445 File Offset: 0x0003D645
		public override void Save()
		{
			PlayerPrefs.SetFloat(base.Key, base.Value);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0003F45D File Offset: 0x0003D65D
		public override void Load()
		{
			if (PlayerPrefs.HasKey(base.Key))
			{
				base.Value = PlayerPrefs.GetFloat(base.Key);
				return;
			}
			base.Value = this.Default;
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0003F494 File Offset: 0x0003D694
		public override string SaveAsString()
		{
			return base.Value.ToString();
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0003F4B0 File Offset: 0x0003D6B0
		public override void LoadFromString(string value)
		{
			float num;
			if (!float.TryParse(value, out num))
			{
				base.Value = 0f;
				return;
			}
			base.Value = num;
		}
	}
}
