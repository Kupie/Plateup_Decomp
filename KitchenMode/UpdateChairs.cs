using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020004C4 RID: 1220
	public class UpdateChairs : GameSystemBase
	{
		// Token: 0x06000DBE RID: 3518 RVA: 0x0003AFE4 File Offset: 0x000391E4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			ForEachLambdaJobDescription entities2 = base.Entities;
			UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0003B1BC File Offset: 0x000393BC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateChairs.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = UpdateChairs.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0003B22C File Offset: 0x0003942C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CMoveToLocation>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0003B2A0 File Offset: 0x000394A0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CApplianceChair>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000D1A RID: 3354
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000D1B RID: 3355
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000D1C RID: 3356
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000D1D RID: 3357
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x020004C5 RID: 1221
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000DC5 RID: 3525 RVA: 0x0003B303 File Offset: 0x00039503
			public void OriginalLambdaBody(Entity entity, [In] ref CMoveToLocation target, [In] ref CPosition pos)
			{
				this.hostInstance.<OnUpdate>b__0_0(entity, in target, in pos);
			}

			// Token: 0x06000DC6 RID: 3526 RVA: 0x0003B31C File Offset: 0x0003951C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000DC7 RID: 3527 RVA: 0x0003B360 File Offset: 0x00039560
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_target.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000DC8 RID: 3528 RVA: 0x0003B3D3 File Offset: 0x000395D3
			public void ScheduleTimeInitialize(UpdateChairs componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000DC9 RID: 3529 RVA: 0x0003B3EC File Offset: 0x000395EC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000D1E RID: 3358
			public UpdateChairs hostInstance;

			// Token: 0x04000D1F RID: 3359
			private UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000D20 RID: 3360
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000D21 RID: 3361
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020004C6 RID: 1222
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000DCA RID: 3530 RVA: 0x0003B40D File Offset: 0x0003960D
				public void ScheduleTimeInitialize(UpdateChairs componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_target.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000DCB RID: 3531 RVA: 0x0003B438 File Offset: 0x00039638
				public UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_target = this.forParameter_target.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000D22 RID: 3362
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000D23 RID: 3363
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CMoveToLocation> forParameter_target;

				// Token: 0x04000D24 RID: 3364
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x020004C7 RID: 1223
				public struct Runtimes
				{
					// Token: 0x04000D25 RID: 3365
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000D26 RID: 3366
					public LambdaParameterValueProvider_IComponentData<CMoveToLocation>.Runtime runtime_target;

					// Token: 0x04000D27 RID: 3367
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}

		// Token: 0x020004C8 RID: 1224
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000DCC RID: 3532 RVA: 0x0003B492 File Offset: 0x00039692
			public void OriginalLambdaBody(Entity entity, ref CApplianceChair chair)
			{
				this.hostInstance.<OnUpdate>b__0_1(entity, ref chair);
			}

			// Token: 0x06000DCD RID: 3533 RVA: 0x0003B4A8 File Offset: 0x000396A8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000DCE RID: 3534 RVA: 0x0003B4EC File Offset: 0x000396EC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_chair.For(i));
				}
			}

			// Token: 0x06000DCF RID: 3535 RVA: 0x0003B550 File Offset: 0x00039750
			public void ScheduleTimeInitialize(UpdateChairs componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000DD0 RID: 3536 RVA: 0x0003B568 File Offset: 0x00039768
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000D28 RID: 3368
			public UpdateChairs hostInstance;

			// Token: 0x04000D29 RID: 3369
			private UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000D2A RID: 3370
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000D2B RID: 3371
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020004C9 RID: 1225
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000DD1 RID: 3537 RVA: 0x0003B589 File Offset: 0x00039789
				public void ScheduleTimeInitialize(UpdateChairs componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_chair.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000DD2 RID: 3538 RVA: 0x0003B5A8 File Offset: 0x000397A8
				public UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateChairs.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_chair = this.forParameter_chair.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000D2C RID: 3372
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000D2D RID: 3373
				private LambdaParameterValueProvider_IComponentData<CApplianceChair> forParameter_chair;

				// Token: 0x020004CA RID: 1226
				public struct Runtimes
				{
					// Token: 0x04000D2E RID: 3374
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000D2F RID: 3375
					public LambdaParameterValueProvider_IComponentData<CApplianceChair>.Runtime runtime_chair;
				}
			}
		}
	}
}
