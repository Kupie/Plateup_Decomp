using System;
using System.Collections.Generic;
using Kitchen.Modules;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000178 RID: 376
	public class GameOptionsMenu<T> : Menu<T>
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x00012B59 File Offset: 0x00010D59
		public GameOptionsMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0001390C File Offset: 0x00011B0C
		public override void Setup(int player_id)
		{
			this.AddLabel(base.Localisation["SETTING_LETTERS_INSIDE"]);
			base.AddBoolOption(Pref.LettersSpawnInside, null);
			this.AddLabel(base.Localisation["SETTING_DESK_AS_PARCEL"]);
			base.AddBoolOption(Pref.ProvideStartingEnvelopesAsParcels, null);
			this.AddLabel(base.Localisation["SETTING_BP_PING"]);
			base.AddBoolOption(Pref.RequirePingForBlueprintInfo, null);
			this.AddLabel(base.Localisation["SETTING_SKIP_RECIPE_POPUPS"]);
			base.AddBoolOption(Pref.SkipNewRecipePopups, null);
			Option<bool> option = new Option<bool>(new List<bool> { false, true }, Preferences.Get<bool>(Pref.SeedsAffectEverything), new List<string>
			{
				base.Localisation["SEEDS_ONLY_LAYOUT"],
				base.Localisation["SEEDS_EVERYTHING"]
			}, null);
			option.OnChanged += delegate(object _, bool f)
			{
				Preferences.Set<bool>(Pref.SeedsAffectEverything, f);
			};
			this.AddLabel(base.Localisation["FLOOR_LABEL_SEEDED_RUN"]);
			this.AddSelect<bool>(option);
			this.AddLabel(base.Localisation["SETTING_ALWAYS_SHOW_RUN_TIMER"]);
			base.AddBoolOption(Pref.AlwaysShowRunTimer, null);
			if (PlatformSettings.IsSwitch)
			{
				this.AddLabel(base.Localisation["SETTING_SWITCH_LEGACY_CONTROLS"]);
				base.AddBoolOption(Pref.SwitchLegacyControls, null);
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
