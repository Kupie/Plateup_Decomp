using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000198 RID: 408
	public abstract class IndicatorManager : GenericSystemBase
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000552 RID: 1362
		protected abstract ViewType ViewType { get; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		protected virtual ViewMode ViewMode
		{
			get
			{
				return ViewMode.WorldToScreen;
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00015F4B File Offset: 0x0001414B
		protected override void Initialise()
		{
			base.Initialise();
			this.Candidates = this.GetCandidateQuery();
			base.RequireForUpdate(this.GetCandidateQuery());
		}

		// Token: 0x06000555 RID: 1365
		protected abstract EntityQuery GetCandidateQuery();

		// Token: 0x06000556 RID: 1366 RVA: 0x00015F6C File Offset: 0x0001416C
		protected override void OnUpdate()
		{
			foreach (Entity entity in this.Candidates.ToEntityArray(Allocator.Temp))
			{
				CHasIndicator chasIndicator;
				if (base.Require<CHasIndicator>(entity, out chasIndicator))
				{
					if (chasIndicator.IndicatorType == this.ViewType)
					{
						if (this.ShouldLoseIndicator(entity))
						{
							this.DestroyIndicator(chasIndicator.Indicator, entity);
							base.EntityManager.RemoveComponent<CHasIndicator>(entity);
						}
						else
						{
							this.UpdateIndicator(chasIndicator.Indicator, entity);
						}
					}
				}
				else if (this.ShouldHaveIndicator(entity))
				{
					StatTracker.Main.Report<float, int>(StatType.IndicatorCreated, base.Time.RealTotalTime, 1);
					Entity entity2 = this.CreateIndicator(entity);
					if (entity2 != default(Entity))
					{
						base.EntityManager.AddComponentData<CHasIndicator>(entity, new CHasIndicator
						{
							Indicator = entity2,
							IndicatorType = this.ViewType
						});
					}
					else
					{
						Debug.LogWarning(string.Format("Failed to create indicator for {0} ({1})", entity, this));
					}
				}
			}
		}

		// Token: 0x06000557 RID: 1367
		protected abstract bool ShouldHaveIndicator(Entity candidate);

		// Token: 0x06000558 RID: 1368 RVA: 0x000160A8 File Offset: 0x000142A8
		protected virtual bool ShouldLoseIndicator(Entity candidate)
		{
			return !this.ShouldHaveIndicator(candidate);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x000160B4 File Offset: 0x000142B4
		protected virtual Entity CreateIndicator(Entity source)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CIndicator) });
			base.EntityManager.AddComponentData<CIndicator>(entity, new CIndicator
			{
				Source = source
			});
			base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				ViewMode = this.ViewMode,
				Type = this.ViewType
			});
			return entity;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00016144 File Offset: 0x00014344
		protected virtual void DestroyIndicator(Entity indicator, Entity source)
		{
			base.EntityManager.DestroyEntity(indicator);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000034D0 File Offset: 0x000016D0
		protected virtual void UpdateIndicator(Entity indicator, Entity source)
		{
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000482 RID: 1154
		private EntityQuery Candidates;
	}
}
