using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004EF RID: 1263
	public class CleanDecorationEvents : GameSystemBase
	{
		// Token: 0x06000E56 RID: 3670 RVA: 0x0003DD8B File Offset: 0x0003BF8B
		protected override void Initialise()
		{
			base.Initialise();
			this.UpdateDecorationEvents = base.GetEntityQuery(new ComponentType[] { typeof(CChangeDecorEvent) });
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0000224F File Offset: 0x0000044F
		protected override void OnUpdate()
		{
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000DC5 RID: 3525
		private EntityQuery UpdateDecorationEvents;
	}
}
