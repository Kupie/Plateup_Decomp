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
	// Token: 0x02000264 RID: 612
	public class PassivelyEmptyBins : GameSystemBase
	{
		// Token: 0x06000693 RID: 1683 RVA: 0x0001B87C File Offset: 0x00019A7C
		protected override void OnUpdate()
		{
			PassivelyEmptyBins.<>c__DisplayClass0_0 CS$<>8__locals1 = default(PassivelyEmptyBins.<>c__DisplayClass0_0);
			CS$<>8__locals1.time = base.Time.TotalTime;
			ForEachLambdaJobDescription entities = base.Entities;
			PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001B93C File Offset: 0x00019B3C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PassivelyEmptyBins.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001B98C File Offset: 0x00019B8C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CApplianceBin>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001B9EF File Offset: 0x00019BEF
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000543$BurstDirectCall()
		{
			PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.Initialize();
		}

		// Token: 0x040005DE RID: 1502
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040005DF RID: 1503
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000266 RID: 614
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600069A RID: 1690 RVA: 0x0001BA0C File Offset: 0x00019C0C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CApplianceBin bin)
			{
				if (bin.SelfEmptyTime == 0f)
				{
					return;
				}
				if (bin.CurrentAmount <= 0)
				{
					return;
				}
				if (bin.NextEmptyTime == 0f)
				{
					bin.NextEmptyTime = this.time + bin.SelfEmptyTime;
					return;
				}
				if (bin.NextEmptyTime < this.time)
				{
					bin.CurrentAmount--;
					bin.NextEmptyTime = 0f;
				}
			}

			// Token: 0x0600069B RID: 1691 RVA: 0x0001BA76 File Offset: 0x00019C76
			public void ReadFromDisplayClass(ref PassivelyEmptyBins.<>c__DisplayClass0_0 displayClass)
			{
				this.time = displayClass.time;
			}

			// Token: 0x0600069C RID: 1692 RVA: 0x0001BA84 File Offset: 0x00019C84
			public void WriteToDisplayClass(ref PassivelyEmptyBins.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.time = this.time;
			}

			// Token: 0x0600069D RID: 1693 RVA: 0x0001BA94 File Offset: 0x00019C94
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600069E RID: 1694 RVA: 0x0001BAD8 File Offset: 0x00019CD8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_bin.For(i));
				}
			}

			// Token: 0x0600069F RID: 1695 RVA: 0x0001BB3C File Offset: 0x00019D3C
			public void ScheduleTimeInitialize(PassivelyEmptyBins componentSystem, ref PassivelyEmptyBins.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006A0 RID: 1696 RVA: 0x0001BB54 File Offset: 0x00019D54
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060006A1 RID: 1697 RVA: 0x0001BB60 File Offset: 0x00019D60
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040005E1 RID: 1505
			public float time;

			// Token: 0x040005E2 RID: 1506
			private PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040005E3 RID: 1507
			[NativeDisableUnsafePtrRestriction]
			private unsafe PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040005E4 RID: 1508
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040005E5 RID: 1509
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000267 RID: 615
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006A2 RID: 1698 RVA: 0x0001BB81 File Offset: 0x00019D81
				public void ScheduleTimeInitialize(PassivelyEmptyBins componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_bin.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060006A3 RID: 1699 RVA: 0x0001BBA0 File Offset: 0x00019DA0
				public PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_bin = this.forParameter_bin.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040005E6 RID: 1510
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040005E7 RID: 1511
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplianceBin> forParameter_bin;

				// Token: 0x02000268 RID: 616
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040005E8 RID: 1512
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040005E9 RID: 1513
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplianceBin>.Runtime runtime_bin;
				}
			}

			// Token: 0x02000269 RID: 617
			// (Invoke) Token: 0x060006A5 RID: 1701
			public unsafe delegate void RunWithoutJobSystem_00000543$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200026A RID: 618
			internal static class RunWithoutJobSystem_00000543$BurstDirectCall
			{
				// Token: 0x060006A8 RID: 1704 RVA: 0x0001BBE5 File Offset: 0x00019DE5
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.Pointer == 0)
					{
						PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.DeferredCompilation, methodof(PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.Pointer;
				}

				// Token: 0x060006A9 RID: 1705 RVA: 0x0001BC14 File Offset: 0x00019E14
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060006AA RID: 1706 RVA: 0x0001BC2C File Offset: 0x00019E2C
				public unsafe static void Constructor()
				{
					PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060006AB RID: 1707 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060006AC RID: 1708 RVA: 0x0001BC3D File Offset: 0x00019E3D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000543$BurstDirectCall()
				{
					PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.Constructor();
				}

				// Token: 0x060006AD RID: 1709 RVA: 0x0001BC44 File Offset: 0x00019E44
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000543$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					PassivelyEmptyBins.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040005EA RID: 1514
				private static IntPtr Pointer;

				// Token: 0x040005EB RID: 1515
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
