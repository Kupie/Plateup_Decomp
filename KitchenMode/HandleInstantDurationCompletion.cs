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
	// Token: 0x02000132 RID: 306
	[UpdateInGroup(typeof(HighPriorityInteractionGroup))]
	[UpdateAfter(typeof(UpdateTakesDuration))]
	public class HandleInstantDurationCompletion : GameSystemBase
	{
		// Token: 0x060002AA RID: 682 RVA: 0x0000DFDF File Offset: 0x0000C1DF
		protected override void Initialise()
		{
			this.InstantDurations = base.GetEntityQuery(new ComponentType[] { typeof(CInstantlyCompleteDuration) });
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000E00C File Offset: 0x0000C20C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			base.EntityManager.RemoveComponent<CInstantlyCompleteDuration>(this.InstantDurations);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000E0C0 File Offset: 0x0000C2C0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = HandleInstantDurationCompletion.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000E110 File Offset: 0x0000C310
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CInstantlyCompleteDuration>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000E1A6 File Offset: 0x0000C3A6
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000256$BurstDirectCall()
		{
			HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.Initialize();
		}

		// Token: 0x040002A4 RID: 676
		private EntityQuery InstantDurations;

		// Token: 0x040002A5 RID: 677
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002A6 RID: 678
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000134 RID: 308
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002B3 RID: 691 RVA: 0x0000E1B9 File Offset: 0x0000C3B9
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration, in CInstantlyCompleteDuration instant)
			{
				if (!duration.Active)
				{
					return;
				}
				duration.Remaining = -0.1f;
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x0000E1D0 File Offset: 0x0000C3D0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002B5 RID: 693 RVA: 0x0000E214 File Offset: 0x0000C414
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CTakesDuration ptr = ref runtimes.runtime_duration.For(i);
					CInstantlyCompleteDuration cinstantlyCompleteDuration = runtimes.runtime_instant.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in cinstantlyCompleteDuration);
				}
			}

			// Token: 0x060002B6 RID: 694 RVA: 0x0000E28F File Offset: 0x0000C48F
			public void ScheduleTimeInitialize(HandleInstantDurationCompletion componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060002B7 RID: 695 RVA: 0x0000E2A0 File Offset: 0x0000C4A0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060002B8 RID: 696 RVA: 0x0000E2AC File Offset: 0x0000C4AC
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002A9 RID: 681
			private HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002AA RID: 682
			[NativeDisableUnsafePtrRestriction]
			private unsafe HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002AB RID: 683
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040002AC RID: 684
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000135 RID: 309
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002B9 RID: 697 RVA: 0x0000E2CD File Offset: 0x0000C4CD
				public void ScheduleTimeInitialize(HandleInstantDurationCompletion componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_instant.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060002BA RID: 698 RVA: 0x0000E2F8 File Offset: 0x0000C4F8
				public HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_instant = this.forParameter_instant.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002AD RID: 685
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002AE RID: 686
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x040002AF RID: 687
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CInstantlyCompleteDuration> forParameter_instant;

				// Token: 0x02000136 RID: 310
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040002B0 RID: 688
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002B1 RID: 689
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x040002B2 RID: 690
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CInstantlyCompleteDuration>.Runtime runtime_instant;
				}
			}

			// Token: 0x02000137 RID: 311
			// (Invoke) Token: 0x060002BC RID: 700
			public unsafe delegate void RunWithoutJobSystem_00000256$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000138 RID: 312
			internal static class RunWithoutJobSystem_00000256$BurstDirectCall
			{
				// Token: 0x060002BF RID: 703 RVA: 0x0000E352 File Offset: 0x0000C552
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.Pointer == 0)
					{
						HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.DeferredCompilation, methodof(HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.Pointer;
				}

				// Token: 0x060002C0 RID: 704 RVA: 0x0000E380 File Offset: 0x0000C580
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060002C1 RID: 705 RVA: 0x0000E398 File Offset: 0x0000C598
				public unsafe static void Constructor()
				{
					HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060002C2 RID: 706 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060002C3 RID: 707 RVA: 0x0000E3A9 File Offset: 0x0000C5A9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000256$BurstDirectCall()
				{
					HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.Constructor();
				}

				// Token: 0x060002C4 RID: 708 RVA: 0x0000E3B0 File Offset: 0x0000C5B0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000256$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					HandleInstantDurationCompletion.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040002B3 RID: 691
				private static IntPtr Pointer;

				// Token: 0x040002B4 RID: 692
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
