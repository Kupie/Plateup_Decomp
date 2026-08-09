using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000046 RID: 70
	public class RecreateMobileAppliances : GameSystemBase
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00006408 File Offset: 0x00004608
		protected override void Initialise()
		{
			base.Initialise();
			this.OutdatedMobileAppliances = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CMobileAppliance),
				typeof(CPosition),
				typeof(CAppliance)
			}).None(new ComponentType[] { typeof(CDestroyApplianceAtNight) }) });
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000064A8 File Offset: 0x000046A8
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.OutdatedMobileAppliances.ToEntityArray(Allocator.Temp))
			{
				EntityContext entityContext = new EntityContext(base.EntityManager);
				foreach (Entity entity in nativeArray)
				{
					CPosition cposition;
					CAppliance cappliance;
					if (base.Require<CPosition>(entity, out cposition) && base.Require<CAppliance>(entity, out cappliance))
					{
						Entity entity2 = entityContext.CreateEntity();
						entityContext.Set<CCreateAppliance>(entity2, new CCreateAppliance
						{
							ID = cappliance.ID
						});
						entityContext.Set<CPosition>(entity2, cposition);
						entityContext.Destroy(entity);
					}
				}
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006578 File Offset: 0x00004778
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400009D RID: 157
		private EntityQuery OutdatedMobileAppliances;
	}
}
