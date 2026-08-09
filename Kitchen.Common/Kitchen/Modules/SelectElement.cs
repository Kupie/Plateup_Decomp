using System;
using System.Collections.Generic;
using Controllers;
using KitchenData;
using Shapes;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000617 RID: 1559
	public class SelectElement : MouseElement, IInput<int>
	{
		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600132F RID: 4911 RVA: 0x0004ECA0 File Offset: 0x0004CEA0
		// (remove) Token: 0x06001330 RID: 4912 RVA: 0x0004ECD8 File Offset: 0x0004CED8
		public event Action<int> OnOptionHighlighted = delegate
		{
		};

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06001331 RID: 4913 RVA: 0x0004ED10 File Offset: 0x0004CF10
		// (remove) Token: 0x06001332 RID: 4914 RVA: 0x0004ED48 File Offset: 0x0004CF48
		public event Action<int> OnOptionChosen = delegate
		{
		};

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x0004ED7D File Offset: 0x0004CF7D
		// (set) Token: 0x06001334 RID: 4916 RVA: 0x0004ED88 File Offset: 0x0004CF88
		public int Value
		{
			get
			{
				return this._Value;
			}
			set
			{
				this._Value = (this.ShouldLoop ? ((value + this.Options.Count - 1) % this.Options.Count - 1) : Mathf.Clamp(value, 0, this.Options.Count - 1));
				if (value == this._Value)
				{
					this.OnOptionHighlighted(value);
					this.SetLabel(this.Options[this._Value]);
				}
				this.LeftPrompt.SetActive(this.ShouldLoop || this._Value != 0);
				this.RightPrompt.SetActive(this.ShouldLoop || this._Value != this.Options.Count - 1);
			}
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0004EE50 File Offset: 0x0004D050
		public SelectElement SetLabel(string label)
		{
			this.Label.text = label;
			return this;
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0004EE5F File Offset: 0x0004D05F
		public SelectElement SetOptions(List<string> options)
		{
			this.Options = options;
			if (this.Options.Count > 0)
			{
				this.Value = 0;
			}
			else
			{
				this._Value = 0;
				this.SetLabel("-");
			}
			return this;
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0004EE94 File Offset: 0x0004D094
		public SelectElement SetSize(float x, float y)
		{
			this.Backing.Width = x;
			this.Backing.Height = y;
			this.MouseBacking.Width = x;
			this.MouseBacking.Height = y;
			this.Label.GetComponent<RectTransform>().sizeDelta = new Vector2(x, y);
			return this;
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0004EEEC File Offset: 0x0004D0EC
		private void InteractRight()
		{
			this.Animator.Play("Right Highlight");
			int value = this.Value;
			this.Value = value + 1;
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0004EF1C File Offset: 0x0004D11C
		private void InteractLeft()
		{
			this.Animator.Play("Left Highlight");
			int value = this.Value;
			this.Value = value - 1;
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x0004EF4C File Offset: 0x0004D14C
		public override bool HandleInteraction(InputState state)
		{
			if (state.MenuLeft == ButtonState.Pressed)
			{
				this.InteractLeft();
				return true;
			}
			if (state.MenuRight == ButtonState.Pressed)
			{
				this.InteractRight();
				return true;
			}
			if (state.MenuSelect == ButtonState.Pressed)
			{
				this.OnOptionChosen(this.Value);
				return true;
			}
			return false;
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0004EF98 File Offset: 0x0004D198
		public override void OnMouseUIUp(Vector3 position)
		{
			if (!this.IsSelectable || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			base.OnMouseUIUp(position);
			float num = (base.RelativePosition(position).x - base.transform.localPosition.x) / this.Backing.Width;
			if (num > 0.25f)
			{
				this.InteractRight();
				return;
			}
			if (num < -0.25f)
			{
				this.InteractLeft();
				return;
			}
			this.OnOptionChosen(this.Value);
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x0004F01B File Offset: 0x0004D21B
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, new Vector3(this.Backing.Width, this.Backing.Height, 0f));
			}
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x0004F050 File Offset: 0x0004D250
		public SelectElement SetStyle(ElementStyle style)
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
			TMP_Text label2 = this.Label;
			TMP_FontAsset tmp_FontAsset;
			if (style == ElementStyle.MainMenu)
			{
				tmp_FontAsset = GameData.Main.GlobalLocalisation.Fonts[Font.MainMenu];
			}
			else
			{
				tmp_FontAsset = GameData.Main.GlobalLocalisation.Fonts[Font.Default];
			}
			label2.font = tmp_FontAsset;
			Rectangle backing = this.Backing;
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
			backing.Color = black;
			return this;
		}

		// Token: 0x0400103E RID: 4158
		[SerializeField]
		private Rectangle Backing;

		// Token: 0x0400103F RID: 4159
		[SerializeField]
		private Rectangle MouseBacking;

		// Token: 0x04001040 RID: 4160
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x04001041 RID: 4161
		[SerializeField]
		private GameObject LeftPrompt;

		// Token: 0x04001042 RID: 4162
		[SerializeField]
		private GameObject RightPrompt;

		// Token: 0x04001043 RID: 4163
		[SerializeField]
		private Color BackingColour;

		// Token: 0x04001044 RID: 4164
		[SerializeField]
		private Color BackingColourSelected;

		// Token: 0x04001045 RID: 4165
		[SerializeField]
		private Animator Animator;

		// Token: 0x04001046 RID: 4166
		public bool ShouldLoop;

		// Token: 0x04001047 RID: 4167
		public List<string> Options;

		// Token: 0x0400104A RID: 4170
		private int _Value;
	}
}
