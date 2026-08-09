using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005A0 RID: 1440
	public class ManageQueueIndicator : IndicatorManager
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x00044AC8 File Offset: 0x00042CC8
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.QueueIndicator;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x00002827 File Offset: 0x00000A27
		protected override ViewMode ViewMode
		{
			get
			{
				return ViewMode.World;
			}
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x00044ACC File Offset: 0x00042CCC
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(SQueueMarker) });
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00044AF0 File Offset: 0x00042CF0
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			CHasIndicator chasIndicator;
			CRequiresView crequiresView;
			return !base.Require<CHasIndicator>(candidate, out chasIndicator) || !base.Require<CRequiresView>(chasIndicator.Indicator, out crequiresView) || crequiresView.ViewMode == this.ViewMode;
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x00044B2C File Offset: 0x00042D2C
		protected override Entity CreateIndicator(Entity source)
		{
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(base.GetFrontDoor(false) + new Vector3(0f, 0.5f, 0f)));
			return entity;
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
