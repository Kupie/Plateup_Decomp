using System;
using KitchenData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kitchen.Modules
{
	// Token: 0x02000608 RID: 1544
	public class InfoBoxElement : LabelElement
	{
		// Token: 0x060012C8 RID: 4808 RVA: 0x0004D368 File Offset: 0x0004B568
		public new InfoBoxElement SetStyle(ElementStyle style)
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
			Graphic label2 = this.Label;
			Color color;
			if (style == ElementStyle.MainMenu)
			{
				color = new Color(0.52f, 0.5f, 0.49f);
			}
			else
			{
				color = new Color(0.34f, 0.36f, 0.42f);
			}
			label2.color = color;
			return this;
		}
	}
}
