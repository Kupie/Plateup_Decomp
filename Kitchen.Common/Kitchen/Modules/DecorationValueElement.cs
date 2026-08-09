using System;
using System.Collections.Generic;
using System.Text;
using KitchenData;
using Shapes;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005E0 RID: 1504
	public class DecorationValueElement : Element
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x0004A813 File Offset: 0x00048A13
		public override Bounds BoundingBox
		{
			get
			{
				this.Bounds.center = base.transform.localPosition;
				return this.Bounds;
			}
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x0004A834 File Offset: 0x00048A34
		public void Set(DecorationType type, int level, int partial, bool draw_sign = false)
		{
			string text;
			if (this.Localisation.Icons.TryGetValue(type, out text))
			{
				if (this.DrawMultipleIcons)
				{
					int num = level * 3 + partial;
					StringBuilder stringBuilder = new StringBuilder(num);
					for (int i = 0; i < num; i++)
					{
						stringBuilder.Append(text);
					}
					this.Icon.text = stringBuilder.ToString();
				}
				else
				{
					this.Icon.text = text;
				}
				if (this.Description != null)
				{
					this.Description.text = this.Localisation[DecorationValues.Bonus(type, level)];
				}
			}
			else
			{
				text = "";
			}
			if (this.Pips != null)
			{
				for (int j = 0; j < this.Pips.Count; j++)
				{
					this.Pips[j].Color = ((j < level) ? this.ActiveColour : this.InactiveColour);
					this.Pips[j].Height = ((j < level) ? this.ActiveHeight : this.InactiveHeight);
					if (j == level && partial > 0)
					{
						this.Pips[j].Color = Color.Lerp(this.InactiveColour, this.ActiveColour, 0.5f * (float)partial / 3f);
						this.Pips[j].Height = Mathf.Lerp(this.InactiveHeight, this.ActiveHeight, 0.5f * (float)partial / 3f);
					}
				}
			}
			if (this.Number != null)
			{
				int num2 = level * 3 + partial;
				string text2 = "";
				if (draw_sign && num2 > 0)
				{
					text2 = "+";
				}
				this.Number.text = string.Format("{0}{1}", text2, num2);
			}
		}

		// Token: 0x04000F5B RID: 3931
		[ColorUsage(true, true)]
		public Color ActiveColour;

		// Token: 0x04000F5C RID: 3932
		[ColorUsage(true, true)]
		public Color InactiveColour;

		// Token: 0x04000F5D RID: 3933
		public float ActiveHeight;

		// Token: 0x04000F5E RID: 3934
		public float InactiveHeight;

		// Token: 0x04000F5F RID: 3935
		public Bounds Bounds;

		// Token: 0x04000F60 RID: 3936
		public TextMeshPro Icon;

		// Token: 0x04000F61 RID: 3937
		public TextMeshPro Description;

		// Token: 0x04000F62 RID: 3938
		public List<Rectangle> Pips;

		// Token: 0x04000F63 RID: 3939
		public TextMeshPro Number;

		// Token: 0x04000F64 RID: 3940
		public DecorationLocalisation Localisation;

		// Token: 0x04000F65 RID: 3941
		public bool DrawMultipleIcons;
	}
}
