using System;

namespace KitchenData
{
	// Token: 0x020000EE RID: 238
	public class LevelUpgrade
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0000AD43 File Offset: 0x00008F43
		public int PlayerDisplayedLevel
		{
			get
			{
				return this.Level + 1;
			}
		}

		// Token: 0x0400049C RID: 1180
		public int Level;

		// Token: 0x0400049D RID: 1181
		public IUpgrade Upgrade;
	}
}
