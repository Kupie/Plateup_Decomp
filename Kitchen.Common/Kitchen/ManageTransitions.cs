using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200033C RID: 828
	[UpdateInGroup(typeof(EndOfFrameGroup), OrderFirst = true)]
	public class ManageTransitions : GenericSystemBase
	{
		// Token: 0x060009CD RID: 2509 RVA: 0x0002B5F2 File Offset: 0x000297F2
		protected override void Initialise()
		{
			base.Initialise();
			this.StageMarkers = base.GetEntityQuery(new ComponentType[] { typeof(ManageTransitions.CTransitionStageMarker) });
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0002B624 File Offset: 0x00029824
		protected override void OnUpdate()
		{
			Entity entity;
			if (base.TryGetSingletonEntity<ManageTransitions.STransitionPopup>(out entity))
			{
				CDeleteTransitionAfterFrames cdeleteTransitionAfterFrames;
				if (base.Require<CDeleteTransitionAfterFrames>(entity, out cdeleteTransitionAfterFrames))
				{
					if (cdeleteTransitionAfterFrames.Frames > 0)
					{
						cdeleteTransitionAfterFrames.Frames--;
						base.Set<CDeleteTransitionAfterFrames>(entity, cdeleteTransitionAfterFrames);
					}
					else
					{
						base.EntityManager.DestroyEntity(entity);
					}
				}
				else if (!base.HasSingleton<SPerformSceneTransition>())
				{
					base.EntityManager.DestroyEntity(entity);
				}
			}
			if (!base.HasSingleton<SPerformSceneTransition>())
			{
				return;
			}
			SPerformSceneTransition singleton = this._SingletonEntityQuery_SPerformSceneTransition_1.GetSingleton<SPerformSceneTransition>();
			Entity singletonEntity = this._SingletonEntityQuery_SPerformSceneTransition_1.GetSingletonEntity();
			SceneType sceneType = ((singleton.NextScene == SceneType.LoadFullAutosave) ? SceneType.Kitchen : singleton.NextScene);
			base.EntityManager.DestroyEntity(this.StageMarkers);
			if (singleton.StageComplete || singleton.Stage == TransitionStage.Request)
			{
				singleton.StageComplete = false;
				switch (singleton.Stage)
				{
				case TransitionStage.Request:
					if (!base.HasSingleton<ManageTransitions.STransitionPopup>())
					{
						this.CreatePopup();
						return;
					}
					if (!this._SingletonEntityQuery_STransitionPopup_2.GetSingleton<ManageTransitions.STransitionPopup>().IsComplete)
					{
						return;
					}
					base.Set<CDeleteTransitionAfterFrames>(this._SingletonEntityQuery_STransitionPopup_2.GetSingletonEntity(), new CDeleteTransitionAfterFrames
					{
						Frames = 5
					});
					base.EntityManager.CreateEntity(new ComponentType[]
					{
						typeof(SClearScene),
						typeof(ManageTransitions.CTransitionStageMarker)
					});
					singleton.Stage = TransitionStage.Clear;
					break;
				case TransitionStage.Clear:
				{
					Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[]
					{
						typeof(SCreateScene),
						typeof(ManageTransitions.CTransitionStageMarker)
					});
					base.EntityManager.SetComponentData<SCreateScene>(entity2, new SCreateScene
					{
						Type = singleton.NextScene
					});
					singleton.Stage = TransitionStage.Create;
					break;
				}
				case TransitionStage.Create:
				case TransitionStage.Complete:
					if (!base.HasSingleton<SCurrentScene>())
					{
						base.World.Add<SCurrentScene>();
					}
					this._SingletonEntityQuery_SCurrentScene_3.SetSingleton<SCurrentScene>(new SCurrentScene
					{
						Type = sceneType
					});
					base.EntityManager.CreateEntity(new ComponentType[] { typeof(CSceneFirstFrame) });
					base.EntityManager.DestroyEntity(singletonEntity);
					return;
				}
				this._SingletonEntityQuery_SPerformSceneTransition_4.SetSingleton<SPerformSceneTransition>(singleton);
			}
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0002B9D4 File Offset: 0x00029BD4
		protected void CreatePopup()
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CRequiresView),
				typeof(ManageTransitions.STransitionPopup),
				typeof(CPosition),
				typeof(CPersistThroughSceneChanges)
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.TransitionPopup,
				ViewMode = ViewMode.Screen
			});
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0002BA78 File Offset: 0x00029C78
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SPerformSceneTransition_1 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPerformSceneTransition>() });
			this._SingletonEntityQuery_STransitionPopup_2 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<ManageTransitions.STransitionPopup>() });
			this._SingletonEntityQuery_SCurrentScene_3 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SCurrentScene>() });
			this._SingletonEntityQuery_SPerformSceneTransition_4 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SPerformSceneTransition>() });
		}

		// Token: 0x040008CF RID: 2255
		private EntityQuery StageMarkers;

		// Token: 0x040008D0 RID: 2256
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPerformSceneTransition_1;

		// Token: 0x040008D1 RID: 2257
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_STransitionPopup_2;

		// Token: 0x040008D2 RID: 2258
		private EntityQuery _SingletonEntityQuery_SCurrentScene_3;

		// Token: 0x040008D3 RID: 2259
		private EntityQuery _SingletonEntityQuery_SPerformSceneTransition_4;

		// Token: 0x0200033D RID: 829
		public struct STransitionPopup : IComponentData
		{
			// Token: 0x040008D4 RID: 2260
			public bool IsComplete;
		}

		// Token: 0x0200033E RID: 830
		private struct CTransitionStageMarker : IComponentData
		{
		}
	}
}
