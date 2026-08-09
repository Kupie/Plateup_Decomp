using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Controllers;
using Kitchen.Components;
using Kitchen.NetworkSupport;
using KitchenData;
using LiveSplit;
using Newtonsoft.Json;
using Platforms;
using Sirenix.Utilities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004E8 RID: 1256
	public static class Preferences
	{
		// Token: 0x06000E97 RID: 3735 RVA: 0x0003E908 File Offset: 0x0003CB08
		public static bool TryGet<T>(Pref key, out T value)
		{
			value = default(T);
			IPreference preference;
			if (!Preferences.PreferenceMap.TryGetValue(key, out preference))
			{
				return false;
			}
			value = ((Preference<T>)preference).Value;
			return true;
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x0003E940 File Offset: 0x0003CB40
		public static T Get<T>(Pref key)
		{
			T t;
			if (Preferences.TryGet<T>(key, out t))
			{
				return t;
			}
			Debug.LogWarning(string.Format("Tried to get non-existent preference {0}", key));
			return default(T);
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x0003E978 File Offset: 0x0003CB78
		public static void Set<T>(Pref key, T value)
		{
			IPreference preference;
			if (!Preferences.PreferenceMap.TryGetValue(key, out preference))
			{
				Debug.LogWarning(string.Format("Tried to set non-existent preference {0}", key));
				return;
			}
			((Preference<T>)preference).Value = value;
			Preferences.Save();
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x0003E9BB File Offset: 0x0003CBBB
		private static Preference<T> AddGamePreference<T>(Preference<T> pref)
		{
			Preferences.PreferenceMap.Add(pref.Key, pref);
			return pref;
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x0003E9CF File Offset: 0x0003CBCF
		public static Preference<T> AddPreference<T>(Preference<T> pref)
		{
			if (pref.Key.Namespace.IsNullOrWhitespace())
			{
				throw new Exception("Tried to add a non-namespaced preference");
			}
			Preferences.PreferenceMap.Add(pref.Key, pref);
			return pref;
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0003EA00 File Offset: 0x0003CC00
		private static void SetUpPreferences()
		{
			if (Preferences.PreferenceMap != null && Preferences.PreferenceMap.Count != 0)
			{
				return;
			}
			Preferences.PreferenceMap = new Dictionary<Pref, IPreference>();
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.LiveSplitEnabled, false, null)).ApplyAction = delegate(bool value)
			{
				if (value)
				{
					global::LiveSplit.LiveSplit.Connect();
				}
				if (!value)
				{
					global::LiveSplit.LiveSplit.Disconnect(false);
				}
			};
			Preferences.AddGamePreference<Locale>(new LocalePreference(Pref.Localisation, null)).ApplyAction = delegate(Locale f)
			{
				Localisation.CurrentLocale = f;
				GameData main = GameData.Main;
				if (main == null)
				{
					return;
				}
				main.ReLocalise(f);
			};
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.LettersSpawnInside, true, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.ProvideStartingEnvelopesAsParcels, false, null));
			Preferences.AddGamePreference<float>(new FloatPreference(Pref.OverallVolume, 0.5f, null));
			Preferences.AddGamePreference<float>(new FloatPreference(Pref.MusicVolume, VolumeManagement.MusicVolumeValues[VolumeManagement.MusicVolumeValues.Count - 2], null));
			Preferences.AddGamePreference<float>(new FloatPreference(Pref.EffectVolume, VolumeManagement.VolumeValues[VolumeManagement.MusicVolumeValues.Count - 2], null));
			Preferences.AddGamePreference<ScreenPreference.ScreenData>(new ScreenPreference(Pref.ScreenResolution, new ScreenPreference.ScreenData
			{
				Resolution = new Resolution
				{
					width = Screen.width,
					height = Screen.height,
					refreshRate = Screen.currentResolution.refreshRate
				},
				FullScreenMode = Screen.fullScreenMode
			}, null)).ApplyAction = delegate(ScreenPreference.ScreenData value)
			{
				if (PlatformSettings.SupportsGraphicsMenu)
				{
					Screen.SetResolution(value.Resolution.width, value.Resolution.height, value.FullScreenMode, value.Resolution.refreshRate);
				}
			};
			Preferences.AddGamePreference<int>(new IntPreference(Pref.VSyncCount, 1, null)).ApplyAction = delegate(int value)
			{
				QualitySettings.vSyncCount = value;
			};
			Preferences.AddGamePreference<int>(new IntPreference(Pref.MaxFPS, 60, null)).ApplyAction = delegate(int value)
			{
				Application.targetFrameRate = value;
			};
			Preferences.AddGamePreference<int>(new IntPreference(Pref.Quality, 2, null)).ApplyAction = new Action<int>(QualitySettings.SetQualityLevel);
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.AccessibilityEnableNightFade, true, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.AccessibilityColourBlindMode, false, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.AccessibilityWeatherVisible, true, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.RequirePingForBlueprintInfo, false, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.SeedsAffectEverything, true, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.SkipNewRecipePopups, false, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.AlwaysShowRunTimer, false, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.SpeedrunMode, false, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.SwitchLegacyControls, false, null)).ApplyAction = delegate(bool v)
			{
				InputSourceIdentifier.UseAlternateControllerLayout = v;
			};
			Preferences.AddGamePreference<PerDishPreference.PerDishRecord>(new PerDishPreference(Pref.DishLastHeat, null, null));
			Preferences.AddGamePreference<int>(new IntPreference(Pref.SettingLastChoice, 0, null));
			Preferences.AddGamePreference<bool>(new BoolPreference(Pref.ShowChillAlways, false, null));
			Preferences.Load();
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0003ED30 File Offset: 0x0003CF30
		public static void Save()
		{
			Preferences.SetUpPreferences();
			foreach (KeyValuePair<Pref, IPreference> keyValuePair in Preferences.PreferenceMap)
			{
				keyValuePair.Value.Save();
			}
			if (PlatformSettings.UseFileForPreferences)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (KeyValuePair<Pref, IPreference> keyValuePair2 in Preferences.PreferenceMap)
				{
					IPreference value = keyValuePair2.Value;
					dictionary.Add(value.Key.StorageKey, value.SaveAsString());
				}
				string text = JsonConvert.SerializeObject(dictionary);
				Persistence.PreferencesFile.Set(Encoding.UTF8.GetBytes(text));
				return;
			}
			Platform.Current.SavePlayerPrefs();
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x0003EE24 File Offset: 0x0003D024
		public static void Load()
		{
			if (PlatformSettings.UseFileForPreferences)
			{
				Preferences.SetUpPreferences();
				using (List<SaveInfo<Nothing>>.Enumerator enumerator = Persistence.PreferencesFile.Get().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SaveInfo<Nothing> saveInfo = enumerator.Current;
						try
						{
							Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(Encoding.UTF8.GetString(saveInfo.Data));
							foreach (KeyValuePair<Pref, IPreference> keyValuePair in Preferences.PreferenceMap)
							{
								string text;
								if (dictionary.TryGetValue(keyValuePair.Key.StorageKey, out text))
								{
									keyValuePair.Value.LoadFromString(text);
								}
							}
							break;
						}
						catch (Exception ex)
						{
							EventLog.Files.Report<FileEvent>(FileEvent.FailedToOpenPrefFile, string.Format("Failed to open preferences save {0}, {1}", saveInfo.Name, ex));
						}
					}
					return;
				}
			}
			Platform.Current.LoadPlayerPrefs();
			Preferences.SetUpPreferences();
			foreach (KeyValuePair<Pref, IPreference> keyValuePair2 in Preferences.PreferenceMap)
			{
				keyValuePair2.Value.Load();
			}
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x0003EF8C File Offset: 0x0003D18C
		public static IEnumerator DelayedSave()
		{
			Preferences.saveDelayTimer = 2f;
			if (!Preferences.isSaving)
			{
				Debug.Log(string.Format("Starting delayed save. Will save in {0}s if no other calls to save occur...", Preferences.saveDelayTimer));
				Preferences.isSaving = true;
				while (Preferences.saveDelayTimer > 0f)
				{
					Preferences.saveDelayTimer -= Time.deltaTime;
					yield return null;
				}
				Preferences.Save();
				Preferences.isSaving = false;
			}
			yield break;
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x0003EF94 File Offset: 0x0003D194
		public static void CleanUp()
		{
			Preferences.PreferenceMap = new Dictionary<Pref, IPreference>();
			Preferences.isSaving = false;
			Preferences.saveDelayTimer = 2f;
		}

		// Token: 0x04000C9A RID: 3226
		private static Dictionary<Pref, IPreference> PreferenceMap = new Dictionary<Pref, IPreference>();

		// Token: 0x04000C9B RID: 3227
		private const float SAVE_DELAY_TIMER_INIT = 2f;

		// Token: 0x04000C9C RID: 3228
		private static bool isSaving = false;

		// Token: 0x04000C9D RID: 3229
		private static float saveDelayTimer = 2f;

		// Token: 0x04000C9E RID: 3230
		public static List<string> WindowLabels = new List<string> { "MENU_WINDOWED", "MENU_FULLSCREEN", "MENU_BORDERLESS" };

		// Token: 0x04000C9F RID: 3231
		public static List<FullScreenMode> WindowModes = new List<FullScreenMode>
		{
			FullScreenMode.Windowed,
			FullScreenMode.ExclusiveFullScreen,
			FullScreenMode.FullScreenWindow
		};
	}
}
