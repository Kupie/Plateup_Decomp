using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200059C RID: 1436
	public class ManageDurationProgressIndicators : IndicatorManager
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x00044549 File Offset: 0x00042749
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.ProgressView;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x00002827 File Offset: 0x00000A27
		protected override ViewMode ViewMode
		{
			get
			{
				return ViewMode.World;
			}
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0004454C File Offset: 0x0004274C
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CAppliance) });
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x00044570 File Offset: 0x00042770
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			CDisplayDuration cdisplayDuration;
			CTakesDuration ctakesDuration;
			CAppliance cappliance;
			return base.Require<CDisplayDuration>(candidate, out cdisplayDuration) && base.Require<CTakesDuration>(candidate, out ctakesDuration) && ctakesDuration.Active && !base.Has<CHideView>(candidate) && !base.Has<CPreventUse>(candidate) && (cdisplayDuration.ShowWhenEmpty || ctakesDuration.Remaining < ctakesDuration.Total) && base.Require<CAppliance>(candidate, out cappliance) && !base.Has<CHasFireSubEntity>(candidate) && !base.Has<CHasBrokenSubEntity>(candidate);
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x000445F4 File Offset: 0x000427F4
		protected override Entity CreateIndicator(Entity source)
		{
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponent<CProgressIndicator>(entity);
			base.EntityManager.AddComponent<CPosition>(entity);
			this.UpdateIndicator(entity, source);
			return entity;
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x00044634 File Offset: 0x00042834
		protected override void UpdateIndicator(Entity indicator, Entity source)
		{
			CPosition cposition;
			if (!base.Require<CPosition>(source, out cposition))
			{
				return;
			}
			CTakesDuration ctakesDuration;
			if (!base.Require<CTakesDuration>(source, out ctakesDuration))
			{
				return;
			}
			CDisplayDuration cdisplayDuration;
			if (!base.Require<CDisplayDuration>(source, out cdisplayDuration))
			{
				return;
			}
			base.UpdateIndicator(indicator, source);
			float num = ctakesDuration.Remaining / ctakesDuration.Total;
			float num2 = (ctakesDuration.IsInverse ? num : (1f - num));
			base.EntityManager.SetComponentData<CProgressIndicator>(indicator, new CProgressIndicator
			{
				IsBad = cdisplayDuration.IsBad,
				Progress = num2,
				Process = cdisplayDuration.Process,
				CurrentChange = ctakesDuration.CurrentChange
			});
			base.EntityManager.SetComponentData<CPosition>(indicator, new CPosition(cposition));
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
