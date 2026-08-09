using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000057 RID: 87
	[UpdateBefore(typeof(RebuildKitchen))]
	public class ManageFranchiseKitchenIndicators : IndicatorManager
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00006CDC File Offset: 0x00004EDC
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.KitchenTutorialInfo;
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00006CE0 File Offset: 0x00004EE0
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CFranchiseKitchenTutorialPrompt) });
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00006D04 File Offset: 0x00004F04
		protected override void Initialise()
		{
			base.Initialise();
			this.RebuildRequests = base.GetEntityQuery(new ComponentType[] { typeof(RebuildKitchen.CRebuildKitchen) });
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00006D34 File Offset: 0x00004F34
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			return (base.Has<CBeingLookedAt>(candidate) || base.Has<CBeingActedOn>(candidate) || base.Has<CBeingGrabbed>(candidate)) && base.Has<CPosition>(candidate) && this.RebuildRequests.IsEmpty;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00006D70 File Offset: 0x00004F70
		protected override Entity CreateIndicator(Entity source)
		{
			int num = AssetReference.DishSteak;
			RebuildKitchen.SCurrentKitchen scurrentKitchen;
			if (base.TryGetSingleton<RebuildKitchen.SCurrentKitchen>(out scurrentKitchen))
			{
				num = scurrentKitchen.Dish;
			}
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(new Vector3(2f, 0f, 2f)));
			base.EntityManager.AddComponentData<CFranchiseKitchenIndicator>(entity, new CFranchiseKitchenIndicator
			{
				Dish = num
			});
			return entity;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00006CD4 File Offset: 0x00004ED4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000DA RID: 218
		private EntityQuery RebuildRequests;
	}
}
