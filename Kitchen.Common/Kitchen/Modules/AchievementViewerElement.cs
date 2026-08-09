using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005E8 RID: 1512
	public class AchievementViewerElement : ViewerElement<string, AchievementElement>
	{
		// Token: 0x0600122D RID: 4653 RVA: 0x0004ADB0 File Offset: 0x00048FB0
		public override bool ShouldShowCard(AchievementElement card)
		{
			if (this.AchievementStateFilter == AchievementStateFilter.All)
			{
				return true;
			}
			bool flag = this.AchievementStateFilter == AchievementStateFilter.Unlocked;
			return Achievements.Has(card.Achievement) == flag;
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x0004ADDF File Offset: 0x00048FDF
		public override void SetElementData(AchievementElement element, string data)
		{
			element.SetAchievement(data, !Achievements.Has(data));
		}

		// Token: 0x04000F78 RID: 3960
		[Header("State")]
		public AchievementStateFilter AchievementStateFilter;
	}
}
