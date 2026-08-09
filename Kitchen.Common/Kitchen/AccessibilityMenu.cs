using System;
using System.Collections.Generic;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200016F RID: 367
	public class AccessibilityMenu<T> : Menu<T>
	{
		// Token: 0x06000490 RID: 1168 RVA: 0x00012B59 File Offset: 0x00010D59
		public AccessibilityMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00012B64 File Offset: 0x00010D64
		public override void Setup(int player_id)
		{
			this.AddLabel(base.Localisation["SETTING_NIGHTFADE"]);
			base.AddBoolOption(Pref.AccessibilityEnableNightFade, null);
			this.AddLabel(base.Localisation["SETTING_COLOUR_BLIND"]);
			this.AddInfo(base.Localisation["SETTING_COLOUR_BLIND_DESCRIPTION"]);
			base.AddBoolOption(Pref.AccessibilityColourBlindMode, null);
			this.AddLabel(base.Localisation["SETTING_WEATHER"]);
			this.AddInfo(base.Localisation["SETTING_WEATHER_DESCRIPTION"]);
			base.AddBoolOption(Pref.AccessibilityWeatherVisible, new List<string>
			{
				base.Localisation["SETTING_WEATHER_OFF"],
				base.Localisation["SETTING_WEATHER_ON"]
			});
			this.AddLabel(base.Localisation["SETTING_CHILL_ALWAYS"]);
			this.AddInfo(base.Localisation["SETTING_CHILL_ALWAYS_DESCRIPTION"]);
			base.AddBoolOption(Pref.ShowChillAlways, null);
			this.New<SpacerElement>(true);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["MENU_BACK_SETTINGS"], delegate(int i)
			{
				base.RequestPreviousMenu();
			}, 0, 1f, 0.2f);
		}
	}
}
