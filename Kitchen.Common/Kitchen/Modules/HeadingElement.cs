using System;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000607 RID: 1543
	public class HeadingElement : Element
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060012C1 RID: 4801 RVA: 0x00002676 File Offset: 0x00000876
		public override bool IsSelectable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x0004D267 File Offset: 0x0004B467
		private void OnEnable()
		{
			this.HeadingTransform = this.Heading.GetComponent<RectTransform>();
			this.DefaultColour = this.Heading.color;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0004D28B File Offset: 0x0004B48B
		public HeadingElement SetHeading(string heading)
		{
			this.Heading.text = heading;
			return this;
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0004D29A File Offset: 0x0004B49A
		public HeadingElement SetSize(float width, float height)
		{
			if (this.HeadingTransform != null)
			{
				this.HeadingTransform.sizeDelta = new Vector2(width, height - 0.05f);
			}
			return this;
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x0004D2C4 File Offset: 0x0004B4C4
		public HeadingElement SetStyle(ElementStyle style)
		{
			TMP_Text heading = this.Heading;
			TMP_FontAsset tmp_FontAsset;
			if (style == ElementStyle.MainMenu)
			{
				tmp_FontAsset = GameData.Main.GlobalLocalisation.Fonts[Font.MainMenu];
			}
			else
			{
				tmp_FontAsset = GameData.Main.GlobalLocalisation.Fonts[Font.Default];
			}
			heading.font = tmp_FontAsset;
			return this;
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x0004D310 File Offset: 0x0004B510
		public override Bounds BoundingBox
		{
			get
			{
				if (this.HeadingTransform == null)
				{
					return default(Bounds);
				}
				Vector2 sizeDelta = this.HeadingTransform.sizeDelta;
				return new Bounds(base.transform.localPosition, new Vector3(sizeDelta.x, sizeDelta.y, 0f));
			}
		}

		// Token: 0x04000FF7 RID: 4087
		[Header("Configuration")]
		[SerializeField]
		protected TextMeshPro Heading;

		// Token: 0x04000FF8 RID: 4088
		[Header("State")]
		private Color DefaultColour;

		// Token: 0x04000FF9 RID: 4089
		private RectTransform HeadingTransform;
	}
}
