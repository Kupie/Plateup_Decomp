using System;

namespace Kitchen
{
	// Token: 0x020001F4 RID: 500
	public abstract class StartOfDaySystem : DaySystem
	{
		// Token: 0x060005FD RID: 1533 RVA: 0x0001DCE2 File Offset: 0x0001BEE2
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SIsDayFirstUpdate>();
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00007FC9 File Offset: 0x000061C9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
