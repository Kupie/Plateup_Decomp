using System;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200004C RID: 76
	public class NewspaperSubview : MonoBehaviour, INewsItemSubview
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00004EB3 File Offset: 0x000030B3
		public void SetItem(int id)
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00006EF4 File Offset: 0x000050F4
		public void SetLossReason(LossReason reason)
		{
			GlobalLocalisation globalLocalisation = GameData.Main.GlobalLocalisation;
			this.Title.text = globalLocalisation["CLOSE_REASON_TITLE"];
			switch (reason)
			{
			case LossReason.Patience:
				this.Tagline.text = globalLocalisation["CLOSE_REASON_PATIENCE"];
				return;
			case LossReason.Demo:
				this.Tagline.text = globalLocalisation["CLOSE_REASON_DEMO"];
				return;
			case LossReason.Quitting:
				this.Tagline.text = globalLocalisation["CLOSE_REASON_QUIT"];
				return;
			default:
				return;
			}
		}

		// Token: 0x040000E8 RID: 232
		public TextMeshPro Title;

		// Token: 0x040000E9 RID: 233
		public TextMeshPro Tagline;
	}
}
