using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200057A RID: 1402
	[UpdateBefore(typeof(AddNewViews))]
	public class MaintainViewBounds : BurstIncrementalViewSystemBase<MaintainInViewData>
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0004659D File Offset: 0x0004479D
		protected override MessageType MessageType
		{
			get
			{
				return MessageType.MaintainInBounds;
			}
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x000465A0 File Offset: 0x000447A0
		protected override void Initialise()
		{
			base.Initialise();
			this.MaintainCache = new HashSet<MaintainInViewData>();
			this.MaintainTemp = new HashSet<MaintainInViewData>();
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x000465C0 File Offset: 0x000447C0
		protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<MaintainInViewData>.BurstContext bctx)
		{
			this.MaintainTemp.Clear();
			ForEachLambdaJobDescription entities = base.Entities;
			MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
			}
			foreach (MaintainInViewData maintainInViewData in this.MaintainTemp)
			{
				if (!this.MaintainCache.Contains(maintainInViewData))
				{
					MaintainInViewData maintainInViewData2 = maintainInViewData;
					maintainInViewData2.ShouldMaintain = true;
					bctx.ProposeUpdate(maintainInViewData.View, maintainInViewData2, 0);
				}
			}
			foreach (MaintainInViewData maintainInViewData3 in this.MaintainCache)
			{
				if (!this.MaintainTemp.Contains(maintainInViewData3))
				{
					MaintainInViewData maintainInViewData4 = maintainInViewData3;
					maintainInViewData4.ShouldMaintain = false;
					bctx.ProposeUpdate(maintainInViewData3.View, maintainInViewData4, 0);
				}
			}
			HashSet<MaintainInViewData> maintainTemp = this.MaintainTemp;
			HashSet<MaintainInViewData> maintainCache = this.MaintainCache;
			this.MaintainCache = maintainTemp;
			this.MaintainTemp = maintainCache;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x00046803 File Offset: 0x00044A03
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = MaintainViewBounds.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
			MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
			this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x00046838 File Offset: 0x00044A38
		public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CLinkedView>(),
				ComponentType.ReadOnly<CMaintainInView>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000E13 RID: 3603
		private HashSet<MaintainInViewData> MaintainCache;

		// Token: 0x04000E14 RID: 3604
		private HashSet<MaintainInViewData> MaintainTemp;

		// Token: 0x04000E15 RID: 3605
		private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

		// Token: 0x04000E16 RID: 3606
		private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

		// Token: 0x0200057B RID: 1403
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
		{
			// Token: 0x060010C9 RID: 4297 RVA: 0x000468AB File Offset: 0x00044AAB
			public void OriginalLambdaBody(Entity e, [In] ref CLinkedView linked_view, [In] ref CMaintainInView maintain)
			{
				this.hostInstance.<PopulateNewViewUpdates>b__5_0(e, in linked_view, in maintain);
			}

			// Token: 0x060010CA RID: 4298 RVA: 0x000468C4 File Offset: 0x00044AC4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060010CB RID: 4299 RVA: 0x00046908 File Offset: 0x00044B08
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_maintain.For(i));
				}
			}

			// Token: 0x060010CC RID: 4300 RVA: 0x0004697B File Offset: 0x00044B7B
			public void ScheduleTimeInitialize(MaintainViewBounds componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x060010CD RID: 4301 RVA: 0x00046994 File Offset: 0x00044B94
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E17 RID: 3607
			public MaintainViewBounds hostInstance;

			// Token: 0x04000E18 RID: 3608
			private MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E19 RID: 3609
			[NativeDisableUnsafePtrRestriction]
			private unsafe MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E1A RID: 3610
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200057C RID: 1404
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060010CE RID: 4302 RVA: 0x000469B5 File Offset: 0x00044BB5
				public void ScheduleTimeInitialize(MaintainViewBounds componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_maintain.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060010CF RID: 4303 RVA: 0x000469E0 File Offset: 0x00044BE0
				public MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MaintainViewBounds.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_maintain = this.forParameter_maintain.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E1B RID: 3611
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000E1C RID: 3612
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x04000E1D RID: 3613
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CMaintainInView> forParameter_maintain;

				// Token: 0x0200057D RID: 1405
				public struct Runtimes
				{
					// Token: 0x04000E1E RID: 3614
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000E1F RID: 3615
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

					// Token: 0x04000E20 RID: 3616
					public LambdaParameterValueProvider_IComponentData<CMaintainInView>.Runtime runtime_maintain;
				}
			}
		}
	}
}
