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
	// Token: 0x02000128 RID: 296
	[UpdateInGroup(typeof(PausedInteractionGroup), OrderLast = true)]
	public class PauseBlocksInteractions : GenericSystemBase
	{
		// Token: 0x06000349 RID: 841 RVA: 0x0000E534 File Offset: 0x0000C734
		protected override void OnUpdate()
		{
			PauseBlocksInteractions.<>c__DisplayClass0_0 CS$<>8__locals1 = default(PauseBlocksInteractions.<>c__DisplayClass0_0);
			base.GetCommandBuffer(ECB.PostInteraction);
			CS$<>8__locals1.is_paused = base.Time.IsPaused;
			ForEachLambdaJobDescription entities = base.Entities;
			PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000E604 File Offset: 0x0000C804
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PauseBlocksInteractions.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000E654 File Offset: 0x0000C854
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAttemptingInteraction>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000E6B7 File Offset: 0x0000C8B7
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000002AD$BurstDirectCall()
		{
			PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.Initialize();
		}

		// Token: 0x0400030D RID: 781
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400030E RID: 782
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200012A RID: 298
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000350 RID: 848 RVA: 0x0000E6BE File Offset: 0x0000C8BE
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity player, ref CAttemptingInteraction interact)
			{
				if (interact.Result == InteractionResult.Performed)
				{
					return;
				}
				if (!this.is_paused)
				{
					return;
				}
				interact.Result = InteractionResult.Performed;
			}

			// Token: 0x06000351 RID: 849 RVA: 0x0000E6DA File Offset: 0x0000C8DA
			public void ReadFromDisplayClass(ref PauseBlocksInteractions.<>c__DisplayClass0_0 displayClass)
			{
				this.is_paused = displayClass.is_paused;
			}

			// Token: 0x06000352 RID: 850 RVA: 0x0000E6E8 File Offset: 0x0000C8E8
			public void WriteToDisplayClass(ref PauseBlocksInteractions.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.is_paused = this.is_paused;
			}

			// Token: 0x06000353 RID: 851 RVA: 0x0000E6F8 File Offset: 0x0000C8F8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000354 RID: 852 RVA: 0x0000E73C File Offset: 0x0000C93C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_player.For(i), runtimes.runtime_interact.For(i));
				}
			}

			// Token: 0x06000355 RID: 853 RVA: 0x0000E7A0 File Offset: 0x0000C9A0
			public void ScheduleTimeInitialize(PauseBlocksInteractions componentSystem, ref PauseBlocksInteractions.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000356 RID: 854 RVA: 0x0000E7B8 File Offset: 0x0000C9B8
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000357 RID: 855 RVA: 0x0000E7C4 File Offset: 0x0000C9C4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000310 RID: 784
			public bool is_paused;

			// Token: 0x04000311 RID: 785
			private PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000312 RID: 786
			[NativeDisableUnsafePtrRestriction]
			private unsafe PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000313 RID: 787
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000314 RID: 788
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200012B RID: 299
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000358 RID: 856 RVA: 0x0000E7E5 File Offset: 0x0000C9E5
				public void ScheduleTimeInitialize(PauseBlocksInteractions componentSystem)
				{
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interact.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000359 RID: 857 RVA: 0x0000E804 File Offset: 0x0000CA04
				public PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interact = this.forParameter_interact.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000315 RID: 789
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_player;

				// Token: 0x04000316 RID: 790
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAttemptingInteraction> forParameter_interact;

				// Token: 0x0200012C RID: 300
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000317 RID: 791
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_player;

					// Token: 0x04000318 RID: 792
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAttemptingInteraction>.Runtime runtime_interact;
				}
			}

			// Token: 0x0200012D RID: 301
			// (Invoke) Token: 0x0600035B RID: 859
			public unsafe delegate void RunWithoutJobSystem_000002AD$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200012E RID: 302
			internal static class RunWithoutJobSystem_000002AD$BurstDirectCall
			{
				// Token: 0x0600035E RID: 862 RVA: 0x0000E849 File Offset: 0x0000CA49
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.Pointer == 0)
					{
						PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.DeferredCompilation, methodof(PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.Pointer;
				}

				// Token: 0x0600035F RID: 863 RVA: 0x0000E878 File Offset: 0x0000CA78
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000360 RID: 864 RVA: 0x0000E890 File Offset: 0x0000CA90
				public unsafe static void Constructor()
				{
					PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000361 RID: 865 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06000362 RID: 866 RVA: 0x0000E8A1 File Offset: 0x0000CAA1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000002AD$BurstDirectCall()
				{
					PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.Constructor();
				}

				// Token: 0x06000363 RID: 867 RVA: 0x0000E8A8 File Offset: 0x0000CAA8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002AD$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					PauseBlocksInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000319 RID: 793
				private static IntPtr Pointer;

				// Token: 0x0400031A RID: 794
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
