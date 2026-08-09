using System;
using System.Runtime.InteropServices;
using Kitchen.NetworkSupport;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using WebSocketSharp;

namespace Kitchen
{
	// Token: 0x02000005 RID: 5
	public class AchievementDistributionView : UpdatableObjectView<AchievementDistributionView.ViewData>
	{
		// Token: 0x06000009 RID: 9 RVA: 0x0000226F File Offset: 0x0000046F
		private void CheckForRemoval()
		{
			if (this.IsRemoved && this.IsGranted)
			{
				base.Remove();
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002287 File Offset: 0x00000487
		public override void Remove()
		{
			this.IsRemoved = true;
			this.CheckForRemoval();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002296 File Offset: 0x00000496
		protected override void UpdateData(AchievementDistributionView.ViewData view_data)
		{
			if (view_data.Achievement.IsNullOrEmpty())
			{
				return;
			}
			Achievements.Unlock(view_data.Achievement, true);
			EventLog.Achievements.Report<PlatformEvent>(PlatformEvent.UnlockedAchievement, view_data.Achievement);
			this.IsGranted = true;
			this.CheckForRemoval();
		}

		// Token: 0x04000003 RID: 3
		private bool IsRemoved;

		// Token: 0x04000004 RID: 4
		private bool IsGranted;

		// Token: 0x02000006 RID: 6
		public class UpdateView : ViewSystemBase
		{
			// Token: 0x0600000D RID: 13 RVA: 0x000022D8 File Offset: 0x000004D8
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000010 RID: 16 RVA: 0x000023A1 File Offset: 0x000005A1
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = AchievementDistributionView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000011 RID: 17 RVA: 0x000023D8 File Offset: 0x000005D8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAchievementUnlockEvent>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000005 RID: 5
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000006 RID: 6
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000007 RID: 7
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000012 RID: 18 RVA: 0x0000244B File Offset: 0x0000064B
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CAchievementUnlockEvent evt)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in evt);
				}

				// Token: 0x06000013 RID: 19 RVA: 0x00002468 File Offset: 0x00000668
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000014 RID: 20 RVA: 0x000024AC File Offset: 0x000006AC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_evt.For(i));
					}
				}

				// Token: 0x06000015 RID: 21 RVA: 0x0000252E File Offset: 0x0000072E
				public void ScheduleTimeInitialize(AchievementDistributionView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000016 RID: 22 RVA: 0x00002548 File Offset: 0x00000748
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000007 RID: 7
				public AchievementDistributionView.UpdateView hostInstance;

				// Token: 0x04000008 RID: 8
				private AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000009 RID: 9
				[NativeDisableUnsafePtrRestriction]
				private unsafe AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400000A RID: 10
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000008 RID: 8
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000017 RID: 23 RVA: 0x00002569 File Offset: 0x00000769
					public void ScheduleTimeInitialize(AchievementDistributionView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_evt.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000018 RID: 24 RVA: 0x000025A0 File Offset: 0x000007A0
					public AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new AchievementDistributionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_evt = this.forParameter_evt.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400000B RID: 11
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400000C RID: 12
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400000D RID: 13
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400000E RID: 14
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CAchievementUnlockEvent> forParameter_evt;

					// Token: 0x02000009 RID: 9
					public struct Runtimes
					{
						// Token: 0x0400000F RID: 15
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000010 RID: 16
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000011 RID: 17
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000012 RID: 18
						public LambdaParameterValueProvider_IComponentData<CAchievementUnlockEvent>.Runtime runtime_evt;
					}
				}
			}
		}

		// Token: 0x0200000A RID: 10
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData
		{
			// Token: 0x04000013 RID: 19
			[Key(0)]
			public string Achievement;
		}
	}
}
