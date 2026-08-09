using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005D9 RID: 1497
	public static class VolumeManagement
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060011DA RID: 4570 RVA: 0x00049CB5 File Offset: 0x00047EB5
		public static float OverallVolume
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x00049CBC File Offset: 0x00047EBC
		public static float MusicVolume
		{
			get
			{
				return Preferences.Get<float>(Pref.MusicVolume);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x00049CC8 File Offset: 0x00047EC8
		public static float EffectVolume
		{
			get
			{
				return Preferences.Get<float>(Pref.EffectVolume);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x00049CD4 File Offset: 0x00047ED4
		public static List<string> VolumeLevels
		{
			get
			{
				List<string> list = new List<string>();
				for (int i = 0; i < VolumeManagement.VolumeValues.Count; i++)
				{
					float num = VolumeManagement.VolumeValues[i];
					string text = string.Concat(Enumerable.Repeat<string>("<sprite name=\"pip_filled\"> ", i));
					string text2 = string.Concat(Enumerable.Repeat<string>("<sprite name=\"pip_empty\"> ", VolumeManagement.VolumeValues.Count - i - 1));
					list.Add("<size=1.7><voffset=-0.5><mspace=1em>" + text + text2);
				}
				return list;
			}
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00049D4C File Offset: 0x00047F4C
		public static float GetVolume(SoundCategory cat = SoundCategory.Generic)
		{
			switch (cat)
			{
			case SoundCategory.Generic:
				return VolumeManagement.OverallVolume;
			case SoundCategory.Effects:
				return VolumeManagement.EffectVolume * VolumeManagement.OverallVolume;
			case SoundCategory.Music:
				return VolumeManagement.MusicVolume * VolumeManagement.OverallVolume;
			default:
				Debug.LogWarning(string.Format("Tried to get volume for an unknown category {0}", cat));
				return 0f;
			}
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00049DA5 File Offset: 0x00047FA5
		public static void SetVolume(SoundCategory cat, float value)
		{
			switch (cat)
			{
			case SoundCategory.Generic:
				Preferences.Set<float>(Pref.OverallVolume, value);
				return;
			case SoundCategory.Effects:
				Preferences.Set<float>(Pref.EffectVolume, value);
				return;
			case SoundCategory.Music:
				Preferences.Set<float>(Pref.MusicVolume, value);
				return;
			default:
				return;
			}
		}

		// Token: 0x04000F34 RID: 3892
		public static List<float> VolumeValues = new List<float> { 0f, 0.0625f, 0.25f, 0.5f, 1f, 1.25f, 1.5f, 2f };

		// Token: 0x04000F35 RID: 3893
		public static List<float> MusicVolumeValues = new List<float> { 0f, 0.005f, 0.02f, 0.04f, 0.049999997f, 0.074999996f, 0.099999994f, 0.14999999f };

		// Token: 0x04000F36 RID: 3894
		public static bool SoundIsPaused;
	}
}
