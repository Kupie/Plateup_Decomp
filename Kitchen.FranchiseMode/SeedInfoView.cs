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
	// Token: 0x020000CE RID: 206
	[Serializable]
	public class SeedInfoView : UpdatableObjectView<SeedInfoView.ViewData>
	{
		// Token: 0x06000233 RID: 563 RVA: 0x0000E30D File Offset: 0x0000C50D
		protected override void UpdateData(SeedInfoView.ViewData data)
		{
			if (this.Flower != null)
			{
				this.Flower.SetActive(data.IsSeedOverride);
			}
			if (this.FunctionMode != null)
			{
				this.FunctionMode.SetActive(data.IsFunctionMode);
			}
		}

		// Token: 0x0400020C RID: 524
		[Header("References")]
		[SerializeField]
		private GameObject Flower;

		// Token: 0x0400020D RID: 525
		[SerializeField]
		private GameObject FunctionMode;

		// Token: 0x020000CF RID: 207
		public class UpdateView : IncrementalViewSystemBase<SeedInfoView.ViewData>
		{
			// Token: 0x06000235 RID: 565 RVA: 0x0000E358 File Offset: 0x0000C558
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000238 RID: 568 RVA: 0x0000E41C File Offset: 0x0000C61C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = SeedInfoView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000239 RID: 569 RVA: 0x0000E454 File Offset: 0x0000C654
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CSeededRunInfo>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400020E RID: 526
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400020F RID: 527
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020000D0 RID: 208
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600023A RID: 570 RVA: 0x0000E4C7 File Offset: 0x0000C6C7
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view, [In] ref CSeededRunInfo info)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view, in info);
				}

				// Token: 0x0600023B RID: 571 RVA: 0x0000E4E4 File Offset: 0x0000C6E4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600023C RID: 572 RVA: 0x0000E528 File Offset: 0x0000C728
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_info.For(i));
					}
				}

				// Token: 0x0600023D RID: 573 RVA: 0x0000E5AA File Offset: 0x0000C7AA
				public void ScheduleTimeInitialize(SeedInfoView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600023E RID: 574 RVA: 0x0000E5C4 File Offset: 0x0000C7C4
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000210 RID: 528
				public SeedInfoView.UpdateView hostInstance;

				// Token: 0x04000211 RID: 529
				private SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000212 RID: 530
				[NativeDisableUnsafePtrRestriction]
				private unsafe SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000213 RID: 531
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000D1 RID: 209
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600023F RID: 575 RVA: 0x0000E5E5 File Offset: 0x0000C7E5
					public void ScheduleTimeInitialize(SeedInfoView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000240 RID: 576 RVA: 0x0000E61C File Offset: 0x0000C81C
					public SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SeedInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000214 RID: 532
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000215 RID: 533
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000216 RID: 534
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x04000217 RID: 535
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CSeededRunInfo> forParameter_info;

					// Token: 0x020000D2 RID: 210
					public struct Runtimes
					{
						// Token: 0x04000218 RID: 536
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000219 RID: 537
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400021A RID: 538
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x0400021B RID: 539
						public LambdaParameterValueProvider_IComponentData<CSeededRunInfo>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x020000D3 RID: 211
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<SeedInfoView.ViewData>
		{
			// Token: 0x06000241 RID: 577 RVA: 0x0000E68D File Offset: 0x0000C88D
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<SeedInfoView>(false);
			}

			// Token: 0x06000242 RID: 578 RVA: 0x0000E696 File Offset: 0x0000C896
			public bool IsChangedFrom(SeedInfoView.ViewData check)
			{
				return this.IsSeedOverride != check.IsSeedOverride || this.IsFunctionMode != check.IsFunctionMode;
			}

			// Token: 0x0400021C RID: 540
			[Key(0)]
			public bool IsSeedOverride;

			// Token: 0x0400021D RID: 541
			[Key(1)]
			public bool IsFunctionMode;
		}
	}
}
