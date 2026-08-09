using System;
using KitchenData;

namespace Kitchen.Modules
{
	// Token: 0x020005F7 RID: 1527
	public static class FilterHelpers
	{
		// Token: 0x06001279 RID: 4729 RVA: 0x0004C374 File Offset: 0x0004A574
		public static bool Accepts(this DeckGroupFilter filter, UnlockGroup group)
		{
			if (filter == DeckGroupFilter.None)
			{
				return true;
			}
			switch (group)
			{
			case UnlockGroup.Generic:
				return filter == DeckGroupFilter.Customer;
			case UnlockGroup.Dish:
				return filter == DeckGroupFilter.Food;
			case UnlockGroup.PrimaryTheme:
			case UnlockGroup.SecondaryTheme:
				return filter == DeckGroupFilter.Theme;
			}
			return filter == DeckGroupFilter.Special;
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x0004C3B4 File Offset: 0x0004A5B4
		public static bool Accepts(this DeckCardTypeFilter filter, CardType card)
		{
			if (filter == DeckCardTypeFilter.None)
			{
				return true;
			}
			switch (card)
			{
			case CardType.Default:
				return filter == DeckCardTypeFilter.Normal;
			case CardType.FranchiseTier:
				return filter == DeckCardTypeFilter.Franchise;
			case CardType.Contract:
				return filter == DeckCardTypeFilter.Special;
			case CardType.ThemeUnlock:
				return filter == DeckCardTypeFilter.Special;
			case CardType.HalloweenTreat:
				return filter == DeckCardTypeFilter.Special;
			case CardType.HalloweenTrick:
				return filter == DeckCardTypeFilter.Special;
			case CardType.Setting:
				return filter == DeckCardTypeFilter.Special;
			case CardType.Heat:
				return filter == DeckCardTypeFilter.Heat;
			case CardType.Chill:
				return filter == DeckCardTypeFilter.Heat;
			default:
				return false;
			}
		}
	}
}
