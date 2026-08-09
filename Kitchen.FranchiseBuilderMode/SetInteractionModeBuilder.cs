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
	// Token: 0x02000023 RID: 35
	public class SetInteractionModeBuilder : FranchiseBuilderSystem
	{
		// Token: 0x06000070 RID: 112 RVA: 0x000044C0 File Offset: 0x000026C0
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004554 File Offset: 0x00002754
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SetInteractionModeBuilder.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000045A4 File Offset: 0x000027A4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlayer>(),
				ComponentType.ReadWrite<CIsInteractor>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004617 File Offset: 0x00002817
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000006F$BurstDirectCall()
		{
			SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.Initialize();
		}

		// Token: 0x04000056 RID: 86
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000057 RID: 87
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000025 RID: 37
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000078 RID: 120 RVA: 0x00004631 File Offset: 0x00002831
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CIsInteractor interactor)
			{
				interactor.Mode = InteractionMode.Items;
			}

			// Token: 0x06000079 RID: 121 RVA: 0x0000463C File Offset: 0x0000283C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600007A RID: 122 RVA: 0x00004680 File Offset: 0x00002880
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_interactor.For(i));
				}
			}

			// Token: 0x0600007B RID: 123 RVA: 0x000046E4 File Offset: 0x000028E4
			public void ScheduleTimeInitialize(SetInteractionModeBuilder componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600007C RID: 124 RVA: 0x000046F5 File Offset: 0x000028F5
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600007D RID: 125 RVA: 0x00004700 File Offset: 0x00002900
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400005A RID: 90
			private SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400005B RID: 91
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400005C RID: 92
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400005D RID: 93
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000026 RID: 38
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600007E RID: 126 RVA: 0x00004721 File Offset: 0x00002921
				public void ScheduleTimeInitialize(SetInteractionModeBuilder componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interactor.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600007F RID: 127 RVA: 0x00004740 File Offset: 0x00002940
				public SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interactor = this.forParameter_interactor.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400005E RID: 94
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400005F RID: 95
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CIsInteractor> forParameter_interactor;

				// Token: 0x02000027 RID: 39
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000060 RID: 96
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000061 RID: 97
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CIsInteractor>.Runtime runtime_interactor;
				}
			}

			// Token: 0x02000028 RID: 40
			// (Invoke) Token: 0x06000081 RID: 129
			public unsafe delegate void RunWithoutJobSystem_0000006F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000029 RID: 41
			internal static class RunWithoutJobSystem_0000006F$BurstDirectCall
			{
				// Token: 0x06000084 RID: 132 RVA: 0x00004785 File Offset: 0x00002985
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.Pointer == 0)
					{
						SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.DeferredCompilation, methodof(SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.Pointer;
				}

				// Token: 0x06000085 RID: 133 RVA: 0x000047B4 File Offset: 0x000029B4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000086 RID: 134 RVA: 0x000047CC File Offset: 0x000029CC
				public unsafe static void Constructor()
				{
					SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000087 RID: 135 RVA: 0x000032EE File Offset: 0x000014EE
				public static void Initialize()
				{
				}

				// Token: 0x06000088 RID: 136 RVA: 0x000047DD File Offset: 0x000029DD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000006F$BurstDirectCall()
				{
					SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.Constructor();
				}

				// Token: 0x06000089 RID: 137 RVA: 0x000047E4 File Offset: 0x000029E4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000006F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000062 RID: 98
				private static IntPtr Pointer;

				// Token: 0x04000063 RID: 99
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
