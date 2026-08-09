using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200014C RID: 332
	public class RestrictDuration : GameSystemBase
	{
		// Token: 0x06000308 RID: 776 RVA: 0x0000EF48 File Offset: 0x0000D148
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000EFDC File Offset: 0x0000D1DC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RestrictDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000F02C File Offset: 0x0000D22C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CLockDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000F09F File Offset: 0x0000D29F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000028F$BurstDirectCall()
		{
			RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.Initialize();
		}

		// Token: 0x040002E4 RID: 740
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002E5 RID: 741
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200014E RID: 334
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000310 RID: 784 RVA: 0x0000F0B2 File Offset: 0x0000D2B2
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration dur, in CLockDuration locked)
			{
				dur.IsLocked = true;
			}

			// Token: 0x06000311 RID: 785 RVA: 0x0000F0BC File Offset: 0x0000D2BC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000312 RID: 786 RVA: 0x0000F100 File Offset: 0x0000D300
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CTakesDuration ptr = ref runtimes.runtime_dur.For(i);
					CLockDuration clockDuration = runtimes.runtime_locked.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in clockDuration);
				}
			}

			// Token: 0x06000313 RID: 787 RVA: 0x0000F17B File Offset: 0x0000D37B
			public void ScheduleTimeInitialize(RestrictDuration componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000314 RID: 788 RVA: 0x0000F18C File Offset: 0x0000D38C
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000315 RID: 789 RVA: 0x0000F198 File Offset: 0x0000D398
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002E8 RID: 744
			private RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002E9 RID: 745
			[NativeDisableUnsafePtrRestriction]
			private unsafe RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002EA RID: 746
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040002EB RID: 747
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200014F RID: 335
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000316 RID: 790 RVA: 0x0000F1B9 File Offset: 0x0000D3B9
				public void ScheduleTimeInitialize(RestrictDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_dur.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_locked.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000317 RID: 791 RVA: 0x0000F1E4 File Offset: 0x0000D3E4
				public RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_dur = this.forParameter_dur.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_locked = this.forParameter_locked.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002EC RID: 748
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002ED RID: 749
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_dur;

				// Token: 0x040002EE RID: 750
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CLockDuration> forParameter_locked;

				// Token: 0x02000150 RID: 336
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040002EF RID: 751
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002F0 RID: 752
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_dur;

					// Token: 0x040002F1 RID: 753
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CLockDuration>.Runtime runtime_locked;
				}
			}

			// Token: 0x02000151 RID: 337
			// (Invoke) Token: 0x06000319 RID: 793
			public unsafe delegate void RunWithoutJobSystem_0000028F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000152 RID: 338
			internal static class RunWithoutJobSystem_0000028F$BurstDirectCall
			{
				// Token: 0x0600031C RID: 796 RVA: 0x0000F23E File Offset: 0x0000D43E
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.Pointer == 0)
					{
						RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.DeferredCompilation, methodof(RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.Pointer;
				}

				// Token: 0x0600031D RID: 797 RVA: 0x0000F26C File Offset: 0x0000D46C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600031E RID: 798 RVA: 0x0000F284 File Offset: 0x0000D484
				public unsafe static void Constructor()
				{
					RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600031F RID: 799 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000320 RID: 800 RVA: 0x0000F295 File Offset: 0x0000D495
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000028F$BurstDirectCall()
				{
					RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.Constructor();
				}

				// Token: 0x06000321 RID: 801 RVA: 0x0000F29C File Offset: 0x0000D49C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000028F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RestrictDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040002F2 RID: 754
				private static IntPtr Pointer;

				// Token: 0x040002F3 RID: 755
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
