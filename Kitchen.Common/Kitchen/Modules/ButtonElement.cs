using System;
using Controllers;
using KitchenData;
using Shapes;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005E9 RID: 1513
	public class ButtonElement : MouseElement
	{
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06001230 RID: 4656 RVA: 0x0004ADFC File Offset: 0x00048FFC
		// (remove) Token: 0x06001231 RID: 4657 RVA: 0x0004AE34 File Offset: 0x00049034
		public event Action OnActivate = delegate
		{
		};

		// Token: 0x06001232 RID: 4658 RVA: 0x0004AE69 File Offset: 0x00049069
		private void OnEnable()
		{
			this.DefaultColour = this.Label.color;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x0004AE7C File Offset: 0x0004907C
		public override void SetSelectable(bool selectable, bool keep_full_alpha = false)
		{
			base.SetSelectable(selectable, keep_full_alpha);
			this.Label.alpha = ((keep_full_alpha || this.IsSelectable) ? 1f : 0.2f);
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x0004AEA8 File Offset: 0x000490A8
		public ButtonElement SetLabel(string label)
		{
			this.Label.text = label;
			return this;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x0004AEB7 File Offset: 0x000490B7
		public void SetColour(Color c)
		{
			this.Label.color = c;
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x0004AEC5 File Offset: 0x000490C5
		public string GetCurrentLabel()
		{
			return this.Label.text;
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x0004AED2 File Offset: 0x000490D2
		public override bool HandleInteraction(InputState state)
		{
			if (state.MenuSelect == ButtonState.Pressed)
			{
				this.OnActivate();
				return true;
			}
			return false;
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x0004AEEC File Offset: 0x000490EC
		public virtual ButtonElement SetSize(float width, float height)
		{
			this.BackingBorder.Width = width;
			this.BackingBorder.Height = height;
			this.MouseBackingBorder.Width = width;
			this.MouseBackingBorder.Height = height;
			this.Label.GetComponent<RectTransform>().sizeDelta = new Vector2(width, height - 0.05f);
			return this;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0004AF48 File Offset: 0x00049148
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds
				{
					center = ((this != null) ? base.transform.localPosition : Vector3.zero),
					size = new Vector3(this.BackingBorder.Width, this.BackingBorder.Height, 0f)
				};
			}
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x0004AFA7 File Offset: 0x000491A7
		public override void OnMouseUIUp(Vector3 position)
		{
			if (!this.IsSelectable || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			base.OnMouseUIUp(position);
			this.OnActivate();
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x0004AFD4 File Offset: 0x000491D4
		public ButtonElement SetStyle(ElementStyle style)
		{
			TMP_Text label = this.Label;
			FontStyles fontStyles;
			if (style == ElementStyle.MainMenu)
			{
				fontStyles = FontStyles.Normal;
			}
			else
			{
				fontStyles = FontStyles.Normal;
			}
			label.fontStyle = fontStyles;
			TextMeshPro label2 = this.Label;
			TMP_FontAsset tmp_FontAsset;
			if (style != ElementStyle.MainMenu)
			{
				if (style != ElementStyle.MainMenuBack)
				{
					tmp_FontAsset = GameData.Main.GlobalLocalisation.Fonts[Font.Default];
				}
				else
				{
					tmp_FontAsset = GameData.Main.GlobalLocalisation.Fonts[Font.MainMenu];
				}
			}
			else
			{
				tmp_FontAsset = GameData.Main.GlobalLocalisation.Fonts[Font.MainMenu];
			}
			label2.font = tmp_FontAsset;
			Rectangle backingBorder = this.BackingBorder;
			Color black;
			if (style != ElementStyle.MainMenu)
			{
				if (style != ElementStyle.MainMenuBack)
				{
					black = Color.black;
				}
				else
				{
					black = new Color(0.35f, 0.36f, 0.41f);
				}
			}
			else
			{
				black = new Color(0.35f, 0.36f, 0.41f);
			}
			backingBorder.Color = black;
			return this;
		}

		// Token: 0x04000F79 RID: 3961
		[SerializeField]
		[Header("Configuration")]
		protected Rectangle BackingBorder;

		// Token: 0x04000F7A RID: 3962
		[SerializeField]
		protected Rectangle MouseBackingBorder;

		// Token: 0x04000F7B RID: 3963
		[SerializeField]
		protected TextMeshPro Label;

		// Token: 0x04000F7C RID: 3964
		[Header("State")]
		private Color DefaultColour;
	}
}
