using System;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200061C RID: 1564
	public class TextPanelElement : Element
	{
		// Token: 0x0600134C RID: 4940 RVA: 0x0004F277 File Offset: 0x0004D477
		public InputPromptElement AddPrompt()
		{
			this.Prompt = base.Add<InputPromptElement>();
			this.PositionPrompt();
			return this.Prompt;
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x0004F294 File Offset: 0x0004D494
		protected void PositionPrompt()
		{
			if (this.Prompt == null)
			{
				return;
			}
			Vector3 localScale = this.Quad.transform.localScale;
			float num = ((localScale.y < 1f) ? 0.3f : 0.15f);
			this.Prompt.Position = new Vector2(localScale.x / 2f - 0.25f, -localScale.y / 2f + num);
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x0004F30C File Offset: 0x0004D50C
		public TextPanelElement SetText(string title, string text)
		{
			this.Title.text = title;
			this.Text.text = text;
			return this;
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x0004F328 File Offset: 0x0004D528
		public TextPanelElement Resize(float width, float height)
		{
			this.Text.GetComponent<RectTransform>().sizeDelta = new Vector2(width, height);
			this.Quad.transform.localScale = new Vector3(width, height, 1f);
			this.Title.GetComponent<RectTransform>().sizeDelta = new Vector2(width, 0.4f);
			this.Title.transform.localPosition = new Vector3(0f, height / 2f + 0.2f, -0.05f);
			this.PositionPrompt();
			return this;
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x0004F3B8 File Offset: 0x0004D5B8
		public TextPanelElement SetStyle(TextPanelElement.Style style, Element.ThemeColour colour = Element.ThemeColour.Default)
		{
			switch (style)
			{
			case TextPanelElement.Style.Default:
				this.Resize(3f, 2f);
				break;
			case TextPanelElement.Style.Recipe:
				this.Resize(4f, 3f);
				break;
			case TextPanelElement.Style.Button:
				this.Resize(2.5f, 0.6f);
				break;
			}
			base.MemoryManagerHandle.Register<Material>(this.Quad.material).SetColor("_Highlight", Element.Colours[colour]);
			return this;
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x0004F43F File Offset: 0x0004D63F
		public TextPanelElement SetRecipe(Dish dish)
		{
			this.SetStyle(TextPanelElement.Style.Recipe, Element.ThemeColour.Default);
			this.SetText(dish.Name, this.Recipes[dish]);
			return this;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06001352 RID: 4946 RVA: 0x0004F464 File Offset: 0x0004D664
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, new Vector3(this.Quad.transform.localScale.x, this.Quad.transform.localScale.y, 0f));
			}
		}

		// Token: 0x04001051 RID: 4177
		[Header("References")]
		[SerializeField]
		private TextMeshPro Text;

		// Token: 0x04001052 RID: 4178
		[SerializeField]
		private TextMeshPro Title;

		// Token: 0x04001053 RID: 4179
		[SerializeField]
		private MeshRenderer Quad;

		// Token: 0x04001054 RID: 4180
		[SerializeField]
		private RecipeLocalisation Recipes;

		// Token: 0x04001055 RID: 4181
		[Header("State")]
		public InputPromptElement Prompt;

		// Token: 0x0200061D RID: 1565
		public enum Style
		{
			// Token: 0x04001057 RID: 4183
			Default,
			// Token: 0x04001058 RID: 4184
			Recipe,
			// Token: 0x04001059 RID: 4185
			Button
		}
	}
}
