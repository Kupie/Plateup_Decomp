using System;
using Kitchen.Modules;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000165 RID: 357
	public class MainMenu : Menu<MenuAction>
	{
		// Token: 0x0600045C RID: 1116 RVA: 0x0000F8DA File Offset: 0x0000DADA
		public MainMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00011D20 File Offset: 0x0000FF20
		public override void Setup(int player_id)
		{
			if (GameInfo.CurrentlyAvailableDishes.Count > 0)
			{
				this.AddSubmenuButton(base.Localisation["MENU_RECIPES"], typeof(RecipeMenu), false);
			}
			if (GameInfo.AllCurrentCards.Count > 0)
			{
				this.AddSubmenuButton(base.Localisation["MENU_ACTIVE_CARDS"], typeof(CardListMenu), false);
			}
			if (GameInfo.CurrentScene == SceneType.Kitchen && GameInfo.IsPreparationTime)
			{
				this.AddButton(base.Localisation["MENU_PRACTICE_MODE"], delegate(int i)
				{
					base.RequestAction(PauseMenuAction.PracticeMode);
				}, 0, 1f, 0.2f);
			}
			this.AddSubmenuButton(base.Localisation["MENU_OPTIONS"], typeof(OptionsMenu<MenuAction>), false);
			this.AddButton(base.Localisation["MENU_REMOVE_INPUT"], delegate(int i)
			{
				base.RequestAction(PauseMenuAction.DisconnectPlayer);
			}, 0, 1f, 0.2f);
			ButtonElement buttonElement = this.AddSubmenuButton(base.Localisation["MAIN_MENU_ONLINE_PLAY"], typeof(MultiplayerLoadingMenu), false);
			if (PlatformSettings.IsDemoMode)
			{
				buttonElement.SetSelectable(false, false);
			}
			if (PlatformSettings.UseIngameAchievements)
			{
				this.AddSubmenuButton(base.Localisation["MENU_ACHIEVEMENTS"], typeof(AchievementListMenu), false);
			}
			SceneType currentScene = GameInfo.CurrentScene;
			if (currentScene != SceneType.Franchise)
			{
				if (currentScene != SceneType.Kitchen)
				{
					if (currentScene == SceneType.Tutorial)
					{
						this.AddActionButton(base.Localisation["MENU_LEAVE_TUTORIAL"], PauseMenuAction.AbandonRestaurant);
					}
				}
				else
				{
					this.AddActionButton(base.Localisation["MENU_ABANDON"], PauseMenuAction.AbandonRestaurant);
					this.AddActionButton(base.Localisation["MENU_QUIT_TO_LOBBY"], PauseMenuAction.QuitToLobby);
				}
			}
			else if (PlatformSettings.AllowQuit)
			{
				this.AddSubmenuButton(base.Localisation["MENU_QUIT"], typeof(QuitConfirmMenu), false);
			}
			this.New<SpacerElement>(true);
			this.AddButton(base.Localisation["MENU_CONTINUE"], delegate(int i)
			{
				base.RequestAction(PauseMenuAction.CloseMenu);
			}, 0, 0.75f, 0.2f);
			this.ModuleList.RefreshFocus();
		}
	}
}
