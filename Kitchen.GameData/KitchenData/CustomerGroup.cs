using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000DE RID: 222
	[CreateAssetMenu(fileName = "CustomerGroup", menuName = "Kitchen/Unlock/Customer Group", order = 0)]
	public class CustomerGroup : UnlockCard
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000A4F1 File Offset: 0x000086F1
		public override string Icon
		{
			get
			{
				return "<sprite name=\"group\">";
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000A4F8 File Offset: 0x000086F8
		public override Color Colour
		{
			get
			{
				return new Color(1f, 0.6f, 0.46f);
			}
		}
	}
}
