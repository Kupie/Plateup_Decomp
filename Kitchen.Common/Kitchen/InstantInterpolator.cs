using System;
using Kitchen.NetworkSupport;

namespace Kitchen
{
	// Token: 0x020005A0 RID: 1440
	public class InstantInterpolator<T> : Interpolator<T>
	{
		// Token: 0x0600114E RID: 4430 RVA: 0x000482D0 File Offset: 0x000464D0
		public override T GetUpdate(T current)
		{
			return base.Value;
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x000482D8 File Offset: 0x000464D8
		public override void Report(T value, RemoteTime time, bool force = false)
		{
			base.UpdateValue(value, time);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x000482E2 File Offset: 0x000464E2
		public InstantInterpolator(IValueInterpolator<T> value_interpolator)
			: base(value_interpolator)
		{
		}
	}
}
