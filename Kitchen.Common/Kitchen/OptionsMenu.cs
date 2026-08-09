using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Components;
using Kitchen.Modules;
using KitchenData;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200017D RID: 381
	public class OptionsMenu<T> : Menu<T>
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x0001429A File Offset: 0x0001249A
		public OptionsMenu(Transform container, ModuleList module_list, bool show_credits = false, bool show_language = false)
			: base(container, module_list)
		{
			this.ShowCredits = show_credits;
			this.ShowLanguage = show_language;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000142B4 File Offset: 0x000124B4
		public override void CreateSubmenus(ref Dictionary<Type, Menu<T>> menus)
		{
			menus.Add(typeof(AccessibilityMenu<T>), new AccessibilityMenu<T>(this.Container, this.ModuleList));
			if (PlatformSettings.SupportsGraphicsMenu)
			{
				menus.Add(typeof(GraphicsMenu<T>), new GraphicsMenu<T>(this.Container, this.ModuleList));
			}
			menus.Add(typeof(AdvancedMenu<T>), new AdvancedMenu<T>(this.Container, this.ModuleList));
			menus.Add(typeof(GameOptionsMenu<T>), new GameOptionsMenu<T>(this.Container, this.ModuleList));
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00014350 File Offset: 0x00012550
		public override void Setup(int player_id)
		{
			this.Volume = new Option<float>(VolumeManagement.VolumeValues, VolumeManagement.GetVolume(SoundCategory.Effects), VolumeManagement.VolumeLevels, (float a, float b) => Math.Abs(a - b));
			this.Volume.OnChanged += delegate(object _, float f)
			{
				VolumeManagement.SetVolume(SoundCategory.Effects, f);
			};
			this.MusicVolume = new Option<float>(VolumeManagement.MusicVolumeValues, VolumeManagement.GetVolume(SoundCategory.Music), VolumeManagement.VolumeLevels, (float a, float b) => Math.Abs(a - b));
			this.MusicVolume.OnChanged += delegate(object _, float f)
			{
				VolumeManagement.SetVolume(SoundCategory.Music, f);
			};
			List<Locale> list = (from Locale l in Enum.GetValues(typeof(Locale))
				where l != Locale.BlankText && l > Locale.Default
				select l).ToList<Locale>();
			List<string> list2 = list.Select((Locale l) => this.Localisation[l.NameKey()]).ToList<string>();
			this.LocalisationOption = new Option<Locale>(list, global::KitchenData.Localisation.CurrentLocale, list2, null);
			this.LocalisationOption.OnChanged += delegate(object _, Locale f)
			{
				Preferences.Set<Locale>(Pref.Localisation, f);
				this.ModuleList.Clear();
				this.Setup(player_id);
				this.SelectLocalisationBox();
			};
			this.AddButton(base.Localisation["MENU_GAME_SETTINGS"], delegate(int i)
			{
				this.RequestSubMenu(typeof(GameOptionsMenu<T>), false, false);
			}, 0, 1f, 0.2f);
			if (PlatformSettings.SupportsGraphicsMenu)
			{
				this.AddButton(base.Localisation["MENU_GRAPHICS_SETTINGS"], delegate(int i)
				{
					this.RequestSubMenu(typeof(GraphicsMenu<T>), false, false);
				}, 0, 1f, 0.2f);
			}
			this.AddButton(base.Localisation["MENU_ACCESSIBILITY_SETTINGS"], delegate(int i)
			{
				this.RequestSubMenu(typeof(AccessibilityMenu<T>), false, false);
			}, 0, 1f, 0.2f);
			if (PlatformSettings.SupportsExternalTools)
			{
				this.AddButton(base.Localisation["MENU_ADVANCED_SETTINGS"], delegate(int i)
				{
					this.RequestSubMenu(typeof(AdvancedMenu<T>), false, false);
				}, 0, 1f, 0.2f);
			}
			this.New<SpacerElement>(true);
			if (PlatformSettings.SupportsLanguageSelection && this.ShowLanguage)
			{
				this.AddLabel(base.Localisation["SETTINGS_LANGUAGE"]);
				this.LocalisationModule = this.AddSelect<Locale>(this.LocalisationOption);
				this.New<SpacerElement>(true);
			}
			this.AddLabel(base.Localisation["SETTING_VOLUME"]);
			this.AddSelect<float>(this.Volume);
			this.AddLabel(base.Localisation["SETTING_VOLUME_MUSIC"]);
			this.AddSelect<float>(this.MusicVolume);
			if (this.ShowCredits)
			{
				this.AddSubmenuButton(base.Localisation["MAIN_MENU_CREDITS"], typeof(CreditsMainMenu), false);
			}
			this.New<SpacerElement>(true);
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["MENU_BACK_SETTINGS"], delegate(int i)
			{
				this.RequestPreviousMenu();
			}, 0, 1f, 0.2f);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00014677 File Offset: 0x00012877
		public void SelectLocalisationBox()
		{
			this.ModuleList.Select(this.LocalisationModule);
		}

		// Token: 0x04000421 RID: 1057
		private Option<float> Volume;

		// Token: 0x04000422 RID: 1058
		private Option<float> MusicVolume;

		// Token: 0x04000423 RID: 1059
		private Option<Locale> LocalisationOption;

		// Token: 0x04000424 RID: 1060
		private IModule LocalisationModule;

		// Token: 0x04000425 RID: 1061
		private Option<bool> LiveSplitSetting;

		// Token: 0x04000426 RID: 1062
		private bool ShowCredits;

		// Token: 0x04000427 RID: 1063
		private bool ShowLanguage;
	}
}
