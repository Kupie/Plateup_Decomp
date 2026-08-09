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
	// Token: 0x0200050E RID: 1294
	public class CleanFires : GameSystemBase
	{
		// Token: 0x06000EA7 RID: 3751 RVA: 0x0003EC6F File Offset: 0x0003CE6F
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CHasFireSubEntity) }));
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x0003ECA0 File Offset: 0x0003CEA0
		protected override void OnUpdate()
		{
			CleanFires.<>c__DisplayClass1_0 CS$<>8__locals1 = default(CleanFires.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = new DeferredEntityContext(base.EntityManager);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ctx).Dispose();
			}
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x0003ED94 File Offset: 0x0003CF94
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CleanFires.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x0003EDE4 File Offset: 0x0003CFE4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CHasFireSubEntity>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x0003EE47 File Offset: 0x0003D047
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000BC0$BurstDirectCall()
		{
			CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.Initialize();
		}

		// Token: 0x04000E04 RID: 3588
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000E05 RID: 3589
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000510 RID: 1296
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000EAF RID: 3759 RVA: 0x0003EE64 File Offset: 0x0003D064
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CHasFireSubEntity fire)
			{
				bool flag = false;
				if (this._ComponentDataFromEntity_CFireImmune_0.HasComponent(e) || !this._ComponentDataFromEntity_CFire_1.HasComponent(fire))
				{
					this.ctx.Context.Remove<CIsOnFire>(e);
					this.ctx.Context.Remove<CHasFireSubEntity>(e);
					flag = true;
				}
				if (!this._ComponentDataFromEntity_CIsOnFire_2.HasComponent(e) || flag)
				{
					if (this._ComponentDataFromEntity_CFire_1.HasComponent(fire))
					{
						this.ctx.Context.Destroy(fire);
					}
					this.ctx.Context.Remove<CHasFireSubEntity>(e);
				}
			}

			// Token: 0x06000EB0 RID: 3760 RVA: 0x0003EF24 File Offset: 0x0003D124
			public void ReadFromDisplayClass(ref CleanFires.<>c__DisplayClass1_0 displayClass)
			{
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000EB1 RID: 3761 RVA: 0x0003EF32 File Offset: 0x0003D132
			public void WriteToDisplayClass(ref CleanFires.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000EB2 RID: 3762 RVA: 0x0003EF40 File Offset: 0x0003D140
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000EB3 RID: 3763 RVA: 0x0003EF84 File Offset: 0x0003D184
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_fire.For(i));
				}
			}

			// Token: 0x06000EB4 RID: 3764 RVA: 0x0003EFE8 File Offset: 0x0003D1E8
			public void ScheduleTimeInitialize(CleanFires componentSystem, ref CleanFires.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CFireImmune_0 = componentSystem.GetComponentDataFromEntity<CFireImmune>(true);
				this._ComponentDataFromEntity_CFire_1 = componentSystem.GetComponentDataFromEntity<CFire>(true);
				this._ComponentDataFromEntity_CIsOnFire_2 = componentSystem.GetComponentDataFromEntity<CIsOnFire>(true);
			}

			// Token: 0x06000EB5 RID: 3765 RVA: 0x0003F027 File Offset: 0x0003D227
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000EB6 RID: 3766 RVA: 0x0003F030 File Offset: 0x0003D230
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E08 RID: 3592
			public DeferredEntityContext ctx;

			// Token: 0x04000E09 RID: 3593
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CFireImmune> _ComponentDataFromEntity_CFireImmune_0;

			// Token: 0x04000E0A RID: 3594
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CFire> _ComponentDataFromEntity_CFire_1;

			// Token: 0x04000E0B RID: 3595
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CIsOnFire> _ComponentDataFromEntity_CIsOnFire_2;

			// Token: 0x04000E0C RID: 3596
			private CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E0D RID: 3597
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E0E RID: 3598
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000E0F RID: 3599
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000511 RID: 1297
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000EB7 RID: 3767 RVA: 0x0003F051 File Offset: 0x0003D251
				public void ScheduleTimeInitialize(CleanFires componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_fire.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000EB8 RID: 3768 RVA: 0x0003F070 File Offset: 0x0003D270
				public CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_fire = this.forParameter_fire.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E10 RID: 3600
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000E11 RID: 3601
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CHasFireSubEntity> forParameter_fire;

				// Token: 0x02000512 RID: 1298
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000E12 RID: 3602
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000E13 RID: 3603
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHasFireSubEntity>.Runtime runtime_fire;
				}
			}

			// Token: 0x02000513 RID: 1299
			// (Invoke) Token: 0x06000EBA RID: 3770
			public unsafe delegate void RunWithoutJobSystem_00000BC0$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000514 RID: 1300
			internal static class RunWithoutJobSystem_00000BC0$BurstDirectCall
			{
				// Token: 0x06000EBD RID: 3773 RVA: 0x0003F0B5 File Offset: 0x0003D2B5
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.Pointer == 0)
					{
						CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.DeferredCompilation, methodof(CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.Pointer;
				}

				// Token: 0x06000EBE RID: 3774 RVA: 0x0003F0E4 File Offset: 0x0003D2E4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000EBF RID: 3775 RVA: 0x0003F0FC File Offset: 0x0003D2FC
				public unsafe static void Constructor()
				{
					CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000EC0 RID: 3776 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000EC1 RID: 3777 RVA: 0x0003F10D File Offset: 0x0003D30D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000BC0$BurstDirectCall()
				{
					CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.Constructor();
				}

				// Token: 0x06000EC2 RID: 3778 RVA: 0x0003F114 File Offset: 0x0003D314
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BC0$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CleanFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000E14 RID: 3604
				private static IntPtr Pointer;

				// Token: 0x04000E15 RID: 3605
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
