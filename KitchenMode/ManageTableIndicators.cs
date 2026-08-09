using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005A1 RID: 1441
	public class ManageTableIndicators : IndicatorManager
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x00044B77 File Offset: 0x00042D77
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.TableIndicator;
			}
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x00044B7C File Offset: 0x00042D7C
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[]
			{
				typeof(CTableSet),
				typeof(CTablePlace),
				typeof(CPosition)
			});
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x00003F02 File Offset: 0x00002102
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			return true;
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x00044BD8 File Offset: 0x00042DD8
		protected override Entity CreateIndicator(Entity source)
		{
			CPosition cposition;
			if (!base.Require<CPosition>(source, out cposition))
			{
				return default(Entity);
			}
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<CTableSetIndicator>(entity, new CTableSetIndicator
			{
				Count = 0
			});
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition));
			return entity;
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x00044C40 File Offset: 0x00042E40
		protected override void UpdateIndicator(Entity indicator, Entity source)
		{
			CTableSetIndicator ctableSetIndicator;
			if (!base.Require<CTableSetIndicator>(indicator, out ctableSetIndicator))
			{
				return;
			}
			CTableSet ctableSet;
			if (!base.Require<CTableSet>(source, out ctableSet))
			{
				return;
			}
			ctableSetIndicator.Count = ctableSet.ChairCount;
			CTableSetModifier ctableSetModifier;
			if (base.Require<CTableSetModifier>(source, out ctableSetModifier))
			{
				ctableSetIndicator.Decoration = ctableSetModifier.DecorationModifiers;
			}
			else
			{
				ctableSetIndicator.Decoration = DecorationValues.Neutral;
			}
			DynamicBuffer<CTableSetParts> dynamicBuffer;
			if (base.RequireBuffer<CTableSetParts>(source, out dynamicBuffer))
			{
				ctableSetIndicator.InteractionTarget = false;
				for (int i = 0; i < dynamicBuffer.Length; i++)
				{
					CTableSetParts ctableSetParts = dynamicBuffer[i];
					ctableSetIndicator.InteractionTarget |= base.HasComponent<CBeingLookedAt>(ctableSetParts);
					if (ctableSetIndicator.InteractionTarget)
					{
						break;
					}
				}
			}
			base.EntityManager.SetComponentData<CTableSetIndicator>(indicator, ctableSetIndicator);
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
