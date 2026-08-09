using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000FF RID: 255
	public class DetermineApplianceApplyingProcess : GameSystemBase
	{
		// Token: 0x06000206 RID: 518 RVA: 0x0000BCD4 File Offset: 0x00009ED4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000BE14 File Offset: 0x0000A014
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineApplianceApplyingProcess.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000BE4C File Offset: 0x0000A04C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CApplyingProcess>(),
				ComponentType.ReadOnly<CItemHolder>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000217 RID: 535
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000218 RID: 536
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000100 RID: 256
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600020B RID: 523 RVA: 0x0000BEBF File Offset: 0x0000A0BF
			public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CApplyingProcess process, [In] ref CItemHolder holder)
			{
				this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, ref process, in holder);
			}

			// Token: 0x0600020C RID: 524 RVA: 0x0000BEDC File Offset: 0x0000A0DC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600020D RID: 525 RVA: 0x0000BF20 File Offset: 0x0000A120
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_process.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x0600020E RID: 526 RVA: 0x0000BFA2 File Offset: 0x0000A1A2
			public void ScheduleTimeInitialize(DetermineApplianceApplyingProcess componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x0600020F RID: 527 RVA: 0x0000BFBC File Offset: 0x0000A1BC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000219 RID: 537
			public DetermineApplianceApplyingProcess hostInstance;

			// Token: 0x0400021A RID: 538
			private DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400021B RID: 539
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400021C RID: 540
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000101 RID: 257
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000210 RID: 528 RVA: 0x0000BFDD File Offset: 0x0000A1DD
				public void ScheduleTimeInitialize(DetermineApplianceApplyingProcess componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_process.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000211 RID: 529 RVA: 0x0000C014 File Offset: 0x0000A214
				public DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineApplianceApplyingProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
						runtime_process = this.forParameter_process.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400021D RID: 541
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x0400021E RID: 542
				[ReadOnly]
				private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

				// Token: 0x0400021F RID: 543
				private LambdaParameterValueProvider_IComponentData<CApplyingProcess> forParameter_process;

				// Token: 0x04000220 RID: 544
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x02000102 RID: 258
				public struct Runtimes
				{
					// Token: 0x04000221 RID: 545
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000222 RID: 546
					public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

					// Token: 0x04000223 RID: 547
					public LambdaParameterValueProvider_IComponentData<CApplyingProcess>.Runtime runtime_process;

					// Token: 0x04000224 RID: 548
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;
				}
			}
		}
	}
}
