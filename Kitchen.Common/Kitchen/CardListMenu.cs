using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000163 RID: 355
	public class CardListMenu : Menu<MenuAction>
	{
		// Token: 0x06000452 RID: 1106 RVA: 0x00011A5D File Offset: 0x0000FC5D
		public CardListMenu(Transform container, ModuleList module_list, Camera ui_camera)
			: base(container, module_list)
		{
			this.UICamera = ui_camera;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00011A75 File Offset: 0x0000FC75
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00011A7D File Offset: 0x0000FC7D
		public override bool HideOtherElements { get; protected set; } = true;

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00011A86 File Offset: 0x0000FC86
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00011A8E File Offset: 0x0000FC8E
		public override bool RequiresBackingPanel { get; protected set; }

		// Token: 0x06000457 RID: 1111 RVA: 0x00011A98 File Offset: 0x0000FC98
		public override void Setup(int player_id)
		{
			Bounds orthoCameraBounds = ViewHelpers.GetOrthoCameraBounds(this.UICamera);
			DeckViewerElement module = ModuleDirectory.Add<DeckViewerElement>(this.Container, new Vector2(0f, 0f));
			orthoCameraBounds.Expand(new Vector3(-5f, -2.5f, 0f));
			Bounds bounds = orthoCameraBounds;
			bounds.Expand(new Vector3(0f, -0.5f, 0f));
			bounds.center -= new Vector3(0f, 0.25f, 0f);
			module.Initialise(bounds, GameInfo.AllCurrentCards);
			List<string> list = new List<string>();
			foreach (object obj in Enum.GetValues(typeof(DeckGroupFilter)))
			{
				DeckGroupFilter deckGroupFilter = (DeckGroupFilter)obj;
				list.Add(base.Localisation["FILTER_GROUP_" + deckGroupFilter.ToString().ToUpperInvariant()]);
			}
			SelectElement select = this.AddSelect(list, delegate(int i)
			{
				module.FilterCardGroup = (DeckGroupFilter)i;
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

		// Token: 0x040003CD RID: 973
		private Camera UICamera;
	}
}
