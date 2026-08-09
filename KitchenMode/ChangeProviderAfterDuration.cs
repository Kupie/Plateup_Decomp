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
	// Token: 0x02000110 RID: 272
	public class ChangeProviderAfterDuration : GameSystemBase
	{
		// Token: 0x06000240 RID: 576 RVA: 0x0000CB68 File Offset: 0x0000AD68
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ChangeProviderAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000CC4C File Offset: 0x0000AE4C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemProvider>(),
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CChangeProviderAfterDuration>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000CCF2 File Offset: 0x0000AEF2
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000020F$BurstDirectCall()
		{
			ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.Initialize();
		}

		// Token: 0x0400024E RID: 590
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400024F RID: 591
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000112 RID: 274
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000248 RID: 584 RVA: 0x0000CD05 File Offset: 0x0000AF05
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CItemProvider provider, in CTakesDuration duration, in CChangeProviderAfterDuration change)
			{
				if (!provider.Matches(change.ReplaceItem) && duration.Remaining <= 0f && duration.Active)
				{
					provider.SetAsItem(change.ReplaceItem);
				}
			}

			// Token: 0x06000249 RID: 585 RVA: 0x0000CD38 File Offset: 0x0000AF38
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600024A RID: 586 RVA: 0x0000CD7C File Offset: 0x0000AF7C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_provider.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_change.For(i));
				}
			}

			// Token: 0x0600024B RID: 587 RVA: 0x0000CDFE File Offset: 0x0000AFFE
			public void ScheduleTimeInitialize(ChangeProviderAfterDuration componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600024C RID: 588 RVA: 0x0000CE0F File Offset: 0x0000B00F
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600024D RID: 589 RVA: 0x0000CE18 File Offset: 0x0000B018
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000252 RID: 594
			private ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000253 RID: 595
			[NativeDisableUnsafePtrRestriction]
			private unsafe ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000254 RID: 596
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000255 RID: 597
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000113 RID: 275
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600024E RID: 590 RVA: 0x0000CE39 File Offset: 0x0000B039
				public void ScheduleTimeInitialize(ChangeProviderAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_change.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600024F RID: 591 RVA: 0x0000CE70 File Offset: 0x0000B070
				public ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000256 RID: 598
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000257 RID: 599
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x04000258 RID: 600
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000259 RID: 601
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CChangeProviderAfterDuration> forParameter_change;

				// Token: 0x02000114 RID: 276
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400025A RID: 602
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400025B RID: 603
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;

					// Token: 0x0400025C RID: 604
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x0400025D RID: 605
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CChangeProviderAfterDuration>.Runtime runtime_change;
				}
			}

			// Token: 0x02000115 RID: 277
			// (Invoke) Token: 0x06000251 RID: 593
			public unsafe delegate void RunWithoutJobSystem_0000020F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000116 RID: 278
			internal static class RunWithoutJobSystem_0000020F$BurstDirectCall
			{
				// Token: 0x06000254 RID: 596 RVA: 0x0000CEDF File Offset: 0x0000B0DF
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.Pointer == 0)
					{
						ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.DeferredCompilation, methodof(ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.Pointer;
				}

				// Token: 0x06000255 RID: 597 RVA: 0x0000CF0C File Offset: 0x0000B10C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000256 RID: 598 RVA: 0x0000CF24 File Offset: 0x0000B124
				public unsafe static void Constructor()
				{
					ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000257 RID: 599 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000258 RID: 600 RVA: 0x0000CF35 File Offset: 0x0000B135
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000020F$BurstDirectCall()
				{
					ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.Constructor();
				}

				// Token: 0x06000259 RID: 601 RVA: 0x0000CF3C File Offset: 0x0000B13C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000020F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ChangeProviderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400025E RID: 606
				private static IntPtr Pointer;

				// Token: 0x0400025F RID: 607
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
