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
	// Token: 0x0200012A RID: 298
	public class EmptyBinAfterDuration : GameSystemBase
	{
		// Token: 0x06000290 RID: 656 RVA: 0x0000DC04 File Offset: 0x0000BE04
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000DC98 File Offset: 0x0000BE98
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = EmptyBinAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000DCE8 File Offset: 0x0000BEE8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CApplianceBin>(),
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CEmptyBinAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000DD6B File Offset: 0x0000BF6B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000247$BurstDirectCall()
		{
			EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.Initialize();
		}

		// Token: 0x04000292 RID: 658
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000293 RID: 659
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200012C RID: 300
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000298 RID: 664 RVA: 0x0000DD7E File Offset: 0x0000BF7E
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CApplianceBin bin, in CTakesDuration duration, in CEmptyBinAfterDuration empty)
			{
				if (!duration.Active)
				{
					return;
				}
				if (duration.Remaining <= 0f)
				{
					bin.CurrentAmount = 0;
				}
			}

			// Token: 0x06000299 RID: 665 RVA: 0x0000DDA0 File Offset: 0x0000BFA0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600029A RID: 666 RVA: 0x0000DDE4 File Offset: 0x0000BFE4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CApplianceBin ptr = ref runtimes.runtime_bin.For(i);
					ref CTakesDuration ptr2 = ref runtimes.runtime_duration.For(i);
					CEmptyBinAfterDuration cemptyBinAfterDuration = runtimes.runtime_empty.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ptr2, in cemptyBinAfterDuration);
				}
			}

			// Token: 0x0600029B RID: 667 RVA: 0x0000DE6E File Offset: 0x0000C06E
			public void ScheduleTimeInitialize(EmptyBinAfterDuration componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600029C RID: 668 RVA: 0x0000DE7F File Offset: 0x0000C07F
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600029D RID: 669 RVA: 0x0000DE88 File Offset: 0x0000C088
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000296 RID: 662
			private EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000297 RID: 663
			[NativeDisableUnsafePtrRestriction]
			private unsafe EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000298 RID: 664
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000299 RID: 665
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200012D RID: 301
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600029E RID: 670 RVA: 0x0000DEA9 File Offset: 0x0000C0A9
				public void ScheduleTimeInitialize(EmptyBinAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_bin.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_empty.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600029F RID: 671 RVA: 0x0000DEE0 File Offset: 0x0000C0E0
				public EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_bin = this.forParameter_bin.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_empty = this.forParameter_empty.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400029A RID: 666
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400029B RID: 667
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplianceBin> forParameter_bin;

				// Token: 0x0400029C RID: 668
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0400029D RID: 669
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CEmptyBinAfterDuration> forParameter_empty;

				// Token: 0x0200012E RID: 302
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400029E RID: 670
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400029F RID: 671
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplianceBin>.Runtime runtime_bin;

					// Token: 0x040002A0 RID: 672
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x040002A1 RID: 673
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CEmptyBinAfterDuration>.Runtime runtime_empty;
				}
			}

			// Token: 0x0200012F RID: 303
			// (Invoke) Token: 0x060002A1 RID: 673
			public unsafe delegate void RunWithoutJobSystem_00000247$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000130 RID: 304
			internal static class RunWithoutJobSystem_00000247$BurstDirectCall
			{
				// Token: 0x060002A4 RID: 676 RVA: 0x0000DF4F File Offset: 0x0000C14F
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.Pointer == 0)
					{
						EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.DeferredCompilation, methodof(EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.Pointer;
				}

				// Token: 0x060002A5 RID: 677 RVA: 0x0000DF7C File Offset: 0x0000C17C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060002A6 RID: 678 RVA: 0x0000DF94 File Offset: 0x0000C194
				public unsafe static void Constructor()
				{
					EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060002A7 RID: 679 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060002A8 RID: 680 RVA: 0x0000DFA5 File Offset: 0x0000C1A5
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000247$BurstDirectCall()
				{
					EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.Constructor();
				}

				// Token: 0x060002A9 RID: 681 RVA: 0x0000DFAC File Offset: 0x0000C1AC
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000247$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					EmptyBinAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040002A2 RID: 674
				private static IntPtr Pointer;

				// Token: 0x040002A3 RID: 675
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
