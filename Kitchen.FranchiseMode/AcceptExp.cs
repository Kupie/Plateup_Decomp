using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000120 RID: 288
	public class AcceptExp : InteractionSystem
	{
		// Token: 0x06000346 RID: 838 RVA: 0x00013F60 File Offset: 0x00012160
		protected override void Initialise()
		{
			this.Grants = base.GetEntityQuery(new ComponentType[] { typeof(CExpGrant) });
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00013F8A File Offset: 0x0001218A
		protected override bool BeforeRun()
		{
			base.BeforeRun();
			if (base.HasSingleton<SEndgameStats>())
			{
				return false;
			}
			this.NewGrantAmount = 0;
			return true;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00013FA5 File Offset: 0x000121A5
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CExpGrantAppliance>(data.Target, out this.Grant);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00013FB9 File Offset: 0x000121B9
		protected override void Perform(ref InteractionData data)
		{
			this.NewGrantAmount += this.Grant.Amount;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00013FD4 File Offset: 0x000121D4
		protected override void AfterRun()
		{
			base.AfterRun();
			if (this.NewGrantAmount > 0)
			{
				base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(SEndgameStats),
					typeof(CSceneChangeData),
					typeof(CEndgameUnlock)
				});
				this._SingletonEntityQuery_SEndgameStats_17.SetSingleton<SEndgameStats>(new SEndgameStats
				{
					ExpGrant = this.NewGrantAmount,
					IsExpGrant = true
				});
				base.StartSceneTransition(SceneType.Postgame);
				foreach (Entity entity in this.Grants.ToEntityArray(Allocator.Temp))
				{
					CExpGrant component = base.GetComponent<CExpGrant>(entity);
					component.IsGranted = true;
					base.EntityManager.SetComponentData<CExpGrant>(entity, component);
				}
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0001415C File Offset: 0x0001235C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SEndgameStats_17 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SEndgameStats>() });
		}

		// Token: 0x040002F8 RID: 760
		private int NewGrantAmount;

		// Token: 0x040002F9 RID: 761
		private CExpGrantAppliance Grant;

		// Token: 0x040002FA RID: 762
		private EntityQuery Grants;

		// Token: 0x040002FB RID: 763
		private EntityQuery _SingletonEntityQuery_SEndgameStats_17;
	}
}
