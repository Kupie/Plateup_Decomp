using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x02000503 RID: 1283
	public class Statistic<TIndex, TValue> : IStatistic<TValue>, IStatistic
	{
		// Token: 0x06000F15 RID: 3861 RVA: 0x00040228 File Offset: 0x0003E428
		public virtual TValue ResultValue()
		{
			if (this.Values.Count == 0)
			{
				return default(TValue);
			}
			return this.Values[this.Values.Count - 1].Value;
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x00040269 File Offset: 0x0003E469
		public virtual void Report(TIndex time, TValue value)
		{
			this.Values.Add(new Statistic<TIndex, TValue>.ReportedValue(time, value));
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0004027D File Offset: 0x0003E47D
		public void Clear()
		{
			this.Values.Clear();
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0004028A File Offset: 0x0003E48A
		public virtual string Summarise()
		{
			if (this.Values.Count == 0)
			{
				return "No values";
			}
			return string.Format("Last: {0}", this.ResultValue());
		}

		// Token: 0x04000CCA RID: 3274
		protected List<Statistic<TIndex, TValue>.ReportedValue> Values = new List<Statistic<TIndex, TValue>.ReportedValue>();

		// Token: 0x02000504 RID: 1284
		protected struct ReportedValue
		{
			// Token: 0x06000F1A RID: 3866 RVA: 0x000402C7 File Offset: 0x0003E4C7
			public ReportedValue(TIndex i, TValue v)
			{
				this.Index = i;
				this.Value = v;
			}

			// Token: 0x04000CCB RID: 3275
			public TIndex Index;

			// Token: 0x04000CCC RID: 3276
			public TValue Value;
		}
	}
}
