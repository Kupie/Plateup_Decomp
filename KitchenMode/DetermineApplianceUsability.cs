using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000103 RID: 259
	public class DetermineApplianceUsability : GameSystemBase
	{
		// Token: 0x06000212 RID: 530 RVA: 0x0000C088 File Offset: 0x0000A288
		protected override void Initialise()
		{
			base.Initialise();
			this.ShouldBreak = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[]
			{
				typeof(CIsOnFire),
				typeof(CIsBroken),
				typeof(CDisableAppliance)
			}).None(new ComponentType[] { typeof(CPreventUse) }) });
			this.ShouldFix = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[] { typeof(CPreventUse) }).None(new ComponentType[]
			{
				typeof(CIsOnFire),
				typeof(CIsBroken),
				typeof(CDisableAppliance)
			}) });
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000C1B8 File Offset: 0x0000A3B8
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CPreventUse>(this.ShouldBreak);
			base.EntityManager.RemoveComponent<CPreventUse>(this.ShouldFix);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000225 RID: 549
		private EntityQuery ShouldBreak;

		// Token: 0x04000226 RID: 550
		private EntityQuery ShouldFix;
	}
}
