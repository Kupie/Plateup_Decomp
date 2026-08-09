using System;
using Kitchen.NetworkSupport;

namespace Kitchen
{
	// Token: 0x020005A1 RID: 1441
	public class RubberBandInterpolator<T> : Interpolator<T>
	{
		// Token: 0x06001151 RID: 4433 RVA: 0x000482EB File Offset: 0x000464EB
		public override T GetUpdate(T current)
		{
			if (this.ValueInterpolator.Distance(current, base.Value) <= 0.5f)
			{
				return this.ValueInterpolator.Lerp(current, base.Value, 0.5f);
			}
			return base.Value;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x000482D8 File Offset: 0x000464D8
		public override void Report(T value, RemoteTime time, bool force = false)
		{
			base.UpdateValue(value, time);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x000482E2 File Offset: 0x000464E2
		public RubberBandInterpolator(IValueInterpolator<T> value_interpolator)
			: base(value_interpolator)
		{
		}
	}
}
