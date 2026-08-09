using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200019E RID: 414
	public class ManageGenericPromptIndicators : IndicatorManager
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00016242 File Offset: 0x00014442
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.GenericIndicator;
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00016246 File Offset: 0x00014446
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CRequiresGenericInputIndicator) });
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001626C File Offset: 0x0001446C
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			CBeingLookedAt cbeingLookedAt;
			CPlayer cplayer;
			return !base.Has<CHideView>(candidate) && !base.Has<CRemoveGenericInputIndicator>(candidate) && base.Require<CBeingLookedAt>(candidate, out cbeingLookedAt) && base.Require<CPlayer>(cbeingLookedAt.Interactor, out cplayer) && (!base.Has<CUserGeneratedContentInput>(candidate) || GameData.Main.IsUserGeneratedContentAllowed);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x000162C8 File Offset: 0x000144C8
		protected override void DestroyIndicator(Entity indicator, Entity source)
		{
			base.DestroyIndicator(indicator, source);
			if (base.Has<CRemoveGenericInputIndicator>(source))
			{
				base.EntityManager.RemoveComponent<CRequiresGenericInputIndicator>(source);
				base.EntityManager.RemoveComponent<CRemoveGenericInputIndicator>(source);
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00016308 File Offset: 0x00014508
		protected override Entity CreateIndicator(Entity source)
		{
			CPosition cposition;
			if (!base.Require<CPosition>(source, out cposition))
			{
				return default(Entity);
			}
			CGenericInputIndicatorOffset cgenericInputIndicatorOffset;
			base.Require<CGenericInputIndicatorOffset>(source, out cgenericInputIndicatorOffset);
			CBeingLookedAt cbeingLookedAt;
			if (!base.Require<CBeingLookedAt>(source, out cbeingLookedAt))
			{
				return default(Entity);
			}
			CPlayer cplayer;
			if (!base.Require<CPlayer>(cbeingLookedAt.Interactor, out cplayer))
			{
				return default(Entity);
			}
			CRequiresGenericInputIndicator crequiresGenericInputIndicator;
			if (!base.Require<CRequiresGenericInputIndicator>(source, out crequiresGenericInputIndicator))
			{
				return default(Entity);
			}
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition + cgenericInputIndicatorOffset.Offset));
			base.EntityManager.AddComponentData<CGenericInputIndicator>(entity, new CGenericInputIndicator
			{
				CreateForPlayer = cplayer.ID,
				Message = crequiresGenericInputIndicator.Message
			});
			return entity;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001623A File Offset: 0x0001443A
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
