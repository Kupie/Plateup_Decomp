using System;

namespace Kitchen
{
	// Token: 0x020001F3 RID: 499
	public abstract class DaySystem : RestaurantSystem
	{
		// Token: 0x060005FA RID: 1530 RVA: 0x0001DCD4 File Offset: 0x0001BED4
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SIsDayTime>();
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
