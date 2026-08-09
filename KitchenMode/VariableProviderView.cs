using System;
using System.Runtime.InteropServices;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200035C RID: 860
	[Serializable]
	public class VariableProviderView : UpdatableObjectView<VariableProviderView.ViewData>
	{
		// Token: 0x060009E9 RID: 2537 RVA: 0x00028263 File Offset: 0x00026463
		protected override void UpdateData(VariableProviderView.ViewData view_data)
		{
			this.Animator.SetInteger(VariableProviderView.ID, view_data.ProviderID);
			this.Animator.SetInteger(VariableProviderView.Index, view_data.ProviderIndex);
		}

		// Token: 0x0400092B RID: 2347
		[Header("References")]
		[SerializeField]
		public Animator Animator;

		// Token: 0x0400092C RID: 2348
		private static readonly int ID = Animator.StringToHash("ID");

		// Token: 0x0400092D RID: 2349
		private static readonly int Index = Animator.StringToHash("Index");

		// Token: 0x0200035D RID: 861
		public class UpdateView : IncrementalViewSystemBase<VariableProviderView.ViewData>
		{
			// Token: 0x060009EC RID: 2540 RVA: 0x000282BC File Offset: 0x000264BC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060009EF RID: 2543 RVA: 0x0002838C File Offset: 0x0002658C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = VariableProviderView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060009F0 RID: 2544 RVA: 0x000283C4 File Offset: 0x000265C4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CVariableProvider>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400092E RID: 2350
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400092F RID: 2351
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200035E RID: 862
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060009F1 RID: 2545 RVA: 0x00028437 File Offset: 0x00026637
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CVariableProvider vp, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in vp, in linked_view);
				}

				// Token: 0x060009F2 RID: 2546 RVA: 0x00028454 File Offset: 0x00026654
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060009F3 RID: 2547 RVA: 0x00028498 File Offset: 0x00026698
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_vp.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060009F4 RID: 2548 RVA: 0x0002851A File Offset: 0x0002671A
				public void ScheduleTimeInitialize(VariableProviderView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060009F5 RID: 2549 RVA: 0x00028534 File Offset: 0x00026734
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000930 RID: 2352
				public VariableProviderView.UpdateView hostInstance;

				// Token: 0x04000931 RID: 2353
				private VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000932 RID: 2354
				[NativeDisableUnsafePtrRestriction]
				private unsafe VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000933 RID: 2355
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200035F RID: 863
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060009F6 RID: 2550 RVA: 0x00028555 File Offset: 0x00026755
					public void ScheduleTimeInitialize(VariableProviderView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_vp.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060009F7 RID: 2551 RVA: 0x0002858C File Offset: 0x0002678C
					public VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new VariableProviderView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_vp = this.forParameter_vp.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000934 RID: 2356
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000935 RID: 2357
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000936 RID: 2358
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CVariableProvider> forParameter_vp;

					// Token: 0x04000937 RID: 2359
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x02000360 RID: 864
					public struct Runtimes
					{
						// Token: 0x04000938 RID: 2360
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000939 RID: 2361
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400093A RID: 2362
						public LambdaParameterValueProvider_IComponentData<CVariableProvider>.Runtime runtime_vp;

						// Token: 0x0400093B RID: 2363
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x02000361 RID: 865
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<VariableProviderView.ViewData>
		{
			// Token: 0x060009F8 RID: 2552 RVA: 0x000285FD File Offset: 0x000267FD
			public bool IsChangedFrom(VariableProviderView.ViewData check)
			{
				return this.ProviderID != check.ProviderID || this.ProviderIndex != check.ProviderIndex;
			}

			// Token: 0x060009F9 RID: 2553 RVA: 0x00028620 File Offset: 0x00026820
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<VariableProviderView>(false);
			}

			// Token: 0x0400093C RID: 2364
			[Key(0)]
			public int ProviderID;

			// Token: 0x0400093D RID: 2365
			[Key(1)]
			public int ProviderIndex;
		}
	}
}
