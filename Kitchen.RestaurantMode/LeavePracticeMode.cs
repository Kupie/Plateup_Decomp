using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000177 RID: 375
	public class LeavePracticeMode : GameSystemBase
	{
		// Token: 0x060004D9 RID: 1241 RVA: 0x00015F38 File Offset: 0x00014138
		protected override void OnUpdate()
		{
			if (!base.Has<SPracticeMode>())
			{
				return;
			}
			if (!base.Has<LeavePracticeMode.SLeavePracticeView>())
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(CPosition),
					typeof(CRequiresView),
					typeof(LeavePracticeMode.SLeavePracticeView),
					typeof(CCaptureInput),
					typeof(CCapturePassthrough)
				});
				base.EntityManager.AddComponentData<CCaptureInput>(entity, new CCaptureInput
				{
					AllUsers = true
				});
				base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(0.5f, 0.95f, 0f));
				base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
				{
					Type = ViewType.EndPractice,
					ViewMode = ViewMode.Screen
				});
			}
			if (this._SingletonEntityQuery_SLeavePracticeView_40.GetSingleton<LeavePracticeMode.SLeavePracticeView>().Ready)
			{
				Entity entity2 = base.Set<CPreservePlayerPositionFlag>();
				base.Set<CPersistThroughSceneChanges>(entity2);
				base.EntityManager.DestroyEntity(this._SingletonEntityQuery_SLeavePracticeView_40.GetSingletonEntity());
				base.TransitionUtilities.StartTransition(SceneType.LoadFullAutosave);
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0001611B File Offset: 0x0001431B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SLeavePracticeView_40 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<LeavePracticeMode.SLeavePracticeView>() });
		}

		// Token: 0x04000386 RID: 902
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SLeavePracticeView_40;

		// Token: 0x02000178 RID: 376
		public struct SLeavePracticeView : IComponentData
		{
			// Token: 0x04000387 RID: 903
			public bool Ready;
		}
	}
}
