using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000E9 RID: 233
	[CreateAssetMenu(fileName = "Theme Unlock", menuName = "Kitchen/Unlock/Theme Unlock", order = 3)]
	public class ThemeUnlock : Unlock
	{
		// Token: 0x06000269 RID: 617 RVA: 0x0000AC40 File Offset: 0x00008E40
		protected override void InitialiseDefaults()
		{
			this.CardType = CardType.ThemeUnlock;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000AC4C File Offset: 0x00008E4C
		public override void SetupForGame()
		{
			base.SetupForGame();
			this.UnlockGroup = (this.IsPrimary ? UnlockGroup.PrimaryTheme : UnlockGroup.SecondaryTheme);
			if (this.ParentTheme1 != null)
			{
				this.Requires.Add(this.ParentTheme1);
			}
			if (this.ParentTheme1 != null)
			{
				this.Requires.Add(this.ParentTheme2);
			}
		}

		// Token: 0x0400044D RID: 1101
		public bool IsPrimary = true;

		// Token: 0x0400044E RID: 1102
		public DecorationType Type;

		// Token: 0x0400044F RID: 1103
		public ThemeUnlock ParentTheme1;

		// Token: 0x04000450 RID: 1104
		public ThemeUnlock ParentTheme2;
	}
}
