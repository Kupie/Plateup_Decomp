using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000054 RID: 84
	public class ManageFranchiseCardSetIndicators : IndicatorManager
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00006BD4 File Offset: 0x00004DD4
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.FranchiseCardSetInfo;
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006BD8 File Offset: 0x00004DD8
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CFranchiseItem) });
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006BFC File Offset: 0x00004DFC
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			CHeldBy cheldBy;
			return base.Require<CHeldBy>(candidate, out cheldBy) && base.Has<CBeingLookedAt>(cheldBy) && base.Has<CPosition>(cheldBy) && !base.Has<CStoredBy>(cheldBy);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006C48 File Offset: 0x00004E48
		protected override Entity CreateIndicator(Entity source)
		{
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
			base.EntityManager.AddComponentData<CCardSetBubble>(entity, new CCardSetBubble
			{
				CardSet = source
			});
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition));
			return entity;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006CD4 File Offset: 0x00004ED4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
