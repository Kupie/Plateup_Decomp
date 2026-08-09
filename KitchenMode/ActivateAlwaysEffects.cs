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
	// Token: 0x02000172 RID: 370
	[UpdateInGroup(typeof(ActivateEffectsGroup))]
	public class ActivateAlwaysEffects : GameSystemBase
	{
		// Token: 0x0600039A RID: 922 RVA: 0x00010950 File Offset: 0x0000EB50
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000109E4 File Offset: 0x0000EBE4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ActivateAlwaysEffects.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00010A34 File Offset: 0x0000EC34
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CAppliesEffect>(),
				ComponentType.ReadOnly<CEffectAlways>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00010AA7 File Offset: 0x0000ECA7
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000002E5$BurstDirectCall()
		{
			ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.Initialize();
		}

		// Token: 0x04000343 RID: 835
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000344 RID: 836
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000174 RID: 372
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060003A2 RID: 930 RVA: 0x00010ABA File Offset: 0x0000ECBA
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CAppliesEffect effect, in CEffectAlways always)
			{
				effect.IsActive = true;
			}

			// Token: 0x060003A3 RID: 931 RVA: 0x00010AC4 File Offset: 0x0000ECC4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060003A4 RID: 932 RVA: 0x00010B08 File Offset: 0x0000ED08
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CAppliesEffect ptr = ref runtimes.runtime_effect.For(i);
					CEffectAlways ceffectAlways = runtimes.runtime_always.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ceffectAlways);
				}
			}

			// Token: 0x060003A5 RID: 933 RVA: 0x00010B83 File Offset: 0x0000ED83
			public void ScheduleTimeInitialize(ActivateAlwaysEffects componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060003A6 RID: 934 RVA: 0x00010B94 File Offset: 0x0000ED94
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060003A7 RID: 935 RVA: 0x00010BA0 File Offset: 0x0000EDA0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000347 RID: 839
			private ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000348 RID: 840
			[NativeDisableUnsafePtrRestriction]
			private unsafe ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000349 RID: 841
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400034A RID: 842
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000175 RID: 373
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060003A8 RID: 936 RVA: 0x00010BC1 File Offset: 0x0000EDC1
				public void ScheduleTimeInitialize(ActivateAlwaysEffects componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_effect.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_always.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060003A9 RID: 937 RVA: 0x00010BEC File Offset: 0x0000EDEC
				public ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_effect = this.forParameter_effect.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_always = this.forParameter_always.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400034B RID: 843
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400034C RID: 844
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAppliesEffect> forParameter_effect;

				// Token: 0x0400034D RID: 845
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CEffectAlways> forParameter_always;

				// Token: 0x02000176 RID: 374
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400034E RID: 846
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400034F RID: 847
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAppliesEffect>.Runtime runtime_effect;

					// Token: 0x04000350 RID: 848
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CEffectAlways>.Runtime runtime_always;
				}
			}

			// Token: 0x02000177 RID: 375
			// (Invoke) Token: 0x060003AB RID: 939
			public unsafe delegate void RunWithoutJobSystem_000002E5$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000178 RID: 376
			internal static class RunWithoutJobSystem_000002E5$BurstDirectCall
			{
				// Token: 0x060003AE RID: 942 RVA: 0x00010C46 File Offset: 0x0000EE46
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.Pointer == 0)
					{
						ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.DeferredCompilation, methodof(ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.Pointer;
				}

				// Token: 0x060003AF RID: 943 RVA: 0x00010C74 File Offset: 0x0000EE74
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060003B0 RID: 944 RVA: 0x00010C8C File Offset: 0x0000EE8C
				public unsafe static void Constructor()
				{
					ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060003B1 RID: 945 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060003B2 RID: 946 RVA: 0x00010C9D File Offset: 0x0000EE9D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000002E5$BurstDirectCall()
				{
					ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.Constructor();
				}

				// Token: 0x060003B3 RID: 947 RVA: 0x00010CA4 File Offset: 0x0000EEA4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002E5$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ActivateAlwaysEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000351 RID: 849
				private static IntPtr Pointer;

				// Token: 0x04000352 RID: 850
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
