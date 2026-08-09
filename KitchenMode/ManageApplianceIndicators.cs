using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000598 RID: 1432
	public class ManageApplianceIndicators : IndicatorManager
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x00044240 File Offset: 0x00042440
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.ApplianceInfo;
			}
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x00044244 File Offset: 0x00042444
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CShowApplianceInfo) });
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x00044268 File Offset: 0x00042468
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			if (base.Has<CHeldAppliance>(candidate))
			{
				return false;
			}
			Entity entity = candidate;
			CHeldBy cheldBy;
			if (base.Require<CHeldBy>(candidate, out cheldBy))
			{
				entity = cheldBy.Holder;
			}
			CBeingLookedAt cbeingLookedAt;
			CItemHolder citemHolder;
			return base.Require<CBeingLookedAt>(entity, out cbeingLookedAt) && (!base.Require<CItemHolder>(cbeingLookedAt.Interactor, out citemHolder) || !(citemHolder.HeldItem != default(Entity))) && base.Has<CPosition>(entity) && !base.Has<ManageApplianceIndicators.CHideApplianceIndicator>(entity);
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x000442E4 File Offset: 0x000424E4
		protected override void UpdateIndicator(Entity indicator, Entity source)
		{
			CApplianceInfo capplianceInfo;
			CShowApplianceInfo cshowApplianceInfo;
			if (!base.Require<CApplianceInfo>(indicator, out capplianceInfo) || !base.Require<CShowApplianceInfo>(source, out cshowApplianceInfo))
			{
				return;
			}
			if (capplianceInfo.ID == cshowApplianceInfo.Appliance)
			{
				return;
			}
			capplianceInfo.ID = cshowApplianceInfo.Appliance;
			base.Set<CApplianceInfo>(indicator, capplianceInfo);
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0004432C File Offset: 0x0004252C
		protected override Entity CreateIndicator(Entity source)
		{
			Entity entity = source;
			CHeldBy cheldBy;
			if (base.Require<CHeldBy>(source, out cheldBy))
			{
				entity = cheldBy.Holder;
			}
			CPosition cposition;
			if (!base.Require<CPosition>(entity, out cposition))
			{
				return default(Entity);
			}
			CShowApplianceInfo cshowApplianceInfo;
			if (!base.Require<CShowApplianceInfo>(source, out cshowApplianceInfo))
			{
				return default(Entity);
			}
			Entity entity2 = base.CreateIndicator(source);
			EntityManager entityManager = base.EntityManager;
			entityManager.AddComponentData<CPosition>(entity2, new CPosition(cposition));
			entityManager = base.EntityManager;
			entityManager.AddComponentData<CApplianceInfo>(entity2, new CApplianceInfo
			{
				ID = cshowApplianceInfo.Appliance,
				Mode = (cshowApplianceInfo.ShowPrice ? CApplianceInfo.ApplianceInfoMode.Shop : CApplianceInfo.ApplianceInfoMode.Garage),
				Price = cshowApplianceInfo.Price
			});
			entityManager = base.EntityManager;
			entityManager.AddComponentData<CPlantInfo>(entity2, new CPlantInfo
			{
				Strength = base.GetOrDefault<CPlant>(source).Strength,
				Modifiers = base.GetOrDefault<CModifiers>(source)
			});
			return entity2;
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x02000599 RID: 1433
		public struct CHideApplianceIndicator : IApplianceProperty, IAttachableProperty, IComponentData
		{
		}
	}
}
