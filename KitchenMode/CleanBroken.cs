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
	// Token: 0x02000507 RID: 1287
	public class CleanBroken : GameSystemBase
	{
		// Token: 0x06000E8B RID: 3723 RVA: 0x0003E7F6 File Offset: 0x0003C9F6
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CHasBrokenSubEntity) }));
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0003E828 File Offset: 0x0003CA28
		protected override void OnUpdate()
		{
			CleanBroken.<>c__DisplayClass1_0 CS$<>8__locals1 = default(CleanBroken.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0003E8F4 File Offset: 0x0003CAF4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CleanBroken.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0003E944 File Offset: 0x0003CB44
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CHasBrokenSubEntity>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x0003E9A7 File Offset: 0x0003CBA7
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000BB0$BurstDirectCall()
		{
			CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.Initialize();
		}

		// Token: 0x04000DF2 RID: 3570
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000DF3 RID: 3571
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000509 RID: 1289
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000E93 RID: 3731 RVA: 0x0003E9C4 File Offset: 0x0003CBC4
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CHasBrokenSubEntity broken)
			{
				if (!this._ComponentDataFromEntity_CBrokenEntity_0.HasComponent(broken))
				{
					this.ecb.RemoveComponent<CIsBroken>(e);
					this.ecb.RemoveComponent<CHasBrokenSubEntity>(e);
				}
				if (!this._ComponentDataFromEntity_CIsBroken_1.HasComponent(e))
				{
					if (this._ComponentDataFromEntity_CFire_2.HasComponent(broken))
					{
						this.ecb.DestroyEntity(broken);
					}
					this.ecb.RemoveComponent<CHasBrokenSubEntity>(e);
				}
			}

			// Token: 0x06000E94 RID: 3732 RVA: 0x0003EA4C File Offset: 0x0003CC4C
			public void ReadFromDisplayClass(ref CleanBroken.<>c__DisplayClass1_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000E95 RID: 3733 RVA: 0x0003EA5A File Offset: 0x0003CC5A
			public void WriteToDisplayClass(ref CleanBroken.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000E96 RID: 3734 RVA: 0x0003EA68 File Offset: 0x0003CC68
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000E97 RID: 3735 RVA: 0x0003EAAC File Offset: 0x0003CCAC
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_broken.For(i));
				}
			}

			// Token: 0x06000E98 RID: 3736 RVA: 0x0003EB10 File Offset: 0x0003CD10
			public void ScheduleTimeInitialize(CleanBroken componentSystem, ref CleanBroken.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CBrokenEntity_0 = componentSystem.GetComponentDataFromEntity<CBrokenEntity>(true);
				this._ComponentDataFromEntity_CIsBroken_1 = componentSystem.GetComponentDataFromEntity<CIsBroken>(true);
				this._ComponentDataFromEntity_CFire_2 = componentSystem.GetComponentDataFromEntity<CFire>(true);
			}

			// Token: 0x06000E99 RID: 3737 RVA: 0x0003EB4F File Offset: 0x0003CD4F
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000E9A RID: 3738 RVA: 0x0003EB58 File Offset: 0x0003CD58
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000DF6 RID: 3574
			public EntityCommandBuffer ecb;

			// Token: 0x04000DF7 RID: 3575
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CBrokenEntity> _ComponentDataFromEntity_CBrokenEntity_0;

			// Token: 0x04000DF8 RID: 3576
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CIsBroken> _ComponentDataFromEntity_CIsBroken_1;

			// Token: 0x04000DF9 RID: 3577
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CFire> _ComponentDataFromEntity_CFire_2;

			// Token: 0x04000DFA RID: 3578
			private CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000DFB RID: 3579
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000DFC RID: 3580
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000DFD RID: 3581
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200050A RID: 1290
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000E9B RID: 3739 RVA: 0x0003EB79 File Offset: 0x0003CD79
				public void ScheduleTimeInitialize(CleanBroken componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_broken.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000E9C RID: 3740 RVA: 0x0003EB98 File Offset: 0x0003CD98
				public CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_broken = this.forParameter_broken.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000DFE RID: 3582
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000DFF RID: 3583
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHasBrokenSubEntity> forParameter_broken;

				// Token: 0x0200050B RID: 1291
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000E00 RID: 3584
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000E01 RID: 3585
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHasBrokenSubEntity>.Runtime runtime_broken;
				}
			}

			// Token: 0x0200050C RID: 1292
			// (Invoke) Token: 0x06000E9E RID: 3742
			public unsafe delegate void RunWithoutJobSystem_00000BB0$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200050D RID: 1293
			internal static class RunWithoutJobSystem_00000BB0$BurstDirectCall
			{
				// Token: 0x06000EA1 RID: 3745 RVA: 0x0003EBDD File Offset: 0x0003CDDD
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.Pointer == 0)
					{
						CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.DeferredCompilation, methodof(CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.Pointer;
				}

				// Token: 0x06000EA2 RID: 3746 RVA: 0x0003EC0C File Offset: 0x0003CE0C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000EA3 RID: 3747 RVA: 0x0003EC24 File Offset: 0x0003CE24
				public unsafe static void Constructor()
				{
					CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000EA4 RID: 3748 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000EA5 RID: 3749 RVA: 0x0003EC35 File Offset: 0x0003CE35
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000BB0$BurstDirectCall()
				{
					CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.Constructor();
				}

				// Token: 0x06000EA6 RID: 3750 RVA: 0x0003EC3C File Offset: 0x0003CE3C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BB0$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CleanBroken.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000E02 RID: 3586
				private static IntPtr Pointer;

				// Token: 0x04000E03 RID: 3587
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
