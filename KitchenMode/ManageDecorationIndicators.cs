using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000F7 RID: 247
	public class ManageDecorationIndicators : IndicatorManager
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000B811 File Offset: 0x00009A11
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.DecorationIndicator;
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000B815 File Offset: 0x00009A15
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[]
			{
				typeof(CGivesDecoration),
				typeof(CPosition)
			});
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000B84F File Offset: 0x00009A4F
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			return !base.Has<CHeldBy>(candidate);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000B860 File Offset: 0x00009A60
		protected override Entity CreateIndicator(Entity source)
		{
			CGivesDecoration cgivesDecoration;
			if (!base.Require<CGivesDecoration>(source, out cgivesDecoration))
			{
				return default(Entity);
			}
			CPosition cposition;
			if (!base.Require<CPosition>(source, out cposition))
			{
				return default(Entity);
			}
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<CDecorationIndicator>(entity, new CDecorationIndicator
			{
				DecorationValues = cgivesDecoration.DecorationValues
			});
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition));
			return entity;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000B8E4 File Offset: 0x00009AE4
		protected override void UpdateIndicator(Entity indicator, Entity source)
		{
			base.UpdateIndicator(indicator, source);
			CGivesDecoration cgivesDecoration;
			if (!base.Require<CGivesDecoration>(source, out cgivesDecoration))
			{
				return;
			}
			base.EntityManager.SetComponentData<CDecorationIndicator>(indicator, new CDecorationIndicator
			{
				DecorationValues = cgivesDecoration.DecorationValues
			});
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
