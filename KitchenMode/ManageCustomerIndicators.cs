using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003E5 RID: 997
	public class ManageCustomerIndicators : IndicatorManager
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x0002CAEB File Offset: 0x0002ACEB
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.CustomerIndicator;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00002827 File Offset: 0x00000A27
		protected override ViewMode ViewMode
		{
			get
			{
				return ViewMode.World;
			}
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0002CAEF File Offset: 0x0002ACEF
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CCustomerGroup) });
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0002CB13 File Offset: 0x0002AD13
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			return (base.Has<CAtTable>(candidate) || base.Has<CAssignedStand>(candidate)) && base.Has<CPosition>(candidate) && base.Has<CPatience>(candidate) && !base.Has<CGroupLeaving>(candidate);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0002CB4C File Offset: 0x0002AD4C
		protected override Entity CreateIndicator(Entity source)
		{
			CPosition cposition;
			if (!base.Require<CPosition>(source, out cposition))
			{
				return default(Entity);
			}
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition));
			base.EntityManager.AddComponent<CCustomerIndicator>(entity);
			return entity;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0002CBA4 File Offset: 0x0002ADA4
		protected override void UpdateIndicator(Entity indicator, Entity source)
		{
			CPatience cpatience;
			if (!base.Require<CPatience>(source, out cpatience))
			{
				return;
			}
			CPosition cposition;
			if (!base.Require<CPosition>(source, out cposition))
			{
				return;
			}
			base.UpdateIndicator(indicator, source);
			base.EntityManager.SetComponentData<CCustomerIndicator>(indicator, new CCustomerIndicator
			{
				HasPatience = cpatience.Active,
				Patience = cpatience.RemainingTime,
				PatienceReason = cpatience.Reason,
				PatienceFactors = cpatience.Factors
			});
			CPosition cposition2 = new CPosition(cposition.Position);
			cposition2.Position += new Vector3(0f, 0.1f, 0f);
			base.EntityManager.SetComponentData<CPosition>(indicator, cposition2);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
