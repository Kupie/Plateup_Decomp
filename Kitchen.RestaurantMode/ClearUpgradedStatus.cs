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
	// Token: 0x0200014D RID: 333
	public class ClearUpgradedStatus : StartOfNightSystem
	{
		// Token: 0x06000450 RID: 1104 RVA: 0x00014104 File Offset: 0x00012304
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00014198 File Offset: 0x00012398
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ClearUpgradedStatus.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000141E8 File Offset: 0x000123E8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CBlueprintStore>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001424B File Offset: 0x0001244B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000036B$BurstDirectCall()
		{
			ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.Initialize();
		}

		// Token: 0x04000313 RID: 787
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000314 RID: 788
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200014F RID: 335
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000458 RID: 1112 RVA: 0x0001425E File Offset: 0x0001245E
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CBlueprintStore store)
			{
				store.HasBeenUpgraded = false;
				store.HasBeenMadeFree = false;
			}

			// Token: 0x06000459 RID: 1113 RVA: 0x00014270 File Offset: 0x00012470
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600045A RID: 1114 RVA: 0x000142B4 File Offset: 0x000124B4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_store.For(i));
				}
			}

			// Token: 0x0600045B RID: 1115 RVA: 0x00014318 File Offset: 0x00012518
			public void ScheduleTimeInitialize(ClearUpgradedStatus componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600045C RID: 1116 RVA: 0x00014329 File Offset: 0x00012529
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600045D RID: 1117 RVA: 0x00014334 File Offset: 0x00012534
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000317 RID: 791
			private ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000318 RID: 792
			[NativeDisableUnsafePtrRestriction]
			private unsafe ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000319 RID: 793
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400031A RID: 794
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000150 RID: 336
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600045E RID: 1118 RVA: 0x00014355 File Offset: 0x00012555
				public void ScheduleTimeInitialize(ClearUpgradedStatus componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_store.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600045F RID: 1119 RVA: 0x00014374 File Offset: 0x00012574
				public ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_store = this.forParameter_store.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400031B RID: 795
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400031C RID: 796
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CBlueprintStore> forParameter_store;

				// Token: 0x02000151 RID: 337
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400031D RID: 797
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400031E RID: 798
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CBlueprintStore>.Runtime runtime_store;
				}
			}

			// Token: 0x02000152 RID: 338
			// (Invoke) Token: 0x06000461 RID: 1121
			public unsafe delegate void RunWithoutJobSystem_0000036B$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000153 RID: 339
			internal static class RunWithoutJobSystem_0000036B$BurstDirectCall
			{
				// Token: 0x06000464 RID: 1124 RVA: 0x000143B9 File Offset: 0x000125B9
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.Pointer == 0)
					{
						ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.DeferredCompilation, methodof(ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.Pointer;
				}

				// Token: 0x06000465 RID: 1125 RVA: 0x000143E8 File Offset: 0x000125E8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000466 RID: 1126 RVA: 0x00014400 File Offset: 0x00012600
				public unsafe static void Constructor()
				{
					ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000467 RID: 1127 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000468 RID: 1128 RVA: 0x00014411 File Offset: 0x00012611
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000036B$BurstDirectCall()
				{
					ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.Constructor();
				}

				// Token: 0x06000469 RID: 1129 RVA: 0x00014418 File Offset: 0x00012618
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000036B$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ClearUpgradedStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400031F RID: 799
				private static IntPtr Pointer;

				// Token: 0x04000320 RID: 800
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
