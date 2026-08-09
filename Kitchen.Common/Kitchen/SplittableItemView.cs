using System;
using System.Runtime.InteropServices;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020002C8 RID: 712
	[Serializable]
	public class SplittableItemView : UpdatableObjectView<SplittableItemView.ViewData>
	{
		// Token: 0x060008CD RID: 2253 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void UpdateData(SplittableItemView.ViewData data)
		{
		}

		// Token: 0x020002C9 RID: 713
		public class UpdateView : IncrementalViewSystemBase<SplittableItemView.ViewData>
		{
			// Token: 0x060008CF RID: 2255 RVA: 0x00024988 File Offset: 0x00022B88
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060008D2 RID: 2258 RVA: 0x00024A50 File Offset: 0x00022C50
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = SplittableItemView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060008D3 RID: 2259 RVA: 0x00024A88 File Offset: 0x00022C88
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CSplittableItem>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400078A RID: 1930
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400078B RID: 1931
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020002CA RID: 714
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060008D4 RID: 2260 RVA: 0x00024AFB File Offset: 0x00022CFB
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CSplittableItem item, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in item, in linked_view);
				}

				// Token: 0x060008D5 RID: 2261 RVA: 0x00024B18 File Offset: 0x00022D18
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060008D6 RID: 2262 RVA: 0x00024B5C File Offset: 0x00022D5C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_item.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060008D7 RID: 2263 RVA: 0x00024BDE File Offset: 0x00022DDE
				public void ScheduleTimeInitialize(SplittableItemView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060008D8 RID: 2264 RVA: 0x00024BF8 File Offset: 0x00022DF8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400078C RID: 1932
				public SplittableItemView.UpdateView hostInstance;

				// Token: 0x0400078D RID: 1933
				private SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400078E RID: 1934
				[NativeDisableUnsafePtrRestriction]
				private unsafe SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400078F RID: 1935
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020002CB RID: 715
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060008D9 RID: 2265 RVA: 0x00024C19 File Offset: 0x00022E19
					public void ScheduleTimeInitialize(SplittableItemView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060008DA RID: 2266 RVA: 0x00024C50 File Offset: 0x00022E50
					public SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SplittableItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000790 RID: 1936
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000791 RID: 1937
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000792 RID: 1938
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CSplittableItem> forParameter_item;

					// Token: 0x04000793 RID: 1939
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020002CC RID: 716
					public struct Runtimes
					{
						// Token: 0x04000794 RID: 1940
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000795 RID: 1941
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000796 RID: 1942
						public LambdaParameterValueProvider_IComponentData<CSplittableItem>.Runtime runtime_item;

						// Token: 0x04000797 RID: 1943
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x020002CD RID: 717
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<SplittableItemView.ViewData>
		{
			// Token: 0x060008DB RID: 2267 RVA: 0x00024CC1 File Offset: 0x00022EC1
			public bool IsChangedFrom(SplittableItemView.ViewData check)
			{
				return this.Remaining != check.Remaining || this.Total != check.Total;
			}

			// Token: 0x060008DC RID: 2268 RVA: 0x00024CE4 File Offset: 0x00022EE4
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<SplittableItemView>(false);
			}

			// Token: 0x04000798 RID: 1944
			[Key(0)]
			public int Remaining;

			// Token: 0x04000799 RID: 1945
			[Key(1)]
			public int Total;
		}
	}
}
