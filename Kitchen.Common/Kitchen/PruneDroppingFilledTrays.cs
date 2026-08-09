using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020002A5 RID: 677
	[UpdateInGroup(typeof(ItemTransferEarlyPrune))]
	public class PruneDroppingFilledTrays : GenericSystemBase
	{
		// Token: 0x06000845 RID: 2117 RVA: 0x00022318 File Offset: 0x00020518
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0002243C File Offset: 0x0002063C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PruneDroppingFilledTrays.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00022474 File Offset: 0x00020674
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000713 RID: 1811
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000714 RID: 1812
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020002A6 RID: 678
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600084A RID: 2122 RVA: 0x000224D7 File Offset: 0x000206D7
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal);
			}

			// Token: 0x0600084B RID: 2123 RVA: 0x000224EC File Offset: 0x000206EC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600084C RID: 2124 RVA: 0x00022530 File Offset: 0x00020730
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proposal.For(i));
				}
			}

			// Token: 0x0600084D RID: 2125 RVA: 0x00022594 File Offset: 0x00020794
			public void ScheduleTimeInitialize(PruneDroppingFilledTrays componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x0600084E RID: 2126 RVA: 0x000225AC File Offset: 0x000207AC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000715 RID: 1813
			public PruneDroppingFilledTrays hostInstance;

			// Token: 0x04000716 RID: 1814
			private PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000717 RID: 1815
			[NativeDisableUnsafePtrRestriction]
			private unsafe PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000718 RID: 1816
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020002A7 RID: 679
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600084F RID: 2127 RVA: 0x000225CD File Offset: 0x000207CD
				public void ScheduleTimeInitialize(PruneDroppingFilledTrays componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000850 RID: 2128 RVA: 0x000225EC File Offset: 0x000207EC
				public PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PruneDroppingFilledTrays.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proposal = this.forParameter_proposal.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000719 RID: 1817
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400071A RID: 1818
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x020002A8 RID: 680
				public struct Runtimes
				{
					// Token: 0x0400071B RID: 1819
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400071C RID: 1820
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.Runtime runtime_proposal;
				}
			}
		}
	}
}
