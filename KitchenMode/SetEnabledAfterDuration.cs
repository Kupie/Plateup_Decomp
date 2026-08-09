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
	// Token: 0x02000161 RID: 353
	public class SetEnabledAfterDuration : GameSystemBase
	{
		// Token: 0x06000359 RID: 857 RVA: 0x0000FB58 File Offset: 0x0000DD58
		protected override void OnUpdate()
		{
			SetEnabledAfterDuration.<>c__DisplayClass0_0 CS$<>8__locals1 = default(SetEnabledAfterDuration.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000FC28 File Offset: 0x0000DE28
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SetEnabledAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000FC78 File Offset: 0x0000DE78
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CSetEnabledAfterDuration>(),
				ComponentType.ReadOnly<CTakesDuration>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000FD0E File Offset: 0x0000DF0E
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000002BD$BurstDirectCall()
		{
			SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.Initialize();
		}

		// Token: 0x04000315 RID: 789
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000316 RID: 790
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000163 RID: 355
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000360 RID: 864 RVA: 0x0000FD2C File Offset: 0x0000DF2C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CSetEnabledAfterDuration set, in CTakesDuration duration)
			{
				if (!duration.Active || duration.Remaining > 0f)
				{
					return;
				}
				bool flag = !this._ComponentDataFromEntity_CIsInactive_0.HasComponent(e);
				if (flag && !set.Activate)
				{
					this.ecb.AddComponent<CIsInactive>(e);
				}
				if (!flag && set.Activate)
				{
					this.ecb.RemoveComponent<CIsInactive>(e);
				}
			}

			// Token: 0x06000361 RID: 865 RVA: 0x0000FD8C File Offset: 0x0000DF8C
			public void ReadFromDisplayClass(ref SetEnabledAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000362 RID: 866 RVA: 0x0000FD9A File Offset: 0x0000DF9A
			public void WriteToDisplayClass(ref SetEnabledAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000363 RID: 867 RVA: 0x0000FDA8 File Offset: 0x0000DFA8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000364 RID: 868 RVA: 0x0000FDEC File Offset: 0x0000DFEC
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_set.For(i), runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x06000365 RID: 869 RVA: 0x0000FE5F File Offset: 0x0000E05F
			public void ScheduleTimeInitialize(SetEnabledAfterDuration componentSystem, ref SetEnabledAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
			}

			// Token: 0x06000366 RID: 870 RVA: 0x0000FE84 File Offset: 0x0000E084
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000367 RID: 871 RVA: 0x0000FE90 File Offset: 0x0000E090
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000319 RID: 793
			public EntityCommandBuffer ecb;

			// Token: 0x0400031A RID: 794
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

			// Token: 0x0400031B RID: 795
			private SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400031C RID: 796
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400031D RID: 797
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400031E RID: 798
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000164 RID: 356
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000368 RID: 872 RVA: 0x0000FEB1 File Offset: 0x0000E0B1
				public void ScheduleTimeInitialize(SetEnabledAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_set.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000369 RID: 873 RVA: 0x0000FEDC File Offset: 0x0000E0DC
				public SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_set = this.forParameter_set.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400031F RID: 799
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000320 RID: 800
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CSetEnabledAfterDuration> forParameter_set;

				// Token: 0x04000321 RID: 801
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x02000165 RID: 357
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000322 RID: 802
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000323 RID: 803
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CSetEnabledAfterDuration>.Runtime runtime_set;

					// Token: 0x04000324 RID: 804
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}

			// Token: 0x02000166 RID: 358
			// (Invoke) Token: 0x0600036B RID: 875
			public unsafe delegate void RunWithoutJobSystem_000002BD$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000167 RID: 359
			internal static class RunWithoutJobSystem_000002BD$BurstDirectCall
			{
				// Token: 0x0600036E RID: 878 RVA: 0x0000FF36 File Offset: 0x0000E136
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.Pointer == 0)
					{
						SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.DeferredCompilation, methodof(SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.Pointer;
				}

				// Token: 0x0600036F RID: 879 RVA: 0x0000FF64 File Offset: 0x0000E164
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000370 RID: 880 RVA: 0x0000FF7C File Offset: 0x0000E17C
				public unsafe static void Constructor()
				{
					SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000371 RID: 881 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000372 RID: 882 RVA: 0x0000FF8D File Offset: 0x0000E18D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000002BD$BurstDirectCall()
				{
					SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.Constructor();
				}

				// Token: 0x06000373 RID: 883 RVA: 0x0000FF94 File Offset: 0x0000E194
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002BD$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					SetEnabledAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000325 RID: 805
				private static IntPtr Pointer;

				// Token: 0x04000326 RID: 806
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
