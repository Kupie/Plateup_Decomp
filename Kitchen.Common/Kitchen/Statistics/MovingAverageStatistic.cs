using System;

namespace Kitchen.Statistics
{
	// Token: 0x020005CB RID: 1483
	public class MovingAverageStatistic : Statistic<float, float>
	{
		// Token: 0x060011B4 RID: 4532 RVA: 0x00049397 File Offset: 0x00047597
		public MovingAverageStatistic(float time_period = 1f)
		{
			this.TimePeriod = time_period;
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x000493A8 File Offset: 0x000475A8
		public override float ResultValue()
		{
			if (this.Values.Count == 0)
			{
				return 0f;
			}
			Statistic<float, float>.ReportedValue reportedValue = this.Values[this.Values.Count - 1];
			float num = 0f;
			float num2 = 0f;
			for (int i = this.Values.Count - 1; i >= 0; i--)
			{
				Statistic<float, float>.ReportedValue reportedValue2 = this.Values[i];
				if (reportedValue2.Index < reportedValue.Index - this.TimePeriod)
				{
					break;
				}
				num += reportedValue2.Value;
				num2 += 1f;
			}
			return num / num2 / this.TimePeriod;
		}

		// Token: 0x04000EFF RID: 3839
		public readonly float TimePeriod;
	}
}
