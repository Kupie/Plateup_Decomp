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
	// Token: 0x02000063 RID: 99
	public class EmptyBinsAtNight : NightSystem
	{
		// Token: 0x0600013F RID: 319 RVA: 0x00007920 File Offset: 0x00005B20
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000079B4 File Offset: 0x00005BB4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = EmptyBinsAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00007A04 File Offset: 0x00005C04
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CApplianceBin>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00007A67 File Offset: 0x00005C67
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000102$BurstDirectCall()
		{
			EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.Initialize();
		}

		// Token: 0x040000E4 RID: 228
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040000E5 RID: 229
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000065 RID: 101
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000147 RID: 327 RVA: 0x00007A7A File Offset: 0x00005C7A
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CApplianceBin bin)
			{
				bin.CurrentAmount = 0;
				bin.NextEmptyTime = 0f;
			}

			// Token: 0x06000148 RID: 328 RVA: 0x00007A90 File Offset: 0x00005C90
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000149 RID: 329 RVA: 0x00007AD4 File Offset: 0x00005CD4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_bin.For(i));
				}
			}

			// Token: 0x0600014A RID: 330 RVA: 0x00007B38 File Offset: 0x00005D38
			public void ScheduleTimeInitialize(EmptyBinsAtNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600014B RID: 331 RVA: 0x00007B49 File Offset: 0x00005D49
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600014C RID: 332 RVA: 0x00007B54 File Offset: 0x00005D54
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000E8 RID: 232
			private EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000E9 RID: 233
			[NativeDisableUnsafePtrRestriction]
			private unsafe EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000EA RID: 234
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040000EB RID: 235
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000066 RID: 102
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600014D RID: 333 RVA: 0x00007B75 File Offset: 0x00005D75
				public void ScheduleTimeInitialize(EmptyBinsAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_bin.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600014E RID: 334 RVA: 0x00007B94 File Offset: 0x00005D94
				public EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_bin = this.forParameter_bin.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000EC RID: 236
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040000ED RID: 237
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplianceBin> forParameter_bin;

				// Token: 0x02000067 RID: 103
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040000EE RID: 238
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000EF RID: 239
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplianceBin>.Runtime runtime_bin;
				}
			}

			// Token: 0x02000068 RID: 104
			// (Invoke) Token: 0x06000150 RID: 336
			public unsafe delegate void RunWithoutJobSystem_00000102$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000069 RID: 105
			internal static class RunWithoutJobSystem_00000102$BurstDirectCall
			{
				// Token: 0x06000153 RID: 339 RVA: 0x00007BD9 File Offset: 0x00005DD9
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.Pointer == 0)
					{
						EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.DeferredCompilation, methodof(EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.Pointer;
				}

				// Token: 0x06000154 RID: 340 RVA: 0x00007C08 File Offset: 0x00005E08
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000155 RID: 341 RVA: 0x00007C20 File Offset: 0x00005E20
				public unsafe static void Constructor()
				{
					EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000156 RID: 342 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000157 RID: 343 RVA: 0x00007C31 File Offset: 0x00005E31
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000102$BurstDirectCall()
				{
					EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.Constructor();
				}

				// Token: 0x06000158 RID: 344 RVA: 0x00007C38 File Offset: 0x00005E38
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000102$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					EmptyBinsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040000F0 RID: 240
				private static IntPtr Pointer;

				// Token: 0x040000F1 RID: 241
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
