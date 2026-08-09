using System;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200060C RID: 1548
	public class LabelElement : Element
	{
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x00002676 File Offset: 0x00000876
		public override bool IsSelectable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x0004D644 File Offset: 0x0004B844
		private void OnEnable()
		{
			this.LabelTransform = this.Label.GetComponent<RectTransform>();
			this.DefaultColour = this.Label.color;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0004D668 File Offset: 0x0004B868
		public LabelElement SetLabel(string label)
		{
			if (this.Label.text == label)
			{
				return this;
			}
			this.Label.text = label;
			return this;
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0004D68C File Offset: 0x0004B88C
		public virtual LabelElement SetSize(float width, float height)
		{
			if (this.LabelTransform != null)
			{
				this.LabelTransform.sizeDelta = new Vector2(width, height - 0.05f);
			}
			return this;
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x0004D6B8 File Offset: 0x0004B8B8
		public LabelElement SetStyle(ElementStyle style)
		{
			TMP_Text label = this.Label;
			TMP_FontAsset tmp_FontAsset;
			if (style == ElementStyle.MainMenu)
			{
				tmp_FontAsset = GameData.Main.GlobalLocalisation.Fonts[Font.MainMenu];
			}
			else
			{
				tmp_FontAsset = GameData.Main.GlobalLocalisation.Fonts[Font.Default];
			}
			label.font = tmp_FontAsset;
			return this;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x0004D704 File Offset: 0x0004B904
		public override Bounds BoundingBox
		{
			get
			{
				if (this.LabelTransform == null)
				{
					return default(Bounds);
				}
				Vector2 sizeDelta = this.LabelTransform.sizeDelta;
				return new Bounds(base.transform.localPosition, new Vector3(sizeDelta.x, sizeDelta.y, 0f));
			}
		}

		// Token: 0x04001005 RID: 4101
		[Header("Configuration")]
		[SerializeField]
		protected TextMeshPro Label;

		// Token: 0x04001006 RID: 4102
		[Header("State")]
		private Color DefaultColour;

		// Token: 0x04001007 RID: 4103
		private RectTransform LabelTransform;
	}
}
