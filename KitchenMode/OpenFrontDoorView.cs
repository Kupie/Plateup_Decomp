using System;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000696 RID: 1686
	[Serializable]
	public class OpenFrontDoorView : UpdatableObjectView<OpenFrontDoorView.ViewData>
	{
		// Token: 0x06001317 RID: 4887 RVA: 0x00052370 File Offset: 0x00050570
		protected override void UpdateData(OpenFrontDoorView.ViewData view_data)
		{
			if (this.LayoutView != null && this.LayoutView.Builder != null)
			{
				this.LayoutView.Builder.SetOpenTime(view_data.IsOpenTime);
			}
		}

		// Token: 0x040012E5 RID: 4837
		[Header("References")]
		[SerializeField]
		private LayoutView LayoutView;

		// Token: 0x02000697 RID: 1687
		public class UpdateView : IncrementalViewSystemBase<OpenFrontDoorView.ViewData>
		{
			// Token: 0x06001319 RID: 4889 RVA: 0x000523AC File Offset: 0x000505AC
			protected override void OnUpdate()
			{
				OpenFrontDoorView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(OpenFrontDoorView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.is_open_time = base.Has<SIsDayTime>();
				ForEachLambdaJobDescription entities = base.Entities;
				OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600131B RID: 4891 RVA: 0x00052468 File Offset: 0x00050668
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = OpenFrontDoorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600131C RID: 4892 RVA: 0x000524A0 File Offset: 0x000506A0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadWrite<CLinkedView>(),
					ComponentType.ReadOnly<CLayoutView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040012E6 RID: 4838
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040012E7 RID: 4839
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000699 RID: 1689
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600131F RID: 4895 RVA: 0x00052528 File Offset: 0x00050728
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CLinkedView linked_view, in CLayoutView layout)
				{
					this.<>4__this.SendUpdate(linked_view, new OpenFrontDoorView.ViewData
					{
						IsOpenTime = this.is_open_time
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x06001320 RID: 4896 RVA: 0x00052563 File Offset: 0x00050763
				public void ReadFromDisplayClass(ref OpenFrontDoorView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.is_open_time = displayClass.is_open_time;
				}

				// Token: 0x06001321 RID: 4897 RVA: 0x0005257D File Offset: 0x0005077D
				public void WriteToDisplayClass(ref OpenFrontDoorView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.is_open_time = this.is_open_time;
				}

				// Token: 0x06001322 RID: 4898 RVA: 0x00052598 File Offset: 0x00050798
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06001323 RID: 4899 RVA: 0x000525DC File Offset: 0x000507DC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_layout.For(i));
					}
				}

				// Token: 0x06001324 RID: 4900 RVA: 0x0005265E File Offset: 0x0005085E
				public void ScheduleTimeInitialize(OpenFrontDoorView.UpdateView componentSystem, ref OpenFrontDoorView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06001325 RID: 4901 RVA: 0x00052678 File Offset: 0x00050878
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040012EA RID: 4842
				public OpenFrontDoorView.UpdateView <>4__this;

				// Token: 0x040012EB RID: 4843
				public bool is_open_time;

				// Token: 0x040012EC RID: 4844
				private OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040012ED RID: 4845
				[NativeDisableUnsafePtrRestriction]
				private unsafe OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040012EE RID: 4846
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200069A RID: 1690
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06001326 RID: 4902 RVA: 0x00052699 File Offset: 0x00050899
					public void ScheduleTimeInitialize(OpenFrontDoorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_layout.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06001327 RID: 4903 RVA: 0x000526D0 File Offset: 0x000508D0
					public OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new OpenFrontDoorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_layout = this.forParameter_layout.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040012EF RID: 4847
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040012F0 RID: 4848
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040012F1 RID: 4849
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040012F2 RID: 4850
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLayoutView> forParameter_layout;

					// Token: 0x0200069B RID: 1691
					public struct Runtimes
					{
						// Token: 0x040012F3 RID: 4851
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040012F4 RID: 4852
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040012F5 RID: 4853
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040012F6 RID: 4854
						public LambdaParameterValueProvider_IComponentData<CLayoutView>.Runtime runtime_layout;
					}
				}
			}
		}

		// Token: 0x0200069C RID: 1692
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<OpenFrontDoorView.ViewData>
		{
			// Token: 0x06001328 RID: 4904 RVA: 0x00052741 File Offset: 0x00050941
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<OpenFrontDoorView>(false);
			}

			// Token: 0x06001329 RID: 4905 RVA: 0x0005274A File Offset: 0x0005094A
			public bool IsChangedFrom(OpenFrontDoorView.ViewData check)
			{
				return this.IsOpenTime != check.IsOpenTime;
			}

			// Token: 0x040012F7 RID: 4855
			[Key(0)]
			public bool IsOpenTime;
		}
	}
}
