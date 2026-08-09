using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200059F RID: 1439
	public class ManageLayoutIndicators : IndicatorManager
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0004493F File Offset: 0x00042B3F
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.LayoutInfo;
			}
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x00044943 File Offset: 0x00042B43
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[]
			{
				typeof(CItemLayoutMap),
				typeof(CSetting)
			});
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x00044980 File Offset: 0x00042B80
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			CHeldBy cheldBy;
			return base.Require<CHeldBy>(candidate, out cheldBy) && base.Has<CSetting>(candidate) && base.Has<CBeingLookedAt>(cheldBy) && base.Has<CPosition>(cheldBy) && !base.Has<CStoredBy>(cheldBy);
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x000449D8 File Offset: 0x00042BD8
		protected override Entity CreateIndicator(Entity source)
		{
			CItemLayoutMap citemLayoutMap;
			if (!base.Require<CItemLayoutMap>(source, out citemLayoutMap))
			{
				return default(Entity);
			}
			CSetting csetting;
			if (!base.Require<CSetting>(source, out csetting))
			{
				return default(Entity);
			}
			CHeldBy cheldBy;
			if (!base.Require<CHeldBy>(source, out cheldBy))
			{
				return default(Entity);
			}
			CPosition cposition;
			if (!base.Require<CPosition>(cheldBy, out cposition))
			{
				return default(Entity);
			}
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<CLayoutInfo>(entity, new CLayoutInfo
			{
				Layout = citemLayoutMap.Layout,
				Setting = csetting.RestaurantSetting,
				Seed = csetting.FixedSeed
			});
			if (base.Has<CShowSeed>(source))
			{
				base.EntityManager.AddComponent<CShowSeed>(entity);
			}
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition));
			return entity;
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
