using System;
using System.Diagnostics;
using Kitchen.Modules;
using KitchenData;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000170 RID: 368
	public class AdvancedMenu<T> : Menu<T>
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x00012B59 File Offset: 0x00010D59
		public AdvancedMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00012CB8 File Offset: 0x00010EB8
		public override void Setup(int player_id)
		{
			this.AddLabel(base.Localisation["SETTING_LIVESPLIT"]);
			this.AddInfo(base.Localisation["SETTING_LIVESPLIT_DESCRIPTION"]);
			base.AddBoolOption(Pref.LiveSplitEnabled, null);
			if (PlatformSettings.SupportsChef && !PlatformSettings.IsDemoMode)
			{
				if (global::KitchenData.Localisation.CurrentLocale == Locale.English)
				{
					this.AddLabel(base.Localisation["SETTING_CHEF"]);
					this.AddInfo(base.Localisation["SETTING_CHEF_DESCRIPTION"]);
				}
				this.AddButton(base.Localisation["SETTING_LAUNCH_TWITCH"], delegate(int i)
				{
					if (global::System.Diagnostics.Process.GetProcessesByName("Chef.exe").Length == 0)
					{
						global::System.Diagnostics.Process.Start(Application.dataPath + "/Chef.exe");
					}
				}, 0, 1f, 0.2f);
			}
			this.New<SpacerElement>(true);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["MENU_BACK_SETTINGS"], delegate(int i)
			{
				base.RequestPreviousMenu();
			}, 0, 1f, 0.2f);
		}
	}
}
