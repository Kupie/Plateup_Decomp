using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200059D RID: 1437
	public class ManageEventIndicators : IndicatorManager
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x000446F4 File Offset: 0x000428F4
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.EventIndicator;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x00002827 File Offset: 0x00000A27
		protected override ViewMode ViewMode
		{
			get
			{
				return ViewMode.World;
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x000446F8 File Offset: 0x000428F8
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CEventIndicatorRequest) });
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0004471C File Offset: 0x0004291C
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			return base.Has<CEventIndicatorRequest>(candidate) && base.Has<CPosition>(candidate);
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00044738 File Offset: 0x00042938
		protected override Entity CreateIndicator(Entity source)
		{
			CEventIndicatorRequest ceventIndicatorRequest;
			if (!base.Require<CEventIndicatorRequest>(source, out ceventIndicatorRequest))
			{
				return default(Entity);
			}
			CPosition cposition;
			if (!base.Require<CPosition>(source, out cposition))
			{
				return default(Entity);
			}
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition));
			base.EntityManager.AddComponentData<CEventIndicator>(entity, new CEventIndicator
			{
				Event = ceventIndicatorRequest.Event
			});
			return entity;
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
