using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200005C RID: 92
	public class ManageSeededRunInfoIndicators : IndicatorManager
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00006EDE File Offset: 0x000050DE
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.SeededRunBubbleIndicator;
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00006EE2 File Offset: 0x000050E2
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CSeededRunInfo) });
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00006F06 File Offset: 0x00005106
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			return (base.Has<CBeingLookedAt>(candidate) || base.Has<CBeingActedOn>(candidate) || base.Has<CBeingGrabbed>(candidate)) && base.Has<CPosition>(candidate);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006F34 File Offset: 0x00005134
		protected override Entity CreateIndicator(Entity source)
		{
			CPosition cposition;
			if (!base.Require<CPosition>(source, out cposition))
			{
				return default(Entity);
			}
			CSeededRunInfo cseededRunInfo;
			if (!base.Require<CSeededRunInfo>(source, out cseededRunInfo))
			{
				return default(Entity);
			}
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<ManageSeededRunInfoIndicators.CSeedInfoBubble>(entity, new ManageSeededRunInfoIndicators.CSeedInfoBubble
			{
				Seed = cseededRunInfo.FixedSeed
			});
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition));
			return entity;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006FB8 File Offset: 0x000051B8
		protected override void UpdateIndicator(Entity indicator, Entity source)
		{
			CSeededRunInfo cseededRunInfo;
			if (!base.Require<CSeededRunInfo>(source, out cseededRunInfo))
			{
				return;
			}
			base.EntityManager.SetComponentData<ManageSeededRunInfoIndicators.CSeedInfoBubble>(indicator, new ManageSeededRunInfoIndicators.CSeedInfoBubble
			{
				Seed = cseededRunInfo.FixedSeed
			});
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00006CD4 File Offset: 0x00004ED4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0200005D RID: 93
		public struct CSeedInfoBubble : IComponentData
		{
			// Token: 0x040000E0 RID: 224
			public Seed Seed;
		}
	}
}
