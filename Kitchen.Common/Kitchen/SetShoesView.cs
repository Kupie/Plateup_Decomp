using System;
using System.Collections.Generic;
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
	// Token: 0x0200035F RID: 863
	[Serializable]
	public class SetShoesView : UpdatableObjectView<SetShoesView.ViewData>
	{
		// Token: 0x06000A26 RID: 2598 RVA: 0x0002CF58 File Offset: 0x0002B158
		protected override void UpdateData(SetShoesView.ViewData view_data)
		{
			for (int i = 0; i < this.Items.Count; i++)
			{
				this.Items[i].SetActive(i < view_data.Available || view_data.Available < 0);
			}
		}

		// Token: 0x04000926 RID: 2342
		[Header("References")]
		[SerializeField]
		private List<GameObject> Items = new List<GameObject>();

		// Token: 0x02000360 RID: 864
		public class UpdateView : IncrementalViewSystemBase<SetShoesView.ViewData>
		{
			// Token: 0x06000A28 RID: 2600 RVA: 0x0002CFB4 File Offset: 0x0002B1B4
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000A2B RID: 2603 RVA: 0x0002D06E File Offset: 0x0002B26E
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = SetShoesView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000A2C RID: 2604 RVA: 0x0002D0A4 File Offset: 0x0002B2A4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CShoeSelector>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000927 RID: 2343
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000928 RID: 2344
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000361 RID: 865
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000A2D RID: 2605 RVA: 0x0002D117 File Offset: 0x0002B317
				public void OriginalLambdaBody(Entity entity, [In] ref CLinkedView linked_view, [In] ref CShoeSelector selector)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, in linked_view, in selector);
				}

				// Token: 0x06000A2E RID: 2606 RVA: 0x0002D130 File Offset: 0x0002B330
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000A2F RID: 2607 RVA: 0x0002D174 File Offset: 0x0002B374
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_selector.For(i));
					}
				}

				// Token: 0x06000A30 RID: 2608 RVA: 0x0002D1E7 File Offset: 0x0002B3E7
				public void ScheduleTimeInitialize(SetShoesView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000A31 RID: 2609 RVA: 0x0002D200 File Offset: 0x0002B400
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000929 RID: 2345
				public SetShoesView.UpdateView hostInstance;

				// Token: 0x0400092A RID: 2346
				private SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400092B RID: 2347
				[NativeDisableUnsafePtrRestriction]
				private unsafe SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400092C RID: 2348
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000362 RID: 866
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000A32 RID: 2610 RVA: 0x0002D221 File Offset: 0x0002B421
					public void ScheduleTimeInitialize(SetShoesView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_selector.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000A33 RID: 2611 RVA: 0x0002D24C File Offset: 0x0002B44C
					public SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SetShoesView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400092D RID: 2349
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400092E RID: 2350
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400092F RID: 2351
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CShoeSelector> forParameter_selector;

					// Token: 0x02000363 RID: 867
					public struct Runtimes
					{
						// Token: 0x04000930 RID: 2352
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000931 RID: 2353
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000932 RID: 2354
						public LambdaParameterValueProvider_IComponentData<CShoeSelector>.Runtime runtime_selector;
					}
				}
			}
		}

		// Token: 0x02000364 RID: 868
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<SetShoesView.ViewData>
		{
			// Token: 0x06000A34 RID: 2612 RVA: 0x0002D2A6 File Offset: 0x0002B4A6
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<SetShoesView>(false);
			}

			// Token: 0x06000A35 RID: 2613 RVA: 0x0002D2AF File Offset: 0x0002B4AF
			public bool IsChangedFrom(SetShoesView.ViewData check)
			{
				return this.Available != check.Available;
			}

			// Token: 0x04000933 RID: 2355
			[Key(0)]
			public int Available;
		}
	}
}
