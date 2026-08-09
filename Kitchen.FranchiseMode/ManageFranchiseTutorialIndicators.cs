using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200005A RID: 90
	public class ManageFranchiseTutorialIndicators : IndicatorManager
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00006CDC File Offset: 0x00004EDC
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.KitchenTutorialInfo;
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00006DE8 File Offset: 0x00004FE8
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CFranchiseTutorialPrompt) });
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00006E0C File Offset: 0x0000500C
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			return (base.Has<CBeingLookedAt>(candidate) || base.Has<CBeingActedOn>(candidate) || base.Has<CBeingGrabbed>(candidate)) && !base.Has<ManageFranchiseTutorialIndicators.CHideIndicator>(candidate) && base.Require<CPosition>(candidate, out this.Position) && base.Require<CFranchiseTutorialPrompt>(candidate, out this.Prompt);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00006E64 File Offset: 0x00005064
		protected override Entity CreateIndicator(Entity source)
		{
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(new Vector3(0f, 0f, -1f) + this.Position.Position));
			base.EntityManager.AddComponentData<CFranchiseTutorialIndicator>(entity, new CFranchiseTutorialIndicator
			{
				LocalisationKey = this.Prompt.LocalisationKey
			});
			return entity;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00006CD4 File Offset: 0x00004ED4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000DD RID: 221
		private EntityQuery RebuildRequests;

		// Token: 0x040000DE RID: 222
		private CPosition Position;

		// Token: 0x040000DF RID: 223
		private CFranchiseTutorialPrompt Prompt;

		// Token: 0x0200005B RID: 91
		public struct CHideIndicator : IComponentData
		{
		}
	}
}
