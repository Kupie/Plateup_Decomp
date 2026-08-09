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
	// Token: 0x02000035 RID: 53
	public class CratesProvideLoadout : FranchiseSystem
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00004D40 File Offset: 0x00002F40
		protected override void OnUpdate()
		{
			CratesProvideLoadout.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CratesProvideLoadout.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004E00 File Offset: 0x00003000
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CratesProvideLoadout.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004E50 File Offset: 0x00003050
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CCrateAppliance>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CProvidesLoadoutItem>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004ED6 File Offset: 0x000030D6
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000000A3$BurstDirectCall()
		{
			CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.Initialize();
		}

		// Token: 0x04000084 RID: 132
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000085 RID: 133
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000037 RID: 55
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000AA RID: 170 RVA: 0x00004EF4 File Offset: 0x000030F4
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CCrateAppliance upgrade)
			{
				this.ecb.AddComponent<CProvidesLoadoutItem>(e, new CProvidesLoadoutItem
				{
					ID = upgrade.Appliance
				});
			}

			// Token: 0x060000AB RID: 171 RVA: 0x00004F23 File Offset: 0x00003123
			public void ReadFromDisplayClass(ref CratesProvideLoadout.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00004F31 File Offset: 0x00003131
			public void WriteToDisplayClass(ref CratesProvideLoadout.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060000AD RID: 173 RVA: 0x00004F40 File Offset: 0x00003140
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000AE RID: 174 RVA: 0x00004F84 File Offset: 0x00003184
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_upgrade.For(i));
				}
			}

			// Token: 0x060000AF RID: 175 RVA: 0x00004FE8 File Offset: 0x000031E8
			public void ScheduleTimeInitialize(CratesProvideLoadout componentSystem, ref CratesProvideLoadout.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060000B0 RID: 176 RVA: 0x00005000 File Offset: 0x00003200
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060000B1 RID: 177 RVA: 0x0000500C File Offset: 0x0000320C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000087 RID: 135
			public EntityCommandBuffer ecb;

			// Token: 0x04000088 RID: 136
			private CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000089 RID: 137
			[NativeDisableUnsafePtrRestriction]
			private unsafe CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400008A RID: 138
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400008B RID: 139
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000038 RID: 56
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000B2 RID: 178 RVA: 0x0000502D File Offset: 0x0000322D
				public void ScheduleTimeInitialize(CratesProvideLoadout componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_upgrade.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000B3 RID: 179 RVA: 0x0000504C File Offset: 0x0000324C
				public CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_upgrade = this.forParameter_upgrade.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400008C RID: 140
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400008D RID: 141
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCrateAppliance> forParameter_upgrade;

				// Token: 0x02000039 RID: 57
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400008E RID: 142
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400008F RID: 143
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CCrateAppliance>.Runtime runtime_upgrade;
				}
			}

			// Token: 0x0200003A RID: 58
			// (Invoke) Token: 0x060000B5 RID: 181
			public unsafe delegate void RunWithoutJobSystem_000000A3$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200003B RID: 59
			internal static class RunWithoutJobSystem_000000A3$BurstDirectCall
			{
				// Token: 0x060000B8 RID: 184 RVA: 0x00005091 File Offset: 0x00003291
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.Pointer == 0)
					{
						CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.DeferredCompilation, methodof(CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.Pointer;
				}

				// Token: 0x060000B9 RID: 185 RVA: 0x000050C0 File Offset: 0x000032C0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060000BA RID: 186 RVA: 0x000050D8 File Offset: 0x000032D8
				public unsafe static void Constructor()
				{
					CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060000BB RID: 187 RVA: 0x00002B13 File Offset: 0x00000D13
				public static void Initialize()
				{
				}

				// Token: 0x060000BC RID: 188 RVA: 0x000050E9 File Offset: 0x000032E9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000A3$BurstDirectCall()
				{
					CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.Constructor();
				}

				// Token: 0x060000BD RID: 189 RVA: 0x000050F0 File Offset: 0x000032F0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A3$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CratesProvideLoadout.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000090 RID: 144
				private static IntPtr Pointer;

				// Token: 0x04000091 RID: 145
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
