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
	// Token: 0x0200019A RID: 410
	public class CleanOrphanedEffects : GameSystemBase
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x000124A0 File Offset: 0x000106A0
		protected override void OnUpdate()
		{
			CleanOrphanedEffects.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CleanOrphanedEffects.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0001256C File Offset: 0x0001076C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CleanOrphanedEffects.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000125BC File Offset: 0x000107BC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CAttachedEffect>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001261F File Offset: 0x0001081F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000343$BurstDirectCall()
		{
			CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.Initialize();
		}

		// Token: 0x040003AC RID: 940
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003AD RID: 941
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200019C RID: 412
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600042E RID: 1070 RVA: 0x00012626 File Offset: 0x00010826
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CAttachedEffect effect)
			{
				if (!this._ComponentDataFromEntity_CAppliance_0.HasComponent(effect.Parent))
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x0600042F RID: 1071 RVA: 0x00012648 File Offset: 0x00010848
			public void ReadFromDisplayClass(ref CleanOrphanedEffects.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000430 RID: 1072 RVA: 0x00012656 File Offset: 0x00010856
			public void WriteToDisplayClass(ref CleanOrphanedEffects.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000431 RID: 1073 RVA: 0x00012664 File Offset: 0x00010864
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000432 RID: 1074 RVA: 0x000126A8 File Offset: 0x000108A8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_effect.For(i));
				}
			}

			// Token: 0x06000433 RID: 1075 RVA: 0x0001270C File Offset: 0x0001090C
			public void ScheduleTimeInitialize(CleanOrphanedEffects componentSystem, ref CleanOrphanedEffects.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CAppliance_0 = componentSystem.GetComponentDataFromEntity<CAppliance>(true);
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x00012731 File Offset: 0x00010931
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000435 RID: 1077 RVA: 0x0001273C File Offset: 0x0001093C
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040003B0 RID: 944
			public EntityCommandBuffer ecb;

			// Token: 0x040003B1 RID: 945
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CAppliance> _ComponentDataFromEntity_CAppliance_0;

			// Token: 0x040003B2 RID: 946
			private CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040003B3 RID: 947
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040003B4 RID: 948
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040003B5 RID: 949
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200019D RID: 413
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000436 RID: 1078 RVA: 0x0001275D File Offset: 0x0001095D
				public void ScheduleTimeInitialize(CleanOrphanedEffects componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_effect.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000437 RID: 1079 RVA: 0x0001277C File Offset: 0x0001097C
				public CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_effect = this.forParameter_effect.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040003B6 RID: 950
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040003B7 RID: 951
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAttachedEffect> forParameter_effect;

				// Token: 0x0200019E RID: 414
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040003B8 RID: 952
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040003B9 RID: 953
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAttachedEffect>.Runtime runtime_effect;
				}
			}

			// Token: 0x0200019F RID: 415
			// (Invoke) Token: 0x06000439 RID: 1081
			public unsafe delegate void RunWithoutJobSystem_00000343$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001A0 RID: 416
			internal static class RunWithoutJobSystem_00000343$BurstDirectCall
			{
				// Token: 0x0600043C RID: 1084 RVA: 0x000127C1 File Offset: 0x000109C1
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.Pointer == 0)
					{
						CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.DeferredCompilation, methodof(CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.Pointer;
				}

				// Token: 0x0600043D RID: 1085 RVA: 0x000127F0 File Offset: 0x000109F0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600043E RID: 1086 RVA: 0x00012808 File Offset: 0x00010A08
				public unsafe static void Constructor()
				{
					CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600043F RID: 1087 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000440 RID: 1088 RVA: 0x00012819 File Offset: 0x00010A19
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000343$BurstDirectCall()
				{
					CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.Constructor();
				}

				// Token: 0x06000441 RID: 1089 RVA: 0x00012820 File Offset: 0x00010A20
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000343$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CleanOrphanedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040003BA RID: 954
				private static IntPtr Pointer;

				// Token: 0x040003BB RID: 955
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
