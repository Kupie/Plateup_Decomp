using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000431 RID: 1073
	public class UpdatePlayerView : ResponsiveViewSystemBase<PlayerView.ViewData, PlayerView.ResponseData>
	{
		// Token: 0x06000C16 RID: 3094 RVA: 0x00036E98 File Offset: 0x00035098
		protected override void OnUpdate()
		{
			UpdatePlayerView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdatePlayerView.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.game_time = this._SingletonEntityQuery_SGameTime_8.GetSingleton<SGameTime>();
			ForEachLambdaJobDescription entities = base.Entities;
			UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00036F68 File Offset: 0x00035168
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdatePlayerView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SGameTime_8 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SGameTime>() });
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00036FD0 File Offset: 0x000351D0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlayer>(),
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadOnly<CInputData>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<CLinkedView>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000B41 RID: 2881
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000B42 RID: 2882
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000B43 RID: 2883
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SGameTime_8;

		// Token: 0x02000434 RID: 1076
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000C1E RID: 3102 RVA: 0x00037090 File Offset: 0x00035290
			internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CPosition pos, in CInputData input_data, in CItemHolder holding, in CLinkedView linked_view, in CPlayer player)
			{
				UpdatePlayerView.<>c__DisplayClass0_1 CS$<>8__locals1 = new UpdatePlayerView.<>c__DisplayClass0_1();
				bool flag = false;
				int num = 0;
				if (this._ComponentDataFromEntity_CAttemptingInteraction_0.HasComponent(entity))
				{
					CAttemptingInteraction cattemptingInteraction = this._ComponentDataFromEntity_CAttemptingInteraction_0[entity];
					flag = cattemptingInteraction.Result == InteractionResult.Performed && cattemptingInteraction.Type == InteractionType.Act;
					num = cattemptingInteraction.Process;
				}
				this.<>4__this.SendUpdate(linked_view, new PlayerView.ViewData
				{
					Inputs = (input_data.IsCaptured ? CInputData.Captured : input_data),
					Speed = player.Speed,
					IsPaused = this.game_time.IsPaused,
					IsHolding = (holding.HeldItem != default(Entity)),
					IsInteracting = flag,
					Process = num,
					InputSource = player.InputSource,
					PlayerID = player.ID
				}, MessageType.ViewUpdate, 0);
				CS$<>8__locals1.result = default(PlayerView.ResponseData);
				if (this.<>4__this.ApplyUpdates(linked_view.Identifier, delegate(PlayerView.ResponseData data)
				{
					CS$<>8__locals1.result = data;
				}, true) && !pos.ForceSnap)
				{
					pos.Position = CS$<>8__locals1.result.Position;
					pos.Rotation = CS$<>8__locals1.result.Rotation;
				}
			}

			// Token: 0x06000C1F RID: 3103 RVA: 0x000371E7 File Offset: 0x000353E7
			public void ReadFromDisplayClass(ref UpdatePlayerView.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.game_time = displayClass.game_time;
			}

			// Token: 0x06000C20 RID: 3104 RVA: 0x00037201 File Offset: 0x00035401
			public void WriteToDisplayClass(ref UpdatePlayerView.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.game_time = this.game_time;
			}

			// Token: 0x06000C21 RID: 3105 RVA: 0x0003721C File Offset: 0x0003541C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000C22 RID: 3106 RVA: 0x00037260 File Offset: 0x00035460
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_input_data.For(i), runtimes.runtime_holding.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x06000C23 RID: 3107 RVA: 0x0003730F File Offset: 0x0003550F
			public void ScheduleTimeInitialize(UpdatePlayerView componentSystem, ref UpdatePlayerView.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CAttemptingInteraction_0 = componentSystem.GetComponentDataFromEntity<CAttemptingInteraction>(true);
			}

			// Token: 0x06000C24 RID: 3108 RVA: 0x00037334 File Offset: 0x00035534
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000B47 RID: 2887
			public UpdatePlayerView <>4__this;

			// Token: 0x04000B48 RID: 2888
			public SGameTime game_time;

			// Token: 0x04000B49 RID: 2889
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CAttemptingInteraction> _ComponentDataFromEntity_CAttemptingInteraction_0;

			// Token: 0x04000B4A RID: 2890
			private UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000B4B RID: 2891
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000B4C RID: 2892
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000435 RID: 1077
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000C25 RID: 3109 RVA: 0x00037358 File Offset: 0x00035558
				public void ScheduleTimeInitialize(UpdatePlayerView componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_input_data.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holding.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000C26 RID: 3110 RVA: 0x000373C0 File Offset: 0x000355C0
				public UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdatePlayerView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_input_data = this.forParameter_input_data.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holding = this.forParameter_holding.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000B4D RID: 2893
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000B4E RID: 2894
				[ReadOnly]
				private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

				// Token: 0x04000B4F RID: 2895
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000B50 RID: 2896
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CInputData> forParameter_input_data;

				// Token: 0x04000B51 RID: 2897
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holding;

				// Token: 0x04000B52 RID: 2898
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x04000B53 RID: 2899
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x02000436 RID: 1078
				public struct Runtimes
				{
					// Token: 0x04000B54 RID: 2900
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000B55 RID: 2901
					public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

					// Token: 0x04000B56 RID: 2902
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000B57 RID: 2903
					public LambdaParameterValueProvider_IComponentData<CInputData>.Runtime runtime_input_data;

					// Token: 0x04000B58 RID: 2904
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holding;

					// Token: 0x04000B59 RID: 2905
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

					// Token: 0x04000B5A RID: 2906
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}
		}
	}
}
