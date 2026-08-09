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
	// Token: 0x0200015A RID: 346
	public class ResetDurationAtNight : GameSystemBase
	{
		// Token: 0x0600033E RID: 830 RVA: 0x0000F790 File Offset: 0x0000D990
		protected override void OnUpdate()
		{
			ResetDurationAtNight.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ResetDurationAtNight.<>c__DisplayClass0_0);
			SGameTime time = base.Time;
			CS$<>8__locals1.is_night = base.Has<SIsNightTime>();
			ForEachLambdaJobDescription entities = base.Entities;
			ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000F858 File Offset: 0x0000DA58
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ResetDurationAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000F8A8 File Offset: 0x0000DAA8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CTakesDuration>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000F92E File Offset: 0x0000DB2E
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000002AE$BurstDirectCall()
		{
			ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.Initialize();
		}

		// Token: 0x04000307 RID: 775
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000308 RID: 776
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200015C RID: 348
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000345 RID: 837 RVA: 0x0000F935 File Offset: 0x0000DB35
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration)
			{
				if ((duration.Mode == InteractionMode.Items) & this.is_night)
				{
					duration.Remaining = duration.Total;
				}
			}

			// Token: 0x06000346 RID: 838 RVA: 0x0000F955 File Offset: 0x0000DB55
			public void ReadFromDisplayClass(ref ResetDurationAtNight.<>c__DisplayClass0_0 displayClass)
			{
				this.is_night = displayClass.is_night;
			}

			// Token: 0x06000347 RID: 839 RVA: 0x0000F963 File Offset: 0x0000DB63
			public void WriteToDisplayClass(ref ResetDurationAtNight.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.is_night = this.is_night;
			}

			// Token: 0x06000348 RID: 840 RVA: 0x0000F974 File Offset: 0x0000DB74
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000349 RID: 841 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x0600034A RID: 842 RVA: 0x0000FA1C File Offset: 0x0000DC1C
			public void ScheduleTimeInitialize(ResetDurationAtNight componentSystem, ref ResetDurationAtNight.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600034B RID: 843 RVA: 0x0000FA34 File Offset: 0x0000DC34
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600034C RID: 844 RVA: 0x0000FA40 File Offset: 0x0000DC40
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400030A RID: 778
			public bool is_night;

			// Token: 0x0400030B RID: 779
			private ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400030C RID: 780
			[NativeDisableUnsafePtrRestriction]
			private unsafe ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400030D RID: 781
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400030E RID: 782
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200015D RID: 349
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600034D RID: 845 RVA: 0x0000FA61 File Offset: 0x0000DC61
				public void ScheduleTimeInitialize(ResetDurationAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600034E RID: 846 RVA: 0x0000FA80 File Offset: 0x0000DC80
				public ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400030F RID: 783
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000310 RID: 784
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0200015E RID: 350
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000311 RID: 785
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000312 RID: 786
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}

			// Token: 0x0200015F RID: 351
			// (Invoke) Token: 0x06000350 RID: 848
			public unsafe delegate void RunWithoutJobSystem_000002AE$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000160 RID: 352
			internal static class RunWithoutJobSystem_000002AE$BurstDirectCall
			{
				// Token: 0x06000353 RID: 851 RVA: 0x0000FAC5 File Offset: 0x0000DCC5
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.Pointer == 0)
					{
						ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.DeferredCompilation, methodof(ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.Pointer;
				}

				// Token: 0x06000354 RID: 852 RVA: 0x0000FAF4 File Offset: 0x0000DCF4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000355 RID: 853 RVA: 0x0000FB0C File Offset: 0x0000DD0C
				public unsafe static void Constructor()
				{
					ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000356 RID: 854 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000357 RID: 855 RVA: 0x0000FB1D File Offset: 0x0000DD1D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000002AE$BurstDirectCall()
				{
					ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.Constructor();
				}

				// Token: 0x06000358 RID: 856 RVA: 0x0000FB24 File Offset: 0x0000DD24
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AE$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ResetDurationAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000313 RID: 787
				private static IntPtr Pointer;

				// Token: 0x04000314 RID: 788
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
