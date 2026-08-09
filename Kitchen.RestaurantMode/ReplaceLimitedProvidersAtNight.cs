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
	// Token: 0x02000085 RID: 133
	public class ReplaceLimitedProvidersAtNight : NightSystem
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x00009364 File Offset: 0x00007564
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000093F8 File Offset: 0x000075F8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ReplaceLimitedProvidersAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00009448 File Offset: 0x00007648
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemProvider>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CDynamicItemProvider>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x000094CE File Offset: 0x000076CE
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000153$BurstDirectCall()
		{
			ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.Initialize();
		}

		// Token: 0x0400013C RID: 316
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400013D RID: 317
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000087 RID: 135
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060001BC RID: 444 RVA: 0x000094E1 File Offset: 0x000076E1
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CItemProvider provider)
			{
				provider.Available = (provider.EmptyAtNight ? 0 : provider.Maximum);
			}

			// Token: 0x060001BD RID: 445 RVA: 0x000094FC File Offset: 0x000076FC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060001BE RID: 446 RVA: 0x00009540 File Offset: 0x00007740
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_provider.For(i));
				}
			}

			// Token: 0x060001BF RID: 447 RVA: 0x000095A4 File Offset: 0x000077A4
			public void ScheduleTimeInitialize(ReplaceLimitedProvidersAtNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060001C0 RID: 448 RVA: 0x000095B5 File Offset: 0x000077B5
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060001C1 RID: 449 RVA: 0x000095C0 File Offset: 0x000077C0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000140 RID: 320
			private ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000141 RID: 321
			[NativeDisableUnsafePtrRestriction]
			private unsafe ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000142 RID: 322
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000143 RID: 323
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000088 RID: 136
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060001C2 RID: 450 RVA: 0x000095E1 File Offset: 0x000077E1
				public void ScheduleTimeInitialize(ReplaceLimitedProvidersAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060001C3 RID: 451 RVA: 0x00009600 File Offset: 0x00007800
				public ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000144 RID: 324
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000145 RID: 325
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x02000089 RID: 137
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000146 RID: 326
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000147 RID: 327
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;
				}
			}

			// Token: 0x0200008A RID: 138
			// (Invoke) Token: 0x060001C5 RID: 453
			public unsafe delegate void RunWithoutJobSystem_00000153$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200008B RID: 139
			internal static class RunWithoutJobSystem_00000153$BurstDirectCall
			{
				// Token: 0x060001C8 RID: 456 RVA: 0x00009645 File Offset: 0x00007845
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.Pointer == 0)
					{
						ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.DeferredCompilation, methodof(ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.Pointer;
				}

				// Token: 0x060001C9 RID: 457 RVA: 0x00009674 File Offset: 0x00007874
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060001CA RID: 458 RVA: 0x0000968C File Offset: 0x0000788C
				public unsafe static void Constructor()
				{
					ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060001CB RID: 459 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060001CC RID: 460 RVA: 0x0000969D File Offset: 0x0000789D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000153$BurstDirectCall()
				{
					ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.Constructor();
				}

				// Token: 0x060001CD RID: 461 RVA: 0x000096A4 File Offset: 0x000078A4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000153$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ReplaceLimitedProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000148 RID: 328
				private static IntPtr Pointer;

				// Token: 0x04000149 RID: 329
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
