using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000432 RID: 1074
	[UpdateInGroup(typeof(ItemTransferLatePrune), OrderLast = true)]
	public class PruneOnlyOrderSatisfaction : GenericSystemBase
	{
		// Token: 0x06000BD5 RID: 3029 RVA: 0x00031528 File Offset: 0x0002F728
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x000315F9 File Offset: 0x0002F7F9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PruneOnlyOrderSatisfaction.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00031630 File Offset: 0x0002F830
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferAccept>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000B36 RID: 2870
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000B37 RID: 2871
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000433 RID: 1075
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000BDA RID: 3034 RVA: 0x00031693 File Offset: 0x0002F893
			public void OriginalLambdaBody(Entity e, ref CItemTransferAccept accept)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref accept);
			}

			// Token: 0x06000BDB RID: 3035 RVA: 0x000316A8 File Offset: 0x0002F8A8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000BDC RID: 3036 RVA: 0x000316EC File Offset: 0x0002F8EC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_accept.For(i));
				}
			}

			// Token: 0x06000BDD RID: 3037 RVA: 0x00031750 File Offset: 0x0002F950
			public void ScheduleTimeInitialize(PruneOnlyOrderSatisfaction componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000BDE RID: 3038 RVA: 0x00031768 File Offset: 0x0002F968
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000B38 RID: 2872
			public PruneOnlyOrderSatisfaction hostInstance;

			// Token: 0x04000B39 RID: 2873
			private PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000B3A RID: 2874
			[NativeDisableUnsafePtrRestriction]
			private unsafe PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000B3B RID: 2875
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000434 RID: 1076
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000BDF RID: 3039 RVA: 0x00031789 File Offset: 0x0002F989
				public void ScheduleTimeInitialize(PruneOnlyOrderSatisfaction componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_accept.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000BE0 RID: 3040 RVA: 0x000317A8 File Offset: 0x0002F9A8
				public PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PruneOnlyOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_accept = this.forParameter_accept.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000B3C RID: 2876
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000B3D RID: 2877
				private LambdaParameterValueProvider_IComponentData<CItemTransferAccept> forParameter_accept;

				// Token: 0x02000435 RID: 1077
				public struct Runtimes
				{
					// Token: 0x04000B3E RID: 2878
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000B3F RID: 2879
					public LambdaParameterValueProvider_IComponentData<CItemTransferAccept>.Runtime runtime_accept;
				}
			}
		}
	}
}
