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
	// Token: 0x0200054D RID: 1357
	[UpdateInGroup(typeof(DurationLocks))]
	public class LockPlantDurationWithoutPlant : GameSystemBase
	{
		// Token: 0x06000F84 RID: 3972 RVA: 0x000423CC File Offset: 0x000405CC
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00042460 File Offset: 0x00040660
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = LockPlantDurationWithoutPlant.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x000424B0 File Offset: 0x000406B0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CItemHolder>()
			};
			entityQueryDesc.Any = new ComponentType[] { ComponentType.ReadWrite<TurnPlantToCompost.CTurnPlantToCompostAfterDuration>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00042546 File Offset: 0x00040746
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000C6B$BurstDirectCall()
		{
			LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.Initialize();
		}

		// Token: 0x04000ECB RID: 3787
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000ECC RID: 3788
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200054F RID: 1359
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000F8C RID: 3980 RVA: 0x00042570 File Offset: 0x00040770
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration, in CItemHolder holder)
			{
				if (holder.HeldItem == default(Entity))
				{
					duration.IsLocked = true;
				}
			}

			// Token: 0x06000F8D RID: 3981 RVA: 0x0004259C File Offset: 0x0004079C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000F8E RID: 3982 RVA: 0x000425E0 File Offset: 0x000407E0
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x06000F8F RID: 3983 RVA: 0x00042653 File Offset: 0x00040853
			public void ScheduleTimeInitialize(LockPlantDurationWithoutPlant componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000F90 RID: 3984 RVA: 0x00042664 File Offset: 0x00040864
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000F91 RID: 3985 RVA: 0x00042670 File Offset: 0x00040870
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000ECF RID: 3791
			private LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000ED0 RID: 3792
			[NativeDisableUnsafePtrRestriction]
			private unsafe LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000ED1 RID: 3793
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000ED2 RID: 3794
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000550 RID: 1360
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000F92 RID: 3986 RVA: 0x00042691 File Offset: 0x00040891
				public void ScheduleTimeInitialize(LockPlantDurationWithoutPlant componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000F93 RID: 3987 RVA: 0x000426BC File Offset: 0x000408BC
				public LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000ED3 RID: 3795
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000ED4 RID: 3796
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000ED5 RID: 3797
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x02000551 RID: 1361
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000ED6 RID: 3798
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000ED7 RID: 3799
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000ED8 RID: 3800
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;
				}
			}

			// Token: 0x02000552 RID: 1362
			// (Invoke) Token: 0x06000F95 RID: 3989
			public unsafe delegate void RunWithoutJobSystem_00000C6B$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000553 RID: 1363
			internal static class RunWithoutJobSystem_00000C6B$BurstDirectCall
			{
				// Token: 0x06000F98 RID: 3992 RVA: 0x00042716 File Offset: 0x00040916
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.Pointer == 0)
					{
						LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.DeferredCompilation, methodof(LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.Pointer;
				}

				// Token: 0x06000F99 RID: 3993 RVA: 0x00042744 File Offset: 0x00040944
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000F9A RID: 3994 RVA: 0x0004275C File Offset: 0x0004095C
				public unsafe static void Constructor()
				{
					LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000F9B RID: 3995 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000F9C RID: 3996 RVA: 0x0004276D File Offset: 0x0004096D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000C6B$BurstDirectCall()
				{
					LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.Constructor();
				}

				// Token: 0x06000F9D RID: 3997 RVA: 0x00042774 File Offset: 0x00040974
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C6B$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					LockPlantDurationWithoutPlant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000ED9 RID: 3801
				private static IntPtr Pointer;

				// Token: 0x04000EDA RID: 3802
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
