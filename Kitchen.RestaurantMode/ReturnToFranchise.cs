using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000139 RID: 313
	public class ReturnToFranchise : GameOverSystem
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x00012D7C File Offset: 0x00010F7C
		protected override void OnUpdate()
		{
			new EntityContext(base.EntityManager);
			base.StartSceneTransition(SceneType.Postgame);
			if (!base.HasSingleton<SGameLossReason>())
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(SGameLossReason),
					typeof(CSceneChangeData)
				});
				base.EntityManager.SetComponentData<SGameLossReason>(entity, new SGameLossReason
				{
					Reason = this._SingletonEntityQuery_SGameOver_35.GetSingleton<SGameOver>().Reason
				});
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00012E50 File Offset: 0x00011050
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SGameOver_35 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SGameOver>() });
		}

		// Token: 0x040002D8 RID: 728
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SGameOver_35;
	}
}
