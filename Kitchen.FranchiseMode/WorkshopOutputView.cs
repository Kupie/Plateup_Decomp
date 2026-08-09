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
	// Token: 0x0200018C RID: 396
	[Serializable]
	public class WorkshopOutputView : UpdatableObjectView<WorkshopOutputView.ViewData>
	{
		// Token: 0x0600048A RID: 1162 RVA: 0x00019E39 File Offset: 0x00018039
		protected override void UpdateData(WorkshopOutputView.ViewData view_data)
		{
			if (WorkshopOutputView.LastNonce == view_data.Nonce)
			{
				return;
			}
			WorkshopOutputView.LastNonce = view_data.Nonce;
			this.Animator.Play("NewOutput");
		}

		// Token: 0x04000465 RID: 1125
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000466 RID: 1126
		[Header("State")]
		private static int LastNonce;

		// Token: 0x0200018D RID: 397
		public class UpdateView : IncrementalViewSystemBase<WorkshopOutputView.ViewData>
		{
			// Token: 0x0600048C RID: 1164 RVA: 0x00019E6C File Offset: 0x0001806C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600048F RID: 1167 RVA: 0x00019F23 File Offset: 0x00018123
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = WorkshopOutputView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000490 RID: 1168 RVA: 0x00019F58 File Offset: 0x00018158
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<SWorkshopOutput>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000467 RID: 1127
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000468 RID: 1128
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200018E RID: 398
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000491 RID: 1169 RVA: 0x00019FCB File Offset: 0x000181CB
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref SWorkshopOutput output)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in output);
				}

				// Token: 0x06000492 RID: 1170 RVA: 0x00019FE8 File Offset: 0x000181E8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000493 RID: 1171 RVA: 0x0001A02C File Offset: 0x0001822C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_output.For(i));
					}
				}

				// Token: 0x06000494 RID: 1172 RVA: 0x0001A0AE File Offset: 0x000182AE
				public void ScheduleTimeInitialize(WorkshopOutputView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000495 RID: 1173 RVA: 0x0001A0C8 File Offset: 0x000182C8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000469 RID: 1129
				public WorkshopOutputView.UpdateView hostInstance;

				// Token: 0x0400046A RID: 1130
				private WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400046B RID: 1131
				[NativeDisableUnsafePtrRestriction]
				private unsafe WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400046C RID: 1132
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200018F RID: 399
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000496 RID: 1174 RVA: 0x0001A0E9 File Offset: 0x000182E9
					public void ScheduleTimeInitialize(WorkshopOutputView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_output.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000497 RID: 1175 RVA: 0x0001A120 File Offset: 0x00018320
					public WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new WorkshopOutputView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_output = this.forParameter_output.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400046D RID: 1133
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400046E RID: 1134
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400046F RID: 1135
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000470 RID: 1136
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<SWorkshopOutput> forParameter_output;

					// Token: 0x02000190 RID: 400
					public struct Runtimes
					{
						// Token: 0x04000471 RID: 1137
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000472 RID: 1138
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000473 RID: 1139
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000474 RID: 1140
						public LambdaParameterValueProvider_IComponentData<SWorkshopOutput>.Runtime runtime_output;
					}
				}
			}
		}

		// Token: 0x02000191 RID: 401
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<WorkshopOutputView.ViewData>
		{
			// Token: 0x06000498 RID: 1176 RVA: 0x0001A191 File Offset: 0x00018391
			public bool IsChangedFrom(WorkshopOutputView.ViewData check)
			{
				return this.Nonce != check.Nonce;
			}

			// Token: 0x06000499 RID: 1177 RVA: 0x0001A1A4 File Offset: 0x000183A4
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<WorkshopOutputView>(false);
			}

			// Token: 0x04000475 RID: 1141
			[Key(0)]
			public int Nonce;
		}
	}
}
