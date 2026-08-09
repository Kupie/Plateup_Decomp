using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000012 RID: 18
	public class HandlePostgameQuitEvent : PostgameSystemBase
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00004292 File Offset: 0x00002492
		protected override void Initialise()
		{
			base.Initialise();
			this.Quits = base.GetEntityQuery(new ComponentType[] { typeof(CRequestQuitEvent) });
			base.RequireForUpdate(this.Quits);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000042D0 File Offset: 0x000024D0
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Quits);
			base.Set<DeleteSave.SApplyEndOfGameActions>();
			if (!this._SingletonEntityQuery_SEndgameStats_19.GetSingleton<SEndgameStats>().IsFranchiseCreation)
			{
				base.StartSceneTransition(SceneType.Franchise);
				return;
			}
			base.EntityManager.AddComponent<CSceneChangeData>(this._SingletonEntityQuery_SEndgameStats_19.GetSingletonEntity());
			base.StartSceneTransition(SceneType.FranchiseBuilder);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004368 File Offset: 0x00002568
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SEndgameStats_19 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
		}

		// Token: 0x0400001E RID: 30
		private EntityQuery Quits;

		// Token: 0x0400001F RID: 31
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_19;
	}
}
