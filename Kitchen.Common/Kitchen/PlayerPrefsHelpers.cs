using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004D8 RID: 1240
	public static class PlayerPrefsHelpers
	{
		// Token: 0x06000E54 RID: 3668 RVA: 0x0003DC79 File Offset: 0x0003BE79
		public static void SetBool(string key, bool value)
		{
			PlayerPrefs.SetInt(key, value ? 1 : 0);
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0003DC88 File Offset: 0x0003BE88
		public static bool GetBool(string key)
		{
			return (float)PlayerPrefs.GetInt(key) > 0.5f;
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x0003DC98 File Offset: 0x0003BE98
		public static bool Require(string key, out bool result)
		{
			result = false;
			if (!PlayerPrefs.HasKey(key))
			{
				return false;
			}
			result = PlayerPrefsHelpers.GetBool(key);
			return true;
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0003DCB0 File Offset: 0x0003BEB0
		public static bool Require(string key, out int result)
		{
			result = 0;
			if (!PlayerPrefs.HasKey(key))
			{
				return false;
			}
			result = PlayerPrefs.GetInt(key);
			return true;
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0003DCC8 File Offset: 0x0003BEC8
		public static bool Require(string key, out float result)
		{
			result = 0f;
			if (!PlayerPrefs.HasKey(key))
			{
				return false;
			}
			result = PlayerPrefs.GetFloat(key);
			return true;
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x0003DCE4 File Offset: 0x0003BEE4
		public static bool Require(string key, out string result)
		{
			result = null;
			if (!PlayerPrefs.HasKey(key))
			{
				return false;
			}
			result = PlayerPrefs.GetString(key);
			return true;
		}
	}
}
