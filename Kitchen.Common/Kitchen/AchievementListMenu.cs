using System;
using System.Collections.Generic;
using System.Linq;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200015F RID: 351
	public class AchievementListMenu : Menu<MenuAction>
	{
		// Token: 0x0600043B RID: 1083 RVA: 0x000116F8 File Offset: 0x0000F8F8
		public AchievementListMenu(Transform container, ModuleList module_list, Camera ui_camera)
			: base(container, module_list)
		{
			this.UICamera = ui_camera;
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00011710 File Offset: 0x0000F910
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x00011718 File Offset: 0x0000F918
		public override bool HideOtherElements { get; protected set; } = true;

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00011721 File Offset: 0x0000F921
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00011729 File Offset: 0x0000F929
		public override bool RequiresBackingPanel { get; protected set; }

		// Token: 0x06000440 RID: 1088 RVA: 0x00011734 File Offset: 0x0000F934
		public override void Setup(int player_id)
		{
			Bounds orthoCameraBounds = ViewHelpers.GetOrthoCameraBounds(this.UICamera);
			AchievementViewerElement module = ModuleDirectory.Add<AchievementViewerElement>(this.Container, new Vector2(0f, 0f));
			orthoCameraBounds.Expand(new Vector3(-5f, -2.5f, 0f));
			Bounds bounds = orthoCameraBounds;
			bounds.Expand(new Vector3(0f, -0.5f, 0f));
			bounds.center -= new Vector3(0f, 0.25f, 0f);
			module.Initialise(bounds, GameData.Main.AchievementConfiguration.Achievements.Select((AchievementConfiguration.AchievementData x) => x.GameIdentifier).ToList<string>());
			List<string> list = new List<string>();
			foreach (object obj in Enum.GetValues(typeof(AchievementStateFilter)))
			{
				AchievementStateFilter achievementStateFilter = (AchievementStateFilter)obj;
				list.Add(base.Localisation["FILTER_ACH_" + achievementStateFilter.ToString().ToUpperInvariant()]);
			}
			SelectElement select = this.AddSelect(list, delegate(int i)
			{
				module.AchievementStateFilter = (AchievementStateFilter)i;
				module.Filter();
			}, 0, false);
			select.SetStyle(ElementStyle.Floating);
			select.Position = new Vector2(orthoCameraBounds.center.x, orthoCameraBounds.max.y + select.BoundingBox.extents.y);
			PanelElement panel = ModuleDirectory.Add<PanelElement>(this.Container, default(Vector2));
			panel.SetTarget(select);
			this.ModuleList.AddModule(new InteractionRedirect(delegate(InputState input)
			{
				if (input.MenuLeft == ButtonState.Pressed || input.MenuRight == ButtonState.Pressed)
				{
					select.HandleInteraction(input);
					return true;
				}
				if (input.MenuUp == ButtonState.Pressed || input.MenuDown == ButtonState.Pressed)
				{
					module.HandleInteraction(input);
					return true;
				}
				return false;
			}, delegate
			{
				select.Destroy();
				module.Destroy();
				panel.Destroy();
			}, orthoCameraBounds));
		}

		// Token: 0x040003C1 RID: 961
		private Camera UICamera;
	}
}
