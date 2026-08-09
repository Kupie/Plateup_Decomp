using System;
using System.Runtime.CompilerServices;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004F1 RID: 1265
	public class ScreenPreference : Preference<ScreenPreference.ScreenData>
	{
		// Token: 0x06000ED5 RID: 3797 RVA: 0x0003F4DA File Offset: 0x0003D6DA
		public ScreenPreference(Pref key, ScreenPreference.ScreenData default_value, Action<ScreenPreference.ScreenData> action = null)
			: base(key, default_value, action)
		{
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0003F4E8 File Offset: 0x0003D6E8
		public override void Save()
		{
			string text = string.Format("{0}/Width", base.Key);
			ScreenPreference.ScreenData screenData = base.Value;
			PlayerPrefs.SetInt(text, screenData.Resolution.width);
			string text2 = string.Format("{0}/Height", base.Key);
			screenData = base.Value;
			PlayerPrefs.SetInt(text2, screenData.Resolution.height);
			string text3 = string.Format("{0}/RefreshRate", base.Key);
			screenData = base.Value;
			PlayerPrefs.SetInt(text3, screenData.Resolution.refreshRate);
			PlayerPrefs.SetInt(string.Format("{0}/FullScreenMode", base.Key), (int)base.Value.FullScreenMode);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0003F5A4 File Offset: 0x0003D7A4
		public override void Load()
		{
			if (!PlatformSettings.SupportsGraphicsMenu)
			{
				return;
			}
			if (PlayerPrefs.HasKey(string.Format("{0}/Width", base.Key)) && PlayerPrefs.HasKey(string.Format("{0}/Height", base.Key)) && PlayerPrefs.HasKey(string.Format("{0}/RefreshRate", base.Key)) && PlayerPrefs.HasKey(string.Format("{0}/FullScreenMode", base.Key)))
			{
				base.Value = new ScreenPreference.ScreenData
				{
					Resolution = new Resolution
					{
						width = PlayerPrefs.GetInt(string.Format("{0}/Width", base.Key)),
						height = PlayerPrefs.GetInt(string.Format("{0}/Height", base.Key)),
						refreshRate = PlayerPrefs.GetInt(string.Format("{0}/RefreshRate", base.Key))
					},
					FullScreenMode = (FullScreenMode)PlayerPrefs.GetInt(string.Format("{0}/FullScreenMode", base.Key))
				};
				return;
			}
			base.Value = this.Default;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0003F6E8 File Offset: 0x0003D8E8
		public override string SaveAsString()
		{
			string text = "{0}/{1}/{2}/{3}";
			object[] array = new object[4];
			int num = 0;
			ScreenPreference.ScreenData screenData = base.Value;
			array[num] = screenData.Resolution.width;
			int num2 = 1;
			screenData = base.Value;
			array[num2] = screenData.Resolution.height;
			int num3 = 2;
			screenData = base.Value;
			array[num3] = screenData.Resolution.refreshRate;
			array[3] = (int)base.Value.FullScreenMode;
			return string.Format(text, array);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0003F76C File Offset: 0x0003D96C
		public override void LoadFromString(string value)
		{
			string[] array = value.Split(new char[] { '/' });
			if (array.Length != 4)
			{
				return;
			}
			base.Value = new ScreenPreference.ScreenData
			{
				Resolution = new Resolution
				{
					width = ScreenPreference.<LoadFromString>g__as_int|5_0(array[0]),
					height = ScreenPreference.<LoadFromString>g__as_int|5_0(array[1]),
					refreshRate = ScreenPreference.<LoadFromString>g__as_int|5_0(array[2])
				},
				FullScreenMode = (FullScreenMode)ScreenPreference.<LoadFromString>g__as_int|5_0(array[3])
			};
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0003F7F0 File Offset: 0x0003D9F0
		[CompilerGenerated]
		internal static int <LoadFromString>g__as_int|5_0(string str)
		{
			int num;
			if (int.TryParse(str, out num))
			{
				return num;
			}
			return 0;
		}

		// Token: 0x020004F2 RID: 1266
		public struct ScreenData
		{
			// Token: 0x04000CAD RID: 3245
			public Resolution Resolution;

			// Token: 0x04000CAE RID: 3246
			public FullScreenMode FullScreenMode;
		}
	}
}
