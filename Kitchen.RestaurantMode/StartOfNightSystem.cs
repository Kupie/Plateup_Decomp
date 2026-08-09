using System;

namespace Kitchen
{
	// Token: 0x020001F6 RID: 502
	public abstract class StartOfNightSystem : NightSystem
	{
		// Token: 0x06000603 RID: 1539 RVA: 0x0001DCFE File Offset: 0x0001BEFE
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SIsNightFirstUpdate>();
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
