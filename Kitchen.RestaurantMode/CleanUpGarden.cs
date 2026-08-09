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
	// Token: 0x020000EC RID: 236
	public class CleanUpGarden : StartOfNightSystem
	{
		// Token: 0x06000324 RID: 804 RVA: 0x0000DEA4 File Offset: 0x0000C0A4
		protected override void Initialise()
		{
			base.Initialise();
			this.DespawnPreventers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CPreventGardenDespawn)
			});
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
		protected override void OnUpdate()
		{
			CleanUpGarden.<>c__DisplayClass2_0 CS$<>8__locals1 = default(CleanUpGarden.<>c__DisplayClass2_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.preventer_locations = this.DespawnPreventers.ToComponentDataArray<CPosition>(Allocator.TempJob);
			CS$<>8__locals1.preventer_radii = this.DespawnPreventers.ToComponentDataArray<CPreventGardenDespawn>(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.preventer_locations.Dispose();
			CS$<>8__locals1.preventer_radii.Dispose();
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000E00C File Offset: 0x0000C20C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CleanUpGarden.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000E05C File Offset: 0x0000C25C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGardenSpawn>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000E0CF File Offset: 0x0000C2CF
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000024D$BurstDirectCall()
		{
			CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.Initialize();
		}

		// Token: 0x04000215 RID: 533
		private EntityQuery DespawnPreventers;

		// Token: 0x04000216 RID: 534
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000217 RID: 535
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000EE RID: 238
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600032C RID: 812 RVA: 0x0000E0EC File Offset: 0x0000C2EC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CGardenSpawn spawn, in CPosition position)
			{
				for (int i = 0; i < this.preventer_locations.Length; i++)
				{
					CPosition cposition = this.preventer_locations[i];
					CPreventGardenDespawn cpreventGardenDespawn = this.preventer_radii[i];
					if ((cposition - position.Position).Chebyshev() <= (float)cpreventGardenDespawn.Radius)
					{
						return;
					}
				}
				this.ecb.DestroyEntity(e);
			}

			// Token: 0x0600032D RID: 813 RVA: 0x0000E153 File Offset: 0x0000C353
			public void ReadFromDisplayClass(ref CleanUpGarden.<>c__DisplayClass2_0 displayClass)
			{
				this.preventer_locations = displayClass.preventer_locations;
				this.preventer_radii = displayClass.preventer_radii;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600032E RID: 814 RVA: 0x0000E179 File Offset: 0x0000C379
			public void WriteToDisplayClass(ref CleanUpGarden.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.preventer_locations = this.preventer_locations;
				displayClass.preventer_radii = this.preventer_radii;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600032F RID: 815 RVA: 0x0000E1A0 File Offset: 0x0000C3A0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000330 RID: 816 RVA: 0x0000E1E4 File Offset: 0x0000C3E4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					CGardenSpawn cgardenSpawn = runtimes.runtime_spawn.For(i);
					this.OriginalLambdaBody(entity, in cgardenSpawn, runtimes.runtime_position.For(i));
				}
			}

			// Token: 0x06000331 RID: 817 RVA: 0x0000E25F File Offset: 0x0000C45F
			public void ScheduleTimeInitialize(CleanUpGarden componentSystem, ref CleanUpGarden.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000332 RID: 818 RVA: 0x0000E277 File Offset: 0x0000C477
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000333 RID: 819 RVA: 0x0000E280 File Offset: 0x0000C480
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400021B RID: 539
			public NativeArray<CPosition> preventer_locations;

			// Token: 0x0400021C RID: 540
			public NativeArray<CPreventGardenDespawn> preventer_radii;

			// Token: 0x0400021D RID: 541
			public EntityCommandBuffer ecb;

			// Token: 0x0400021E RID: 542
			private CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400021F RID: 543
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000220 RID: 544
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000221 RID: 545
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000EF RID: 239
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000334 RID: 820 RVA: 0x0000E2A1 File Offset: 0x0000C4A1
				public void ScheduleTimeInitialize(CleanUpGarden componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_spawn.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000335 RID: 821 RVA: 0x0000E2CC File Offset: 0x0000C4CC
				public CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_spawn = this.forParameter_spawn.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000222 RID: 546
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000223 RID: 547
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CGardenSpawn> forParameter_spawn;

				// Token: 0x04000224 RID: 548
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x020000F0 RID: 240
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000225 RID: 549
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000226 RID: 550
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CGardenSpawn>.Runtime runtime_spawn;

					// Token: 0x04000227 RID: 551
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;
				}
			}

			// Token: 0x020000F1 RID: 241
			// (Invoke) Token: 0x06000337 RID: 823
			public unsafe delegate void RunWithoutJobSystem_0000024D$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000F2 RID: 242
			internal static class RunWithoutJobSystem_0000024D$BurstDirectCall
			{
				// Token: 0x0600033A RID: 826 RVA: 0x0000E326 File Offset: 0x0000C526
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.Pointer == 0)
					{
						CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.DeferredCompilation, methodof(CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.Pointer;
				}

				// Token: 0x0600033B RID: 827 RVA: 0x0000E354 File Offset: 0x0000C554
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600033C RID: 828 RVA: 0x0000E36C File Offset: 0x0000C56C
				public unsafe static void Constructor()
				{
					CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600033D RID: 829 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x0600033E RID: 830 RVA: 0x0000E37D File Offset: 0x0000C57D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000024D$BurstDirectCall()
				{
					CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.Constructor();
				}

				// Token: 0x0600033F RID: 831 RVA: 0x0000E384 File Offset: 0x0000C584
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000024D$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CleanUpGarden.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000228 RID: 552
				private static IntPtr Pointer;

				// Token: 0x04000229 RID: 553
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
