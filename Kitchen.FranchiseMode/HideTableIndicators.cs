using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200006D RID: 109
	public class HideTableIndicators : FranchiseSystem
	{
		// Token: 0x0600014A RID: 330 RVA: 0x00008348 File Offset: 0x00006548
		protected override void Initialise()
		{
			base.Initialise();
			this.Indicators = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CTableSetIndicator) }).None(new ComponentType[] { typeof(CHideView) }) });
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000083BC File Offset: 0x000065BC
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CHideView>(this.Indicators);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000118 RID: 280
		private EntityQuery Indicators;
	}
}
