using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200017A RID: 378
	public class GraphicsMenu<T> : Menu<T>
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x00012B59 File Offset: 0x00010D59
		public GraphicsMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00013AE4 File Offset: 0x00011CE4
		public override void Setup(int player_id)
		{
			List<ValueTuple<int, int>> list = Screen.resolutions.Select((Resolution s) => new ValueTuple<int, int>(s.width, s.height)).ToList<ValueTuple<int, int>>();
			list.StripDuplicates<ValueTuple<int, int>>();
			Resolution resolution = new Resolution
			{
				width = Screen.width,
				height = Screen.height,
				refreshRate = Screen.currentResolution.refreshRate
			};
			this.Resolutions = new Option<ValueTuple<int, int>>(list.ToList<ValueTuple<int, int>>(), new ValueTuple<int, int>(resolution.width, resolution.height), list.Select(([TupleElementNames(new string[] { "width", "height" })] ValueTuple<int, int> r) => string.Format("{0}x{1}", r.Item1, r.Item2)).ToList<string>(), (ValueTuple<int, int> a, ValueTuple<int, int> b) => (float)(Mathf.Abs(a.Item1 - b.Item1) + Mathf.Abs(a.Item2 - b.Item2)));
			this.FullScreenModes = new Option<FullScreenMode>(Preferences.WindowModes, Screen.fullScreenMode, Preferences.WindowLabels.Select((string e) => base.Localisation[e]).ToList<string>(), null);
			this.VSyncCount = new Option<int>(new List<int> { 0, 1, 2 }, Preferences.Get<int>(Pref.VSyncCount), new List<string>
			{
				base.Localisation["SETTING_DISABLED"],
				"1",
				"2"
			}, null);
			this.VSyncCount.OnChanged += delegate(object _, int f)
			{
				Preferences.Set<int>(Pref.VSyncCount, f);
			};
			List<int> list2 = new List<int>();
			list2.Add(30);
			list2.Add(60);
			list2.Add(120);
			list2.Add(-1);
			int targetFrameRate = Application.targetFrameRate;
			List<string> list3 = new List<string>();
			list3.Add("30");
			list3.Add("60");
			list3.Add("120");
			list3.Add(base.Localisation["SETTING_FPS_UNCAPPED"]);
			this.MaxFPSOptions = new Option<int>(list2, targetFrameRate, list3, (int a, int b) => (float)Mathf.Abs(a - b));
			this.MaxFPSOptions.OnChanged += delegate(object _, int f)
			{
				Preferences.Set<int>(Pref.MaxFPS, f);
			};
			List<int> list4 = new List<int>();
			list4.Add(0);
			list4.Add(1);
			list4.Add(2);
			int qualityLevel = QualitySettings.GetQualityLevel();
			List<string> list5 = new List<string>();
			list5.Add(base.Localisation["SETTING_QUALITY_LOW"]);
			list5.Add(base.Localisation["SETTING_QUALITY_MEDIUM"]);
			list5.Add(base.Localisation["SETTING_QUALITY_HIGH"]);
			this.QualityOptions = new Option<int>(list4, qualityLevel, list5, (int a, int b) => (float)Mathf.Abs(a - b));
			this.QualityOptions.OnChanged += delegate(object _, int f)
			{
				Preferences.Set<int>(Pref.Quality, f);
			};
			this.AddLabel(base.Localisation["SETTING_RESOLUTION"]);
			this.AddSelect<ValueTuple<int, int>>(this.Resolutions);
			this.AddLabel(base.Localisation["SETTING_FULLSCREEN_MODE"]);
			this.AddSelect<FullScreenMode>(this.FullScreenModes);
			this.AddLabel(base.Localisation["SETTING_VSYNC"]);
			this.AddSelect<int>(this.VSyncCount);
			this.AddLabel(base.Localisation["SETTING_FPS_CAP"]);
			this.AddSelect<int>(this.MaxFPSOptions);
			this.AddLabel(base.Localisation["SETTING_QUALITY"]);
			this.AddSelect<int>(this.QualityOptions);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["MENU_APPLY_SETTINGS"], delegate(int i)
			{
				this.ApplyResolutionSettings();
				base.RequestSubMenu(base.GetType(), true, false);
			}, 0, 1f, 0.2f);
			this.New<SpacerElement>(true);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["MENU_BACK_SETTINGS"], delegate(int i)
			{
				base.RequestPreviousMenu();
			}, 0, 1f, 0.2f);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00013F20 File Offset: 0x00012120
		public void ApplyResolutionSettings()
		{
			FullScreenMode orDefault = this.FullScreenModes.GetOrDefault(Screen.fullScreenMode);
			ValueTuple<int, int> valueTuple;
			if (this.Resolutions.TryGetChosen(out valueTuple))
			{
				Resolution resolution = new Resolution
				{
					width = valueTuple.Item1,
					height = valueTuple.Item2,
					refreshRate = 0
				};
				Preferences.Set<ScreenPreference.ScreenData>(Pref.ScreenResolution, new ScreenPreference.ScreenData
				{
					Resolution = resolution,
					FullScreenMode = orDefault
				});
			}
		}

		// Token: 0x0400040B RID: 1035
		private Option<ValueTuple<int, int>> Resolutions;

		// Token: 0x0400040C RID: 1036
		private Option<FullScreenMode> FullScreenModes;

		// Token: 0x0400040D RID: 1037
		private Option<int> VSyncCount;

		// Token: 0x0400040E RID: 1038
		private Option<int> MaxFPSOptions;

		// Token: 0x0400040F RID: 1039
		private Option<int> QualityOptions;
	}
}
