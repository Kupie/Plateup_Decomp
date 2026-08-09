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
	// Token: 0x0200007E RID: 126
	public class RemoveDynamicProvidersAtNight : NightSystem
	{
		// Token: 0x0600019A RID: 410 RVA: 0x00008FC0 File Offset: 0x000071C0
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00009054 File Offset: 0x00007254
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RemoveDynamicProvidersAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000090A4 File Offset: 0x000072A4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemProvider>(),
				ComponentType.ReadOnly<CDynamicItemProvider>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreservesContentsOvernight>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000913A File Offset: 0x0000733A
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000145$BurstDirectCall()
		{
			RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.Initialize();
		}

		// Token: 0x0400012C RID: 300
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400012D RID: 301
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000080 RID: 128
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060001A2 RID: 418 RVA: 0x0000914D File Offset: 0x0000734D
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CItemProvider provider, in CDynamicItemProvider dynamic_item_provider)
			{
				provider.Available = 0;
			}

			// Token: 0x060001A3 RID: 419 RVA: 0x00009158 File Offset: 0x00007358
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060001A4 RID: 420 RVA: 0x0000919C File Offset: 0x0000739C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_provider.For(i), runtimes.runtime_dynamic_item_provider.For(i));
				}
			}

			// Token: 0x060001A5 RID: 421 RVA: 0x0000920F File Offset: 0x0000740F
			public void ScheduleTimeInitialize(RemoveDynamicProvidersAtNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060001A6 RID: 422 RVA: 0x00009220 File Offset: 0x00007420
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060001A7 RID: 423 RVA: 0x0000922C File Offset: 0x0000742C
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000130 RID: 304
			private RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000131 RID: 305
			[NativeDisableUnsafePtrRestriction]
			private unsafe RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000132 RID: 306
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000133 RID: 307
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000081 RID: 129
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060001A8 RID: 424 RVA: 0x0000924D File Offset: 0x0000744D
				public void ScheduleTimeInitialize(RemoveDynamicProvidersAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_dynamic_item_provider.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060001A9 RID: 425 RVA: 0x00009278 File Offset: 0x00007478
				public RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_dynamic_item_provider = this.forParameter_dynamic_item_provider.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000134 RID: 308
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000135 RID: 309
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x04000136 RID: 310
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CDynamicItemProvider> forParameter_dynamic_item_provider;

				// Token: 0x02000082 RID: 130
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000137 RID: 311
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000138 RID: 312
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;

					// Token: 0x04000139 RID: 313
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CDynamicItemProvider>.Runtime runtime_dynamic_item_provider;
				}
			}

			// Token: 0x02000083 RID: 131
			// (Invoke) Token: 0x060001AB RID: 427
			public unsafe delegate void RunWithoutJobSystem_00000145$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000084 RID: 132
			internal static class RunWithoutJobSystem_00000145$BurstDirectCall
			{
				// Token: 0x060001AE RID: 430 RVA: 0x000092D2 File Offset: 0x000074D2
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.Pointer == 0)
					{
						RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.DeferredCompilation, methodof(RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.Pointer;
				}

				// Token: 0x060001AF RID: 431 RVA: 0x00009300 File Offset: 0x00007500
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060001B0 RID: 432 RVA: 0x00009318 File Offset: 0x00007518
				public unsafe static void Constructor()
				{
					RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060001B1 RID: 433 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060001B2 RID: 434 RVA: 0x00009329 File Offset: 0x00007529
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000145$BurstDirectCall()
				{
					RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.Constructor();
				}

				// Token: 0x060001B3 RID: 435 RVA: 0x00009330 File Offset: 0x00007530
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000145$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RemoveDynamicProvidersAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400013A RID: 314
				private static IntPtr Pointer;

				// Token: 0x0400013B RID: 315
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
