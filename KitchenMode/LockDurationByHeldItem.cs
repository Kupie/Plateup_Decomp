using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000141 RID: 321
	[UpdateInGroup(typeof(DurationLocks))]
	public class LockDurationByHeldItem : GameSystemBase
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x0000E754 File Offset: 0x0000C954
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[]
			{
				typeof(CTakesDuration),
				typeof(CItemHolder),
				typeof(CDurationRequiresHeldItem)
			}));
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000E7BC File Offset: 0x0000C9BC
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000E871 File Offset: 0x0000CA71
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = LockDurationByHeldItem.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000E8A8 File Offset: 0x0000CAA8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<CDurationRequiresHeldItem>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040002C4 RID: 708
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002C5 RID: 709
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000142 RID: 322
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002E6 RID: 742 RVA: 0x0000E92B File Offset: 0x0000CB2B
			public void OriginalLambdaBody(Entity e, ref CTakesDuration duration, [In] ref CItemHolder held, [In] ref CDurationRequiresHeldItem requires)
			{
				this.hostInstance.<OnUpdate>b__1_0(e, ref duration, in held, in requires);
			}

			// Token: 0x060002E7 RID: 743 RVA: 0x0000E948 File Offset: 0x0000CB48
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002E8 RID: 744 RVA: 0x0000E98C File Offset: 0x0000CB8C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_held.For(i), runtimes.runtime_requires.For(i));
				}
			}

			// Token: 0x060002E9 RID: 745 RVA: 0x0000EA0E File Offset: 0x0000CC0E
			public void ScheduleTimeInitialize(LockDurationByHeldItem componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x060002EA RID: 746 RVA: 0x0000EA28 File Offset: 0x0000CC28
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002C6 RID: 710
			public LockDurationByHeldItem hostInstance;

			// Token: 0x040002C7 RID: 711
			private LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002C8 RID: 712
			[NativeDisableUnsafePtrRestriction]
			private unsafe LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002C9 RID: 713
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000143 RID: 323
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002EB RID: 747 RVA: 0x0000EA49 File Offset: 0x0000CC49
				public void ScheduleTimeInitialize(LockDurationByHeldItem componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_held.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_requires.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060002EC RID: 748 RVA: 0x0000EA80 File Offset: 0x0000CC80
				public LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new LockDurationByHeldItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held = this.forParameter_held.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_requires = this.forParameter_requires.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002CA RID: 714
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002CB RID: 715
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x040002CC RID: 716
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_held;

				// Token: 0x040002CD RID: 717
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CDurationRequiresHeldItem> forParameter_requires;

				// Token: 0x02000144 RID: 324
				public struct Runtimes
				{
					// Token: 0x040002CE RID: 718
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002CF RID: 719
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x040002D0 RID: 720
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_held;

					// Token: 0x040002D1 RID: 721
					public LambdaParameterValueProvider_IComponentData<CDurationRequiresHeldItem>.Runtime runtime_requires;
				}
			}
		}
	}
}
