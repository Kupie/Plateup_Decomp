using System;
using Controllers;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000641 RID: 1601
	public class MenuModule : IModule
	{
		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060013F6 RID: 5110 RVA: 0x000514F4 File Offset: 0x0004F6F4
		// (remove) Token: 0x060013F7 RID: 5111 RVA: 0x0005152C File Offset: 0x0004F72C
		public event Action OnActivated = delegate
		{
		};

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060013F8 RID: 5112 RVA: 0x00051564 File Offset: 0x0004F764
		// (remove) Token: 0x060013F9 RID: 5113 RVA: 0x0005159C File Offset: 0x0004F79C
		public event Action OnDeactivated = delegate
		{
		};

		// Token: 0x060013FA RID: 5114 RVA: 0x000515D4 File Offset: 0x0004F7D4
		public MenuModule(GameObject container)
		{
			this.Container = container;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x00051668 File Offset: 0x0004F868
		public void SetActive(bool active)
		{
			if (active)
			{
				this.OnActivated();
			}
			else
			{
				this.OnDeactivated();
			}
			this.Container.SetActive(active);
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060013FC RID: 5116 RVA: 0x00051694 File Offset: 0x0004F894
		// (remove) Token: 0x060013FD RID: 5117 RVA: 0x000516CC File Offset: 0x0004F8CC
		public event Action OnClose = delegate
		{
		};

		// Token: 0x060013FE RID: 5118 RVA: 0x00051701 File Offset: 0x0004F901
		public ButtonElement AddButton(ButtonElement button, Action on_press)
		{
			button.OnActivate += on_press;
			button.gameObject.SetActive(true);
			this.ModuleSet.AddModule(button, this.PositionModule(button.transform, button));
			return button;
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x000031ED File Offset: 0x000013ED
		public virtual bool IsSelectable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x00051730 File Offset: 0x0004F930
		// (set) Token: 0x06001401 RID: 5121 RVA: 0x0005173D File Offset: 0x0004F93D
		public Vector2 Position
		{
			get
			{
				return this.ModuleSet.Position;
			}
			set
			{
				this.ModuleSet.Position = value;
			}
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x0005174B File Offset: 0x0004F94B
		public SelectElement AddSelect(SelectElement select, Action<int> on_press, bool require_press = false)
		{
			if (require_press)
			{
				select.OnOptionChosen += on_press;
			}
			else
			{
				select.OnOptionHighlighted += on_press;
			}
			select.gameObject.SetActive(true);
			this.ModuleSet.AddModule(select, this.PositionModule(select.transform, select));
			return select;
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x00051788 File Offset: 0x0004F988
		private Vector2 PositionModule(Transform transform, IModule module)
		{
			transform.parent = this.Container.transform;
			Vector2 vector = new Vector2(0f, this.BoundingBox.min.y);
			if (this.ModuleSet.Modules.Count > 0)
			{
				vector.y += -module.BoundingBox.extents.y;
			}
			transform.localPosition = new Vector3(0f, vector.y, 0f);
			transform.localScale = Vector3.one;
			transform.localRotation = Quaternion.identity;
			return vector;
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00051829 File Offset: 0x0004FA29
		public bool HandleInteraction(InputState state)
		{
			if (this.ModuleSet.HandleInteraction(state))
			{
				return true;
			}
			if (state.IsCancellingMenu)
			{
				this.OnClose();
				return true;
			}
			return false;
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x00051854 File Offset: 0x0004FA54
		public Bounds BoundingBox
		{
			get
			{
				Bounds boundingBox = this.ModuleSet.BoundingBox;
				boundingBox.Expand(0.1f);
				return boundingBox;
			}
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0005187A File Offset: 0x0004FA7A
		public void Clear()
		{
			this.ModuleSet.Clear();
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x00051887 File Offset: 0x0004FA87
		public void Destroy()
		{
			this.ModuleSet.Destroy();
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x000034D0 File Offset: 0x000016D0
		public void GainFocus()
		{
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x000034D0 File Offset: 0x000016D0
		public void LoseFocus()
		{
		}

		// Token: 0x040010A3 RID: 4259
		private ModuleSet ModuleSet = new ModuleSet();

		// Token: 0x040010A4 RID: 4260
		public GameObject Container;
	}
}
