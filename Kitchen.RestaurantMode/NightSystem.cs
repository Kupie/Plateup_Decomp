using System;

namespace Kitchen
{
	// Token: 0x020001F5 RID: 501
	public abstract class NightSystem : RestaurantSystem
	{
		// Token: 0x06000600 RID: 1536 RVA: 0x0001DCF0 File Offset: 0x0001BEF0
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SIsNightTime>();
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
