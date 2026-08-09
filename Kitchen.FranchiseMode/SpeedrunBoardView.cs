using System;
using System.Runtime.InteropServices;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000136 RID: 310
	[Serializable]
	public class SpeedrunBoardView : UpdatableObjectView<SpeedrunBoardView.ViewData>
	{
		// Token: 0x06000385 RID: 901 RVA: 0x00015300 File Offset: 0x00013500
		protected override void UpdateData(SpeedrunBoardView.ViewData data)
		{
			string text = "??:??:??";
			string text2 = "?";
			if (data.Valid)
			{
				string text3 = (((double)data.Percentile <= 0.01) ? "0.0" : "0");
				text2 = (data.Percentile * 100f).ToString(text3);
				text = SpeedrunScore.FromMilliseconds(data.DurationMilliseconds).ToString();
			}
			this.Duration.text = text;
			this.Position.text = base.Localisation["STATS_TOP", new object[] { text2 }];
		}

		// Token: 0x04000336 RID: 822
		[Header("References")]
		[SerializeField]
		private TextMeshPro Position;

		// Token: 0x04000337 RID: 823
		[SerializeField]
		private TextMeshPro Duration;

		// Token: 0x02000137 RID: 311
		public class UpdateView : IncrementalViewSystemBase<SpeedrunBoardView.ViewData>
		{
			// Token: 0x06000387 RID: 903 RVA: 0x000153AC File Offset: 0x000135AC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600038A RID: 906 RVA: 0x00015488 File Offset: 0x00013688
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = SpeedrunBoardView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600038B RID: 907 RVA: 0x000154C0 File Offset: 0x000136C0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CSpeedrunBoard>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000338 RID: 824
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000339 RID: 825
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000138 RID: 312
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600038C RID: 908 RVA: 0x00015533 File Offset: 0x00013733
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view);
				}

				// Token: 0x0600038D RID: 909 RVA: 0x0001554C File Offset: 0x0001374C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600038E RID: 910 RVA: 0x00015590 File Offset: 0x00013790
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i));
					}
				}

				// Token: 0x0600038F RID: 911 RVA: 0x00015603 File Offset: 0x00013803
				public void ScheduleTimeInitialize(SpeedrunBoardView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000390 RID: 912 RVA: 0x0001561C File Offset: 0x0001381C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400033A RID: 826
				public SpeedrunBoardView.UpdateView hostInstance;

				// Token: 0x0400033B RID: 827
				private SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400033C RID: 828
				[NativeDisableUnsafePtrRestriction]
				private unsafe SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400033D RID: 829
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000139 RID: 313
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000391 RID: 913 RVA: 0x0001563D File Offset: 0x0001383D
					public void ScheduleTimeInitialize(SpeedrunBoardView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000392 RID: 914 RVA: 0x00015668 File Offset: 0x00013868
					public SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SpeedrunBoardView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400033E RID: 830
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400033F RID: 831
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000340 RID: 832
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x0200013A RID: 314
					public struct Runtimes
					{
						// Token: 0x04000341 RID: 833
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000342 RID: 834
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000343 RID: 835
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;
					}
				}
			}
		}

		// Token: 0x0200013B RID: 315
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<SpeedrunBoardView.ViewData>
		{
			// Token: 0x06000393 RID: 915 RVA: 0x000156C4 File Offset: 0x000138C4
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<SpeedrunBoardView>(false);
			}

			// Token: 0x06000394 RID: 916 RVA: 0x000156CD File Offset: 0x000138CD
			public bool IsChangedFrom(SpeedrunBoardView.ViewData check)
			{
				return this.Valid != check.Valid || this.DurationMilliseconds != check.DurationMilliseconds || (double)Math.Abs(this.Percentile - check.Percentile) > 0.0001;
			}

			// Token: 0x04000344 RID: 836
			[Key(0)]
			public bool Valid;

			// Token: 0x04000345 RID: 837
			[Key(1)]
			public float Percentile;

			// Token: 0x04000346 RID: 838
			[Key(2)]
			public int DurationMilliseconds;
		}
	}
}
