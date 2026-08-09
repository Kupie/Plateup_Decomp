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
	// Token: 0x02000495 RID: 1173
	public class ClearOccupations : GameSystemBase
	{
		// Token: 0x06000D17 RID: 3351 RVA: 0x00038C04 File Offset: 0x00036E04
		protected override void OnUpdate()
		{
			ClearOccupations.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ClearOccupations.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00038CD0 File Offset: 0x00036ED0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ClearOccupations.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00038D20 File Offset: 0x00036F20
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<COccupiedByGroup>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00038D83 File Offset: 0x00036F83
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000A8F$BurstDirectCall()
		{
			ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.Initialize();
		}

		// Token: 0x04000C9A RID: 3226
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000C9B RID: 3227
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000497 RID: 1175
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000D1E RID: 3358 RVA: 0x00038D8A File Offset: 0x00036F8A
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref COccupiedByGroup occupied)
			{
				if (!this._ComponentDataFromEntity_CCustomerGroup_0.HasComponent(occupied.Group))
				{
					this.ecb.RemoveComponent<COccupiedByGroup>(e);
				}
			}

			// Token: 0x06000D1F RID: 3359 RVA: 0x00038DAC File Offset: 0x00036FAC
			public void ReadFromDisplayClass(ref ClearOccupations.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000D20 RID: 3360 RVA: 0x00038DBA File Offset: 0x00036FBA
			public void WriteToDisplayClass(ref ClearOccupations.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000D21 RID: 3361 RVA: 0x00038DC8 File Offset: 0x00036FC8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000D22 RID: 3362 RVA: 0x00038E0C File Offset: 0x0003700C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_occupied.For(i));
				}
			}

			// Token: 0x06000D23 RID: 3363 RVA: 0x00038E70 File Offset: 0x00037070
			public void ScheduleTimeInitialize(ClearOccupations componentSystem, ref ClearOccupations.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CCustomerGroup_0 = componentSystem.GetComponentDataFromEntity<CCustomerGroup>(true);
			}

			// Token: 0x06000D24 RID: 3364 RVA: 0x00038E95 File Offset: 0x00037095
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000D25 RID: 3365 RVA: 0x00038EA0 File Offset: 0x000370A0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C9E RID: 3230
			public EntityCommandBuffer ecb;

			// Token: 0x04000C9F RID: 3231
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CCustomerGroup> _ComponentDataFromEntity_CCustomerGroup_0;

			// Token: 0x04000CA0 RID: 3232
			private ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000CA1 RID: 3233
			[NativeDisableUnsafePtrRestriction]
			private unsafe ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000CA2 RID: 3234
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000CA3 RID: 3235
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000498 RID: 1176
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000D26 RID: 3366 RVA: 0x00038EC1 File Offset: 0x000370C1
				public void ScheduleTimeInitialize(ClearOccupations componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_occupied.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000D27 RID: 3367 RVA: 0x00038EE0 File Offset: 0x000370E0
				public ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_occupied = this.forParameter_occupied.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000CA4 RID: 3236
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000CA5 RID: 3237
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<COccupiedByGroup> forParameter_occupied;

				// Token: 0x02000499 RID: 1177
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000CA6 RID: 3238
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000CA7 RID: 3239
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<COccupiedByGroup>.Runtime runtime_occupied;
				}
			}

			// Token: 0x0200049A RID: 1178
			// (Invoke) Token: 0x06000D29 RID: 3369
			public unsafe delegate void RunWithoutJobSystem_00000A8F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200049B RID: 1179
			internal static class RunWithoutJobSystem_00000A8F$BurstDirectCall
			{
				// Token: 0x06000D2C RID: 3372 RVA: 0x00038F25 File Offset: 0x00037125
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.Pointer == 0)
					{
						ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.DeferredCompilation, methodof(ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.Pointer;
				}

				// Token: 0x06000D2D RID: 3373 RVA: 0x00038F54 File Offset: 0x00037154
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000D2E RID: 3374 RVA: 0x00038F6C File Offset: 0x0003716C
				public unsafe static void Constructor()
				{
					ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000D2F RID: 3375 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000D30 RID: 3376 RVA: 0x00038F7D File Offset: 0x0003717D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000A8F$BurstDirectCall()
				{
					ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.Constructor();
				}

				// Token: 0x06000D31 RID: 3377 RVA: 0x00038F84 File Offset: 0x00037184
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A8F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ClearOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000CA8 RID: 3240
				private static IntPtr Pointer;

				// Token: 0x04000CA9 RID: 3241
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
