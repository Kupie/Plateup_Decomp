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
	// Token: 0x020002EF RID: 751
	[Serializable]
	public class ChairView : UpdatableObjectView<ChairView.ViewData>
	{
		// Token: 0x0600087E RID: 2174 RVA: 0x00022F22 File Offset: 0x00021122
		protected override void UpdateData(ChairView.ViewData view_data)
		{
			if (this.Animator != null)
			{
				this.Animator.SetBool(ChairView.InUse, view_data.InUse);
			}
		}

		// Token: 0x040007B9 RID: 1977
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x040007BA RID: 1978
		private static readonly int InUse = Animator.StringToHash("InUse");

		// Token: 0x020002F0 RID: 752
		public class UpdateView : IncrementalViewSystemBase<ChairView.ViewData>
		{
			// Token: 0x06000881 RID: 2177 RVA: 0x00022F5C File Offset: 0x0002115C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000884 RID: 2180 RVA: 0x00023017 File Offset: 0x00021217
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ChairView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000885 RID: 2181 RVA: 0x0002304C File Offset: 0x0002124C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CApplianceChair>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040007BB RID: 1979
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040007BC RID: 1980
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020002F1 RID: 753
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000886 RID: 2182 RVA: 0x000230BF File Offset: 0x000212BF
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CApplianceChair chair)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in chair);
				}

				// Token: 0x06000887 RID: 2183 RVA: 0x000230DC File Offset: 0x000212DC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000888 RID: 2184 RVA: 0x00023120 File Offset: 0x00021320
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_chair.For(i));
					}
				}

				// Token: 0x06000889 RID: 2185 RVA: 0x000231A2 File Offset: 0x000213A2
				public void ScheduleTimeInitialize(ChairView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600088A RID: 2186 RVA: 0x000231BC File Offset: 0x000213BC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040007BD RID: 1981
				public ChairView.UpdateView hostInstance;

				// Token: 0x040007BE RID: 1982
				private ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040007BF RID: 1983
				[NativeDisableUnsafePtrRestriction]
				private unsafe ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040007C0 RID: 1984
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020002F2 RID: 754
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600088B RID: 2187 RVA: 0x000231DD File Offset: 0x000213DD
					public void ScheduleTimeInitialize(ChairView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_chair.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600088C RID: 2188 RVA: 0x00023214 File Offset: 0x00021414
					public ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_chair = this.forParameter_chair.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040007C1 RID: 1985
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040007C2 RID: 1986
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040007C3 RID: 1987
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040007C4 RID: 1988
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplianceChair> forParameter_chair;

					// Token: 0x020002F3 RID: 755
					public struct Runtimes
					{
						// Token: 0x040007C5 RID: 1989
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040007C6 RID: 1990
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040007C7 RID: 1991
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040007C8 RID: 1992
						public LambdaParameterValueProvider_IComponentData<CApplianceChair>.Runtime runtime_chair;
					}
				}
			}
		}

		// Token: 0x020002F4 RID: 756
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ChairView.ViewData>
		{
			// Token: 0x0600088D RID: 2189 RVA: 0x00023285 File Offset: 0x00021485
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ChairView>(false);
			}

			// Token: 0x0600088E RID: 2190 RVA: 0x0002328E File Offset: 0x0002148E
			public bool IsChangedFrom(ChairView.ViewData check)
			{
				return this.InUse != check.InUse;
			}

			// Token: 0x040007C9 RID: 1993
			[Key(0)]
			public bool InUse;
		}
	}
}
