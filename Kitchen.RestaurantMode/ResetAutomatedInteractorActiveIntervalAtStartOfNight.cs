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
	// Token: 0x020000C5 RID: 197
	public class ResetAutomatedInteractorActiveIntervalAtStartOfNight : StartOfNightSystem
	{
		// Token: 0x0600029A RID: 666 RVA: 0x0000B724 File Offset: 0x00009924
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000B7B8 File Offset: 0x000099B8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000B808 File Offset: 0x00009A08
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAutomatedInteractorRandomActiveInterval>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000B86B File Offset: 0x00009A6B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000001E5$BurstDirectCall()
		{
			ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.Initialize();
		}

		// Token: 0x040001B9 RID: 441
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001BA RID: 442
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000C7 RID: 199
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002A2 RID: 674 RVA: 0x0000B87E File Offset: 0x00009A7E
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CAutomatedInteractorRandomActiveInterval interval)
			{
				interval.Active = false;
				interval.RemainingSeconds = 0f;
			}

			// Token: 0x060002A3 RID: 675 RVA: 0x0000B894 File Offset: 0x00009A94
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002A4 RID: 676 RVA: 0x0000B8D8 File Offset: 0x00009AD8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_interval.For(i));
				}
			}

			// Token: 0x060002A5 RID: 677 RVA: 0x0000B93C File Offset: 0x00009B3C
			public void ScheduleTimeInitialize(ResetAutomatedInteractorActiveIntervalAtStartOfNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060002A6 RID: 678 RVA: 0x0000B94D File Offset: 0x00009B4D
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060002A7 RID: 679 RVA: 0x0000B958 File Offset: 0x00009B58
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040001BD RID: 445
			private ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040001BE RID: 446
			[NativeDisableUnsafePtrRestriction]
			private unsafe ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040001BF RID: 447
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040001C0 RID: 448
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000C8 RID: 200
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002A8 RID: 680 RVA: 0x0000B979 File Offset: 0x00009B79
				public void ScheduleTimeInitialize(ResetAutomatedInteractorActiveIntervalAtStartOfNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interval.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060002A9 RID: 681 RVA: 0x0000B998 File Offset: 0x00009B98
				public ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interval = this.forParameter_interval.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040001C1 RID: 449
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040001C2 RID: 450
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAutomatedInteractorRandomActiveInterval> forParameter_interval;

				// Token: 0x020000C9 RID: 201
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040001C3 RID: 451
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040001C4 RID: 452
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAutomatedInteractorRandomActiveInterval>.Runtime runtime_interval;
				}
			}

			// Token: 0x020000CA RID: 202
			// (Invoke) Token: 0x060002AB RID: 683
			public unsafe delegate void RunWithoutJobSystem_000001E5$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000CB RID: 203
			internal static class RunWithoutJobSystem_000001E5$BurstDirectCall
			{
				// Token: 0x060002AE RID: 686 RVA: 0x0000B9DD File Offset: 0x00009BDD
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.Pointer == 0)
					{
						ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.DeferredCompilation, methodof(ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.Pointer;
				}

				// Token: 0x060002AF RID: 687 RVA: 0x0000BA0C File Offset: 0x00009C0C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060002B0 RID: 688 RVA: 0x0000BA24 File Offset: 0x00009C24
				public unsafe static void Constructor()
				{
					ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060002B1 RID: 689 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060002B2 RID: 690 RVA: 0x0000BA35 File Offset: 0x00009C35
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000001E5$BurstDirectCall()
				{
					ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.Constructor();
				}

				// Token: 0x060002B3 RID: 691 RVA: 0x0000BA3C File Offset: 0x00009C3C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001E5$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ResetAutomatedInteractorActiveIntervalAtStartOfNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040001C5 RID: 453
				private static IntPtr Pointer;

				// Token: 0x040001C6 RID: 454
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
