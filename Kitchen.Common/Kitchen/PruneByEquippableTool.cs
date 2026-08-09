using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000299 RID: 665
	[UpdateInGroup(typeof(ItemTransferLatePrune))]
	public class PruneByEquippableTool : GenericSystemBase
	{
		// Token: 0x06000821 RID: 2081 RVA: 0x0002195C File Offset: 0x0001FB5C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00021A93 File Offset: 0x0001FC93
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PruneByEquippableTool.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00021AC8 File Offset: 0x0001FCC8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferAccept>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040006F3 RID: 1779
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040006F4 RID: 1780
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200029A RID: 666
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000826 RID: 2086 RVA: 0x00021B2B File Offset: 0x0001FD2B
			public void OriginalLambdaBody(Entity e, ref CItemTransferAccept accept)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref accept);
			}

			// Token: 0x06000827 RID: 2087 RVA: 0x00021B40 File Offset: 0x0001FD40
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000828 RID: 2088 RVA: 0x00021B84 File Offset: 0x0001FD84
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_accept.For(i));
				}
			}

			// Token: 0x06000829 RID: 2089 RVA: 0x00021BE8 File Offset: 0x0001FDE8
			public void ScheduleTimeInitialize(PruneByEquippableTool componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x0600082A RID: 2090 RVA: 0x00021C00 File Offset: 0x0001FE00
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040006F5 RID: 1781
			public PruneByEquippableTool hostInstance;

			// Token: 0x040006F6 RID: 1782
			private PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040006F7 RID: 1783
			[NativeDisableUnsafePtrRestriction]
			private unsafe PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040006F8 RID: 1784
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200029B RID: 667
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600082B RID: 2091 RVA: 0x00021C21 File Offset: 0x0001FE21
				public void ScheduleTimeInitialize(PruneByEquippableTool componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_accept.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600082C RID: 2092 RVA: 0x00021C40 File Offset: 0x0001FE40
				public PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PruneByEquippableTool.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_accept = this.forParameter_accept.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040006F9 RID: 1785
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040006FA RID: 1786
				private LambdaParameterValueProvider_IComponentData<CItemTransferAccept> forParameter_accept;

				// Token: 0x0200029C RID: 668
				public struct Runtimes
				{
					// Token: 0x040006FB RID: 1787
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040006FC RID: 1788
					public LambdaParameterValueProvider_IComponentData<CItemTransferAccept>.Runtime runtime_accept;
				}
			}
		}
	}
}
