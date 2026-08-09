using System;

namespace Kitchen
{
	// Token: 0x020001F1 RID: 497
	public abstract class RestaurantInitialisationSystem : GameSystemBase
	{
		// Token: 0x060005F4 RID: 1524 RVA: 0x0001DCB8 File Offset: 0x0001BEB8
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<CreateNewKitchen.SKitchenFirstFrame>();
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00006578 File Offset: 0x00004778
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
