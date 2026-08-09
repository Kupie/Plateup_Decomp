using System;

namespace Kitchen
{
	// Token: 0x020001F2 RID: 498
	public abstract class GameOverSystem : RestaurantSystem
	{
		// Token: 0x060005F7 RID: 1527 RVA: 0x0001DCC6 File Offset: 0x0001BEC6
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SGameOver>();
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
