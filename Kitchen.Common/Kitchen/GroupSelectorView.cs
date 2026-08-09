using System;
using System.Runtime.InteropServices;
using MessagePack;
using Shapes;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000FC RID: 252
	[Serializable]
	public class GroupSelectorView : UpdatableObjectView<GroupSelectorView.ViewData>
	{
		// Token: 0x060002DB RID: 731 RVA: 0x0000C3B8 File Offset: 0x0000A5B8
		protected override void UpdateData(GroupSelectorView.ViewData view_data)
		{
			view_data.Bounds = new Bounds(view_data.Bounds.center + Vector3.up * 0.1f, view_data.Bounds.size);
			GroupSelectorView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.Data.Bounds != data.Bounds)
			{
				Vector3 min = this.Data.Bounds.min;
				min.y = this.Data.Bounds.center.y;
				this.Progress.transform.position = min;
				this.Border.transform.position = this.Data.Bounds.center;
				this.ProgressMaxWidth = this.Data.Bounds.size.x;
				this.Progress.Height = this.Data.Bounds.size.z;
				this.Border.Width = this.Data.Bounds.size.x;
				this.Border.Height = this.Data.Bounds.size.z;
				this.Progress.Width = this.ProgressMaxWidth * this.Data.Progress;
			}
			if (this.Data.Progress != data.Progress)
			{
				this.Progress.Width = this.ProgressMaxWidth * this.Data.Progress;
			}
		}

		// Token: 0x04000272 RID: 626
		[SerializeField]
		[Header("References")]
		private Rectangle Border;

		// Token: 0x04000273 RID: 627
		[SerializeField]
		private Rectangle Progress;

		// Token: 0x04000274 RID: 628
		[Header("State")]
		private float ProgressMaxWidth;

		// Token: 0x04000275 RID: 629
		private GroupSelectorView.ViewData Data;

		// Token: 0x020000FD RID: 253
		public class UpdateView : IncrementalViewSystemBase<GroupSelectorView.ViewData>
		{
			// Token: 0x060002DD RID: 733 RVA: 0x0000C554 File Offset: 0x0000A754
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060002E0 RID: 736 RVA: 0x0000C62D File Offset: 0x0000A82D
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = GroupSelectorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060002E1 RID: 737 RVA: 0x0000C664 File Offset: 0x0000A864
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CGroupSelector>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000276 RID: 630
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000277 RID: 631
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020000FE RID: 254
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060002E2 RID: 738 RVA: 0x0000C6D7 File Offset: 0x0000A8D7
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CGroupSelector selector)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in selector);
				}

				// Token: 0x060002E3 RID: 739 RVA: 0x0000C6F4 File Offset: 0x0000A8F4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060002E4 RID: 740 RVA: 0x0000C738 File Offset: 0x0000A938
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_selector.For(i));
					}
				}

				// Token: 0x060002E5 RID: 741 RVA: 0x0000C7BA File Offset: 0x0000A9BA
				public void ScheduleTimeInitialize(GroupSelectorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060002E6 RID: 742 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000278 RID: 632
				public GroupSelectorView.UpdateView hostInstance;

				// Token: 0x04000279 RID: 633
				private GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400027A RID: 634
				[NativeDisableUnsafePtrRestriction]
				private unsafe GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400027B RID: 635
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000FF RID: 255
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060002E7 RID: 743 RVA: 0x0000C7F5 File Offset: 0x0000A9F5
					public void ScheduleTimeInitialize(GroupSelectorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_selector.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060002E8 RID: 744 RVA: 0x0000C82C File Offset: 0x0000AA2C
					public GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new GroupSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400027C RID: 636
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400027D RID: 637
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400027E RID: 638
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400027F RID: 639
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CGroupSelector> forParameter_selector;

					// Token: 0x02000100 RID: 256
					public struct Runtimes
					{
						// Token: 0x04000280 RID: 640
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000281 RID: 641
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000282 RID: 642
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000283 RID: 643
						public LambdaParameterValueProvider_IComponentData<CGroupSelector>.Runtime runtime_selector;
					}
				}
			}
		}

		// Token: 0x02000101 RID: 257
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<GroupSelectorView.ViewData>
		{
			// Token: 0x060002E9 RID: 745 RVA: 0x0000C89D File Offset: 0x0000AA9D
			public bool IsChangedFrom(GroupSelectorView.ViewData check)
			{
				return this.Progress != check.Progress || this.IsActivated != check.IsActivated || this.Bounds != check.Bounds;
			}

			// Token: 0x04000284 RID: 644
			[Key(0)]
			public Bounds Bounds;

			// Token: 0x04000285 RID: 645
			[Key(1)]
			public float Progress;

			// Token: 0x04000286 RID: 646
			[Key(2)]
			public bool IsActivated;
		}
	}
}
