using System;

namespace Kitchen.Statistics
{
	// Token: 0x020005C9 RID: 1481
	public class CountStatistic : Statistic<float, int>
	{
		// Token: 0x060011B0 RID: 4528 RVA: 0x00049268 File Offset: 0x00047468
		public CountStatistic(float time_period = 1f)
		{
			this.Window = time_period;
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x00049284 File Offset: 0x00047484
		public override int ResultValue()
		{
			if (this.Values.Count == 0)
			{
				return 0;
			}
			Statistic<float, int>.ReportedValue reportedValue = this.Values[this.Values.Count - 1];
			int num = 0;
			for (int i = this.Values.Count - 1; i >= 0; i--)
			{
				Statistic<float, int>.ReportedValue reportedValue2 = this.Values[i];
				if (reportedValue2.Index < reportedValue.Index - this.Window)
				{
					break;
				}
				num += reportedValue2.Value;
			}
			return num;
		}

		// Token: 0x04000EFE RID: 3838
		public float Window = 1f;
	}
}
