using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004EE RID: 1262
	public class BoolPreference : Preference<bool>
	{
		// Token: 0x06000EC6 RID: 3782 RVA: 0x0003F2F5 File Offset: 0x0003D4F5
		public BoolPreference(Pref key, bool default_value, Action<bool> action = null)
			: base(key, default_value, action)
		{
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0003F300 File Offset: 0x0003D500
		public override void Save()
		{
			PlayerPrefs.SetInt(base.Key, base.Value ? 1 : 0);
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0003F31E File Offset: 0x0003D51E
		public override void Load()
		{
			if (PlayerPrefs.HasKey(base.Key))
			{
				base.Value = (float)PlayerPrefs.GetInt(base.Key) > 0.5f;
				return;
			}
			base.Value = this.Default;
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0003F35D File Offset: 0x0003D55D
		public override string SaveAsString()
		{
			if (!base.Value)
			{
				return "0";
			}
			return "1";
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0003F374 File Offset: 0x0003D574
		public override void LoadFromString(string value)
		{
			int num;
			if (!int.TryParse(value, out num))
			{
				base.Value = false;
				return;
			}
			base.Value = num != 0;
		}
	}
}
