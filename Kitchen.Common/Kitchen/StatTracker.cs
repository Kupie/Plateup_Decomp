using System;
using System.Collections.Generic;
using Kitchen.Statistics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000500 RID: 1280
	public class StatTracker
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x000400B4 File Offset: 0x0003E2B4
		public static StatTracker Main { get; } = new StatTracker();

		// Token: 0x06000F0E RID: 3854 RVA: 0x000400BC File Offset: 0x0003E2BC
		public StatTracker()
		{
			this.Statistics.Add(StatType.NetworkFilteredPacketCount, new MovingAverageStatistic(1f));
			this.Statistics.Add(StatType.NetworkFilteredPacketRatio, new MovingAverageStatistic(1f));
			this.Statistics.Add(StatType.NetworkSerialisationSize, new MovingAverageStatistic(1f));
			this.Statistics.Add(StatType.IndicatorCreated, new CountStatistic(10f));
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00040134 File Offset: 0x0003E334
		public T ResultValue<T>(StatType stat)
		{
			IStatistic statistic;
			if (!this.Statistics.TryGetValue(stat, out statistic))
			{
				Debug.LogWarning(string.Format("Attempted to read untracked {0}", stat));
				return default(T);
			}
			IStatistic<T> statistic2 = statistic as IStatistic<T>;
			if (statistic2 != null)
			{
				return statistic2.ResultValue();
			}
			Debug.LogWarning(string.Format("Attempted to mis-read type of {0} (as {1})", stat, typeof(T)));
			return default(T);
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x000401AC File Offset: 0x0003E3AC
		public void Report<TI, TV>(StatType stat, TI index, TV value)
		{
			IStatistic statistic;
			if (!this.Statistics.TryGetValue(stat, out statistic))
			{
				Debug.LogWarning(string.Format("Attempted to report untracked {0}", stat));
				return;
			}
			Statistic<TI, TV> statistic2 = statistic as Statistic<TI, TV>;
			if (statistic2 != null)
			{
				statistic2.Report(index, value);
				return;
			}
			Debug.LogWarning(string.Format("Attempted to mis-report type of {0} (as {1}/{2})", stat, typeof(TI), typeof(TV)));
		}

		// Token: 0x04000CC9 RID: 3273
		private readonly Dictionary<StatType, IStatistic> Statistics = new Dictionary<StatType, IStatistic>();
	}
}
