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
	// Token: 0x020000CC RID: 204
	public class UpdateAutomatedInteractorActiveIntervalAtDay : DaySystem
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x0000BA70 File Offset: 0x00009C70
		protected override void OnUpdate()
		{
			UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass0_0);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000BB30 File Offset: 0x00009D30
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateAutomatedInteractorActiveIntervalAtDay.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000BB80 File Offset: 0x00009D80
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAutomatedInteractorRandomActiveInterval>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000BBE3 File Offset: 0x00009DE3
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000001F4$BurstDirectCall()
		{
			UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.Initialize();
		}

		// Token: 0x040001C7 RID: 455
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001C8 RID: 456
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000CE RID: 206
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002BB RID: 699 RVA: 0x0000BC00 File Offset: 0x00009E00
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CAutomatedInteractorRandomActiveInterval interval)
			{
				interval.RemainingSeconds -= this.dt;
				if (interval.RemainingSeconds > 0f)
				{
					return;
				}
				interval.RemainingSeconds = global::UnityEngine.Random.Range(interval.MinSeconds, interval.MaxSeconds);
				interval.Active = !interval.Active;
			}

			// Token: 0x060002BC RID: 700 RVA: 0x0000BC51 File Offset: 0x00009E51
			public void ReadFromDisplayClass(ref UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass0_0 displayClass)
			{
				this.dt = displayClass.dt;
			}

			// Token: 0x060002BD RID: 701 RVA: 0x0000BC5F File Offset: 0x00009E5F
			public void WriteToDisplayClass(ref UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.dt = this.dt;
			}

			// Token: 0x060002BE RID: 702 RVA: 0x0000BC70 File Offset: 0x00009E70
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002BF RID: 703 RVA: 0x0000BCB4 File Offset: 0x00009EB4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_interval.For(i));
				}
			}

			// Token: 0x060002C0 RID: 704 RVA: 0x0000BD18 File Offset: 0x00009F18
			public void ScheduleTimeInitialize(UpdateAutomatedInteractorActiveIntervalAtDay componentSystem, ref UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060002C1 RID: 705 RVA: 0x0000BD30 File Offset: 0x00009F30
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060002C2 RID: 706 RVA: 0x0000BD3C File Offset: 0x00009F3C
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040001CA RID: 458
			public float dt;

			// Token: 0x040001CB RID: 459
			private UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040001CC RID: 460
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040001CD RID: 461
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040001CE RID: 462
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000CF RID: 207
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002C3 RID: 707 RVA: 0x0000BD5D File Offset: 0x00009F5D
				public void ScheduleTimeInitialize(UpdateAutomatedInteractorActiveIntervalAtDay componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interval.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060002C4 RID: 708 RVA: 0x0000BD7C File Offset: 0x00009F7C
				public UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interval = this.forParameter_interval.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040001CF RID: 463
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040001D0 RID: 464
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAutomatedInteractorRandomActiveInterval> forParameter_interval;

				// Token: 0x020000D0 RID: 208
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040001D1 RID: 465
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040001D2 RID: 466
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAutomatedInteractorRandomActiveInterval>.Runtime runtime_interval;
				}
			}

			// Token: 0x020000D1 RID: 209
			// (Invoke) Token: 0x060002C6 RID: 710
			public unsafe delegate void RunWithoutJobSystem_000001F4$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000D2 RID: 210
			internal static class RunWithoutJobSystem_000001F4$BurstDirectCall
			{
				// Token: 0x060002C9 RID: 713 RVA: 0x0000BDC1 File Offset: 0x00009FC1
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.Pointer == 0)
					{
						UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.DeferredCompilation, methodof(UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.Pointer;
				}

				// Token: 0x060002CA RID: 714 RVA: 0x0000BDF0 File Offset: 0x00009FF0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060002CB RID: 715 RVA: 0x0000BE08 File Offset: 0x0000A008
				public unsafe static void Constructor()
				{
					UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060002CC RID: 716 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060002CD RID: 717 RVA: 0x0000BE19 File Offset: 0x0000A019
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000001F4$BurstDirectCall()
				{
					UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.Constructor();
				}

				// Token: 0x060002CE RID: 718 RVA: 0x0000BE20 File Offset: 0x0000A020
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F4$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateAutomatedInteractorActiveIntervalAtDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040001D3 RID: 467
				private static IntPtr Pointer;

				// Token: 0x040001D4 RID: 468
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
