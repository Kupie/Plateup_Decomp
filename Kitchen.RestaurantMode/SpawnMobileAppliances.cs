using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000047 RID: 71
	public class SpawnMobileAppliances : StartOfDaySystem
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x00006580 File Offset: 0x00004780
		protected override void Initialise()
		{
			base.Initialise();
			this.Spawners = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CSpawnMobileAppliance),
				typeof(CPosition)
			}).None(new ComponentType[] { typeof(CDestroyApplianceAtDay) }) });
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000660C File Offset: 0x0000480C
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.Spawners.ToEntityArray(Allocator.Temp))
			{
				EntityContext entityContext = new EntityContext(base.EntityManager);
				foreach (Entity entity in nativeArray)
				{
					CPosition cposition;
					CSpawnMobileAppliance cspawnMobileAppliance;
					if (base.Require<CPosition>(entity, out cposition) && base.Require<CSpawnMobileAppliance>(entity, out cspawnMobileAppliance))
					{
						Entity entity2 = entityContext.CreateEntity();
						entityContext.Set<CCreateAppliance>(entity2, new CCreateAppliance
						{
							ID = cspawnMobileAppliance.MobileAppliance
						});
						entityContext.Set<CPosition>(entity2, cposition);
						entityContext.Set<CDestroyApplianceAtNight>(entity2, default(CDestroyApplianceAtNight));
					}
				}
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005695 File Offset: 0x00003895
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400009E RID: 158
		private EntityQuery Spawners;
	}
}
