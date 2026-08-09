using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020004B7 RID: 1207
	public class EnforceBounds : GameSystemBase
	{
		// Token: 0x06000D91 RID: 3473 RVA: 0x0003A8F8 File Offset: 0x00038AF8
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0003A98C File Offset: 0x00038B8C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = EnforceBounds.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0003A9DC File Offset: 0x00038BDC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CPatience>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0003AA3F File Offset: 0x00038C3F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000AE4$BurstDirectCall()
		{
			EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.Initialize();
		}

		// Token: 0x04000CFD RID: 3325
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000CFE RID: 3326
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020004B9 RID: 1209
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000D99 RID: 3481 RVA: 0x0003AA52 File Offset: 0x00038C52
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CPatience patience)
			{
				patience.RemainingTime = math.clamp(patience.RemainingTime, 0f, patience.StartTime);
			}

			// Token: 0x06000D9A RID: 3482 RVA: 0x0003AA70 File Offset: 0x00038C70
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000D9B RID: 3483 RVA: 0x0003AAB4 File Offset: 0x00038CB4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_patience.For(i));
				}
			}

			// Token: 0x06000D9C RID: 3484 RVA: 0x0003AB18 File Offset: 0x00038D18
			public void ScheduleTimeInitialize(EnforceBounds componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000D9D RID: 3485 RVA: 0x0003AB29 File Offset: 0x00038D29
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000D9E RID: 3486 RVA: 0x0003AB34 File Offset: 0x00038D34
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000D01 RID: 3329
			private EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000D02 RID: 3330
			[NativeDisableUnsafePtrRestriction]
			private unsafe EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000D03 RID: 3331
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000D04 RID: 3332
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020004BA RID: 1210
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000D9F RID: 3487 RVA: 0x0003AB55 File Offset: 0x00038D55
				public void ScheduleTimeInitialize(EnforceBounds componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000DA0 RID: 3488 RVA: 0x0003AB74 File Offset: 0x00038D74
				public EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000D05 RID: 3333
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000D06 RID: 3334
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x020004BB RID: 1211
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000D07 RID: 3335
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000D08 RID: 3336
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;
				}
			}

			// Token: 0x020004BC RID: 1212
			// (Invoke) Token: 0x06000DA2 RID: 3490
			public unsafe delegate void RunWithoutJobSystem_00000AE4$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020004BD RID: 1213
			internal static class RunWithoutJobSystem_00000AE4$BurstDirectCall
			{
				// Token: 0x06000DA5 RID: 3493 RVA: 0x0003ABB9 File Offset: 0x00038DB9
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.Pointer == 0)
					{
						EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.DeferredCompilation, methodof(EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.Pointer;
				}

				// Token: 0x06000DA6 RID: 3494 RVA: 0x0003ABE8 File Offset: 0x00038DE8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000DA7 RID: 3495 RVA: 0x0003AC00 File Offset: 0x00038E00
				public unsafe static void Constructor()
				{
					EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000DA8 RID: 3496 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000DA9 RID: 3497 RVA: 0x0003AC11 File Offset: 0x00038E11
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000AE4$BurstDirectCall()
				{
					EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.Constructor();
				}

				// Token: 0x06000DAA RID: 3498 RVA: 0x0003AC18 File Offset: 0x00038E18
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AE4$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					EnforceBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000D09 RID: 3337
				private static IntPtr Pointer;

				// Token: 0x04000D0A RID: 3338
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
