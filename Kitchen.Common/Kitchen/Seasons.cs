using System;
using System.Collections.Generic;
using KitchenData;

namespace Kitchen
{
	// Token: 0x020004F8 RID: 1272
	public static class Seasons
	{
		// Token: 0x06000EFA RID: 3834 RVA: 0x0003FCB3 File Offset: 0x0003DEB3
		public static bool IsBetween(ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>> dates)
		{
			return Seasons.IsBetween(dates, DateTime.Now);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0003FCC0 File Offset: 0x0003DEC0
		public static bool IsBetween(ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>> dates, DateTime date)
		{
			int dayOfYear = date.DayOfYear;
			int dayOfYear2 = new DateTime(date.Year, dates.Item1.Item1, dates.Item1.Item2).DayOfYear;
			int dayOfYear3 = new DateTime(date.Year, dates.Item2.Item1, dates.Item2.Item2).DayOfYear;
			return dayOfYear2 <= dayOfYear && dayOfYear <= dayOfYear3;
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0003FD36 File Offset: 0x0003DF36
		public static Season GetSeason()
		{
			return Seasons.GetSeason(DateTime.Now);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x0003FD44 File Offset: 0x0003DF44
		public static Season GetSeason(DateTime date)
		{
			foreach (ValueTuple<Season, ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>>> valueTuple in Seasons.Dates)
			{
				if (Seasons.IsBetween(valueTuple.Item2, date))
				{
					return valueTuple.Item1;
				}
			}
			return Season.Normal;
		}

		// Token: 0x04000CB4 RID: 3252
		public static List<ValueTuple<Season, ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>>>> Dates = new List<ValueTuple<Season, ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>>>>
		{
			new ValueTuple<Season, ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>>>(Season.Halloween, new ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>>(new ValueTuple<int, int>(10, 20), new ValueTuple<int, int>(11, 17))),
			new ValueTuple<Season, ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>>>(Season.Christmas, new ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>>(new ValueTuple<int, int>(12, 10), new ValueTuple<int, int>(12, 31))),
			new ValueTuple<Season, ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>>>(Season.Christmas, new ValueTuple<ValueTuple<int, int>, ValueTuple<int, int>>(new ValueTuple<int, int>(1, 1), new ValueTuple<int, int>(1, 5)))
		};
	}
}
