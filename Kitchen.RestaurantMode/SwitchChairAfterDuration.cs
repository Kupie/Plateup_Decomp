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
	// Token: 0x02000293 RID: 659
	public class SwitchChairAfterDuration : GameSystemBase
	{
		// Token: 0x060007E0 RID: 2016 RVA: 0x00026EA8 File Offset: 0x000250A8
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00026F3C File Offset: 0x0002513C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SwitchChairAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00026F8C File Offset: 0x0002518C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadWrite<CApplianceGhostChair>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00026FFF File Offset: 0x000251FF
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000006A7$BurstDirectCall()
		{
			SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.Initialize();
		}

		// Token: 0x04000688 RID: 1672
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000689 RID: 1673
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000295 RID: 661
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060007E8 RID: 2024 RVA: 0x00027028 File Offset: 0x00025228
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration, ref CApplianceGhostChair chair)
			{
				if (!duration.Active)
				{
					return;
				}
				if (duration.Remaining <= 0f)
				{
					chair.IsDisabled = !chair.IsDisabled;
					duration.Remaining = duration.Total;
					duration.Active = false;
					duration.IsInverse = !chair.IsDisabled;
					duration.RequiresRelease = true;
				}
			}

			// Token: 0x060007E9 RID: 2025 RVA: 0x00027084 File Offset: 0x00025284
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060007EA RID: 2026 RVA: 0x000270C8 File Offset: 0x000252C8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_chair.For(i));
				}
			}

			// Token: 0x060007EB RID: 2027 RVA: 0x0002713B File Offset: 0x0002533B
			public void ScheduleTimeInitialize(SwitchChairAfterDuration componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060007EC RID: 2028 RVA: 0x0002714C File Offset: 0x0002534C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060007ED RID: 2029 RVA: 0x00027158 File Offset: 0x00025358
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400068C RID: 1676
			private SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400068D RID: 1677
			[NativeDisableUnsafePtrRestriction]
			private unsafe SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400068E RID: 1678
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400068F RID: 1679
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000296 RID: 662
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060007EE RID: 2030 RVA: 0x00027179 File Offset: 0x00025379
				public void ScheduleTimeInitialize(SwitchChairAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_chair.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060007EF RID: 2031 RVA: 0x000271A4 File Offset: 0x000253A4
				public SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_chair = this.forParameter_chair.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000690 RID: 1680
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000691 RID: 1681
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000692 RID: 1682
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplianceGhostChair> forParameter_chair;

				// Token: 0x02000297 RID: 663
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000693 RID: 1683
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000694 RID: 1684
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000695 RID: 1685
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplianceGhostChair>.Runtime runtime_chair;
				}
			}

			// Token: 0x02000298 RID: 664
			// (Invoke) Token: 0x060007F1 RID: 2033
			public unsafe delegate void RunWithoutJobSystem_000006A7$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000299 RID: 665
			internal static class RunWithoutJobSystem_000006A7$BurstDirectCall
			{
				// Token: 0x060007F4 RID: 2036 RVA: 0x000271FE File Offset: 0x000253FE
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.Pointer == 0)
					{
						SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.DeferredCompilation, methodof(SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.Pointer;
				}

				// Token: 0x060007F5 RID: 2037 RVA: 0x0002722C File Offset: 0x0002542C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060007F6 RID: 2038 RVA: 0x00027244 File Offset: 0x00025444
				public unsafe static void Constructor()
				{
					SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060007F7 RID: 2039 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060007F8 RID: 2040 RVA: 0x00027255 File Offset: 0x00025455
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000006A7$BurstDirectCall()
				{
					SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.Constructor();
				}

				// Token: 0x060007F9 RID: 2041 RVA: 0x0002725C File Offset: 0x0002545C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000006A7$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					SwitchChairAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000696 RID: 1686
				private static IntPtr Pointer;

				// Token: 0x04000697 RID: 1687
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
