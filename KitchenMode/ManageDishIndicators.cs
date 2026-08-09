using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200059B RID: 1435
	public class ManageDishIndicators : IndicatorManager
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x00044427 File Offset: 0x00042627
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.DishInfo;
			}
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0004442B File Offset: 0x0004262B
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CDishChoice) });
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x00044450 File Offset: 0x00042650
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			CHeldBy cheldBy;
			return base.Require<CHeldBy>(candidate, out cheldBy) && base.Has<CDishChoice>(candidate) && base.Has<CBeingLookedAt>(cheldBy) && base.Has<CPosition>(cheldBy) && !base.Has<CStoredBy>(cheldBy);
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x000444A8 File Offset: 0x000426A8
		protected override Entity CreateIndicator(Entity source)
		{
			CDishChoice cdishChoice;
			if (!base.Require<CDishChoice>(source, out cdishChoice))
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
			base.EntityManager.AddComponentData<CDishInfo>(entity, new CDishInfo
			{
				Dish = cdishChoice.Dish
			});
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition));
			return entity;
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
