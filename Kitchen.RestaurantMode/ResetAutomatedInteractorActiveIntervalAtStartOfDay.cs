using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000BE RID: 190
	public class ResetAutomatedInteractorActiveIntervalAtStartOfDay : StartOfDaySystem
	{
		// Token: 0x06000280 RID: 640 RVA: 0x0000B3CC File Offset: 0x000095CC
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000B460 File Offset: 0x00009660
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000B4B0 File Offset: 0x000096B0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAutomatedInteractorRandomActiveInterval>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000B513 File Offset: 0x00009713
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000001D7$BurstDirectCall()
		{
			ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.Initialize();
		}

		// Token: 0x040001AB RID: 427
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001AC RID: 428
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000C0 RID: 192
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000288 RID: 648 RVA: 0x0000B526 File Offset: 0x00009726
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CAutomatedInteractorRandomActiveInterval interval)
			{
				interval.Active = false;
				interval.RemainingSeconds = global::UnityEngine.Random.Range(interval.MinSeconds, interval.MaxSeconds);
			}

			// Token: 0x06000289 RID: 649 RVA: 0x0000B548 File Offset: 0x00009748
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600028A RID: 650 RVA: 0x0000B58C File Offset: 0x0000978C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_interval.For(i));
				}
			}

			// Token: 0x0600028B RID: 651 RVA: 0x0000B5F0 File Offset: 0x000097F0
			public void ScheduleTimeInitialize(ResetAutomatedInteractorActiveIntervalAtStartOfDay componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600028C RID: 652 RVA: 0x0000B601 File Offset: 0x00009801
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600028D RID: 653 RVA: 0x0000B60C File Offset: 0x0000980C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040001AF RID: 431
			private ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040001B0 RID: 432
			[NativeDisableUnsafePtrRestriction]
			private unsafe ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040001B1 RID: 433
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040001B2 RID: 434
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000C1 RID: 193
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600028E RID: 654 RVA: 0x0000B62D File Offset: 0x0000982D
				public void ScheduleTimeInitialize(ResetAutomatedInteractorActiveIntervalAtStartOfDay componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interval.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600028F RID: 655 RVA: 0x0000B64C File Offset: 0x0000984C
				public ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interval = this.forParameter_interval.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040001B3 RID: 435
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040001B4 RID: 436
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAutomatedInteractorRandomActiveInterval> forParameter_interval;

				// Token: 0x020000C2 RID: 194
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040001B5 RID: 437
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040001B6 RID: 438
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAutomatedInteractorRandomActiveInterval>.Runtime runtime_interval;
				}
			}

			// Token: 0x020000C3 RID: 195
			// (Invoke) Token: 0x06000291 RID: 657
			public unsafe delegate void RunWithoutJobSystem_000001D7$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000C4 RID: 196
			internal static class RunWithoutJobSystem_000001D7$BurstDirectCall
			{
				// Token: 0x06000294 RID: 660 RVA: 0x0000B691 File Offset: 0x00009891
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.Pointer == 0)
					{
						ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.DeferredCompilation, methodof(ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.Pointer;
				}

				// Token: 0x06000295 RID: 661 RVA: 0x0000B6C0 File Offset: 0x000098C0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000296 RID: 662 RVA: 0x0000B6D8 File Offset: 0x000098D8
				public unsafe static void Constructor()
				{
					ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000297 RID: 663 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000298 RID: 664 RVA: 0x0000B6E9 File Offset: 0x000098E9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000001D7$BurstDirectCall()
				{
					ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.Constructor();
				}

				// Token: 0x06000299 RID: 665 RVA: 0x0000B6F0 File Offset: 0x000098F0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D7$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ResetAutomatedInteractorActiveIntervalAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040001B7 RID: 439
				private static IntPtr Pointer;

				// Token: 0x040001B8 RID: 440
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
