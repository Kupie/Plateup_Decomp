using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200027C RID: 636
	[UpdateInGroup(typeof(ApplianceProcessReactionGroup), OrderLast = true)]
	public class ClearProcessComplete : GameSystemBase
	{
		// Token: 0x060006E7 RID: 1767 RVA: 0x0001CB56 File Offset: 0x0001AD56
		protected override void Initialise()
		{
			base.Initialise();
			this.ClearQuery = base.GetEntityQuery(new ComponentType[] { typeof(CCompletedProcess) });
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0001CB88 File Offset: 0x0001AD88
		protected override void OnUpdate()
		{
			base.EntityManager.RemoveComponent<CCompletedProcess>(this.ClearQuery);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000625 RID: 1573
		private EntityQuery ClearQuery;
	}
}
