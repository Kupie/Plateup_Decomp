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
	// Token: 0x020001B8 RID: 440
	[UpdateInGroup(typeof(DetermineEffectsGroup))]
	public class DetermineSelf : GameEffectSystemBase
	{
		// Token: 0x0600048D RID: 1165 RVA: 0x00013BD0 File Offset: 0x00011DD0
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00013C64 File Offset: 0x00011E64
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineSelf.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00013CB4 File Offset: 0x00011EB4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAffectedBy>() };
			entityQueryDesc.Any = new ComponentType[]
			{
				ComponentType.ReadWrite<CEffectRangeSelf>(),
				ComponentType.ReadWrite<CEffectRangeTableSet>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00013D4A File Offset: 0x00011F4A
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000390$BurstDirectCall()
		{
			DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.Initialize();
		}

		// Token: 0x04000403 RID: 1027
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000404 RID: 1028
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020001BA RID: 442
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000495 RID: 1173 RVA: 0x00013D5D File Offset: 0x00011F5D
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CAffectedBy> affected_by)
			{
				affected_by.Add(e);
			}

			// Token: 0x06000496 RID: 1174 RVA: 0x00013D6C File Offset: 0x00011F6C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000497 RID: 1175 RVA: 0x00013DB0 File Offset: 0x00011FB0
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CAffectedBy> dynamicBuffer = runtimes.runtime_affected_by.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer);
				}
			}

			// Token: 0x06000498 RID: 1176 RVA: 0x00013E1C File Offset: 0x0001201C
			public void ScheduleTimeInitialize(DetermineSelf componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000499 RID: 1177 RVA: 0x00013E2D File Offset: 0x0001202D
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600049A RID: 1178 RVA: 0x00013E38 File Offset: 0x00012038
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000407 RID: 1031
			private DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000408 RID: 1032
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000409 RID: 1033
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400040A RID: 1034
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001BB RID: 443
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600049B RID: 1179 RVA: 0x00013E59 File Offset: 0x00012059
				public void ScheduleTimeInitialize(DetermineSelf componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_affected_by.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600049C RID: 1180 RVA: 0x00013E78 File Offset: 0x00012078
				public DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_affected_by = this.forParameter_affected_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400040B RID: 1035
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400040C RID: 1036
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CAffectedBy> forParameter_affected_by;

				// Token: 0x020001BC RID: 444
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400040D RID: 1037
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400040E RID: 1038
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CAffectedBy>.Runtime runtime_affected_by;
				}
			}

			// Token: 0x020001BD RID: 445
			// (Invoke) Token: 0x0600049E RID: 1182
			public unsafe delegate void RunWithoutJobSystem_00000390$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001BE RID: 446
			internal static class RunWithoutJobSystem_00000390$BurstDirectCall
			{
				// Token: 0x060004A1 RID: 1185 RVA: 0x00013EBD File Offset: 0x000120BD
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.Pointer == 0)
					{
						DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.DeferredCompilation, methodof(DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.Pointer;
				}

				// Token: 0x060004A2 RID: 1186 RVA: 0x00013EEC File Offset: 0x000120EC
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060004A3 RID: 1187 RVA: 0x00013F04 File Offset: 0x00012104
				public unsafe static void Constructor()
				{
					DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060004A4 RID: 1188 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060004A5 RID: 1189 RVA: 0x00013F15 File Offset: 0x00012115
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000390$BurstDirectCall()
				{
					DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.Constructor();
				}

				// Token: 0x060004A6 RID: 1190 RVA: 0x00013F1C File Offset: 0x0001211C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000390$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DetermineSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400040F RID: 1039
				private static IntPtr Pointer;

				// Token: 0x04000410 RID: 1040
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
