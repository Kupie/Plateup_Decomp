using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020004D2 RID: 1234
	public class UpdateCustomerGroupSettings : GameSystemBase
	{
		// Token: 0x06000DEE RID: 3566 RVA: 0x0003BB40 File Offset: 0x00039D40
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0003BC3A File Offset: 0x00039E3A
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateCustomerGroupSettings.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0003BC70 File Offset: 0x00039E70
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CCustomerSettings>(),
				ComponentType.ReadOnly<CAssignedTable>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000D45 RID: 3397
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000D46 RID: 3398
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020004D3 RID: 1235
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000DF3 RID: 3571 RVA: 0x0003BCE3 File Offset: 0x00039EE3
			public void OriginalLambdaBody(Entity e, ref CCustomerSettings settings, [In] ref CAssignedTable table)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref settings, in table);
			}

			// Token: 0x06000DF4 RID: 3572 RVA: 0x0003BCFC File Offset: 0x00039EFC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000DF5 RID: 3573 RVA: 0x0003BD40 File Offset: 0x00039F40
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_settings.For(i), runtimes.runtime_table.For(i));
				}
			}

			// Token: 0x06000DF6 RID: 3574 RVA: 0x0003BDB3 File Offset: 0x00039FB3
			public void ScheduleTimeInitialize(UpdateCustomerGroupSettings componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000DF7 RID: 3575 RVA: 0x0003BDCC File Offset: 0x00039FCC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000D47 RID: 3399
			public UpdateCustomerGroupSettings hostInstance;

			// Token: 0x04000D48 RID: 3400
			private UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000D49 RID: 3401
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000D4A RID: 3402
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020004D4 RID: 1236
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000DF8 RID: 3576 RVA: 0x0003BDED File Offset: 0x00039FED
				public void ScheduleTimeInitialize(UpdateCustomerGroupSettings componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_table.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000DF9 RID: 3577 RVA: 0x0003BE18 File Offset: 0x0003A018
				public UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateCustomerGroupSettings.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table = this.forParameter_table.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000D4B RID: 3403
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000D4C RID: 3404
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000D4D RID: 3405
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table;

				// Token: 0x020004D5 RID: 1237
				public struct Runtimes
				{
					// Token: 0x04000D4E RID: 3406
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000D4F RID: 3407
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000D50 RID: 3408
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table;
				}
			}
		}
	}
}
