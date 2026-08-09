using System;

namespace Kitchen
{
	// Token: 0x02000051 RID: 81
	public abstract class PostgameSystemBase : GenericSystemBase
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x000070D5 File Offset: 0x000052D5
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SPostgameMarker>();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000070E3 File Offset: 0x000052E3
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
