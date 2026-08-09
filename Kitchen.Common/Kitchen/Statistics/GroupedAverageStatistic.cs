using System;

namespace Kitchen.Statistics
{
	// Token: 0x020005CA RID: 1482
	public class GroupedAverageStatistic : Statistic<int, float>
	{
		// Token: 0x060011B2 RID: 4530 RVA: 0x00049300 File Offset: 0x00047500
		public override float ResultValue()
		{
			if (this.Values.Count == 0)
			{
				return 0f;
			}
			Statistic<int, float>.ReportedValue reportedValue = this.Values[this.Values.Count - 1];
			float num = 0f;
			float num2 = 0f;
			for (int i = this.Values.Count - 1; i >= 0; i--)
			{
				Statistic<int, float>.ReportedValue reportedValue2 = this.Values[i];
				if (reportedValue2.Index != reportedValue.Index)
				{
					break;
				}
				num2 += reportedValue2.Value;
				num += 1f;
			}
			return num2 / num;
		}
	}
}
