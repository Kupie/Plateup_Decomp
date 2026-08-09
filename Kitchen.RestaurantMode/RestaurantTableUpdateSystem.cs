using System;

namespace Kitchen
{
	// Token: 0x020001F7 RID: 503
	public abstract class RestaurantTableUpdateSystem : RestaurantSystem
	{
		// Token: 0x06000606 RID: 1542 RVA: 0x0001DD0C File Offset: 0x0001BF0C
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SPerformTableUpdate>();
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
