using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x0200009B RID: 155
	public static class PopupPriority
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x00008A50 File Offset: 0x00006C50
		public static int Get(PopupType type)
		{
			if (!PopupPriority.Priority.Contains(type))
			{
				return 0;
			}
			return PopupPriority.Priority.IndexOf(type);
		}

		// Token: 0x04000338 RID: 824
		private static readonly List<PopupType> Priority = new List<PopupType>
		{
			PopupType.Null,
			PopupType.LoadPreviousSave,
			PopupType.EnterPracticeMode,
			PopupType.StartTutorial,
			PopupType.PracticeBlockedByParcelOrHolding,
			PopupType.ScrapFranchiseInFranchiseMode,
			PopupType.RestartRestaurantAfterFailure,
			PopupType.QuitToLobby,
			PopupType.LeaveTutorial,
			PopupType.AbandonRestaurant,
			PopupType.AbandonSave,
			PopupType.EndDayPopup,
			PopupType.EndDemoPopup,
			PopupType.SpeedrunCompleted
		};
	}
}
