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
	// Token: 0x02000225 RID: 549
	public class RerollShopAfterDuration : GameSystemBase
	{
		// Token: 0x06000698 RID: 1688 RVA: 0x00020FA1 File Offset: 0x0001F1A1
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CRerollShopAfterDuration) }));
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00020FD4 File Offset: 0x0001F1D4
		protected override void OnUpdate()
		{
			RerollShopAfterDuration.<>c__DisplayClass1_0 CS$<>8__locals1 = default(RerollShopAfterDuration.<>c__DisplayClass1_0);
			CS$<>8__locals1.reroll = false;
			CS$<>8__locals1.money = base.GetOrDefault<SMoney>().Amount;
			CS$<>8__locals1.cost = base.GetOrDefault<SRerollCost>().Cost;
			ForEachLambdaJobDescription entities = base.Entities;
			RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.reroll)
			{
				base.Set<SMoney>(new SMoney
				{
					Amount = CS$<>8__locals1.money
				});
				base.Set<SRerollCost>(new SRerollCost
				{
					Cost = CS$<>8__locals1.cost
				});
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(CShopRerollRequest) });
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00021158 File Offset: 0x0001F358
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RerollShopAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x000211A8 File Offset: 0x0001F3A8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CRerollShopAfterDuration>(),
				ComponentType.ReadWrite<CTakesDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0002121B File Offset: 0x0001F41B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000056D$BurstDirectCall()
		{
			RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.Initialize();
		}

		// Token: 0x04000537 RID: 1335
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000538 RID: 1336
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000227 RID: 551
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006A0 RID: 1696 RVA: 0x00021238 File Offset: 0x0001F438
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CRerollShopAfterDuration change, ref CTakesDuration duration)
			{
				if (!duration.Active)
				{
					return;
				}
				if (this.money < this.cost)
				{
					return;
				}
				if (duration.Remaining <= 0f)
				{
					this.money -= this.cost;
					this.cost = DifficultyHelpers.IncreasedRerollCost(this.cost);
					this.reroll = true;
				}
			}

			// Token: 0x060006A1 RID: 1697 RVA: 0x00021295 File Offset: 0x0001F495
			public void ReadFromDisplayClass(ref RerollShopAfterDuration.<>c__DisplayClass1_0 displayClass)
			{
				this.money = displayClass.money;
				this.cost = displayClass.cost;
				this.reroll = displayClass.reroll;
			}

			// Token: 0x060006A2 RID: 1698 RVA: 0x000212BB File Offset: 0x0001F4BB
			public void WriteToDisplayClass(ref RerollShopAfterDuration.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.money = this.money;
				displayClass.cost = this.cost;
				displayClass.reroll = this.reroll;
			}

			// Token: 0x060006A3 RID: 1699 RVA: 0x000212E4 File Offset: 0x0001F4E4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006A4 RID: 1700 RVA: 0x00021328 File Offset: 0x0001F528
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					CRerollShopAfterDuration crerollShopAfterDuration = runtimes.runtime_change.For(i);
					this.OriginalLambdaBody(entity, ref crerollShopAfterDuration, runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x060006A5 RID: 1701 RVA: 0x000213A3 File Offset: 0x0001F5A3
			public void ScheduleTimeInitialize(RerollShopAfterDuration componentSystem, ref RerollShopAfterDuration.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006A6 RID: 1702 RVA: 0x000213BB File Offset: 0x0001F5BB
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060006A7 RID: 1703 RVA: 0x000213C4 File Offset: 0x0001F5C4
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400053C RID: 1340
			public int money;

			// Token: 0x0400053D RID: 1341
			public int cost;

			// Token: 0x0400053E RID: 1342
			public bool reroll;

			// Token: 0x0400053F RID: 1343
			private RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000540 RID: 1344
			[NativeDisableUnsafePtrRestriction]
			private unsafe RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000541 RID: 1345
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000542 RID: 1346
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000228 RID: 552
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006A8 RID: 1704 RVA: 0x000213E5 File Offset: 0x0001F5E5
				public void ScheduleTimeInitialize(RerollShopAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_change.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060006A9 RID: 1705 RVA: 0x00021410 File Offset: 0x0001F610
				public RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000543 RID: 1347
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000544 RID: 1348
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CRerollShopAfterDuration> forParameter_change;

				// Token: 0x04000545 RID: 1349
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x02000229 RID: 553
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000546 RID: 1350
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000547 RID: 1351
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CRerollShopAfterDuration>.Runtime runtime_change;

					// Token: 0x04000548 RID: 1352
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}

			// Token: 0x0200022A RID: 554
			// (Invoke) Token: 0x060006AB RID: 1707
			public unsafe delegate void RunWithoutJobSystem_0000056D$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200022B RID: 555
			internal static class RunWithoutJobSystem_0000056D$BurstDirectCall
			{
				// Token: 0x060006AE RID: 1710 RVA: 0x0002146A File Offset: 0x0001F66A
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.Pointer == 0)
					{
						RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.DeferredCompilation, methodof(RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.Pointer;
				}

				// Token: 0x060006AF RID: 1711 RVA: 0x00021498 File Offset: 0x0001F698
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060006B0 RID: 1712 RVA: 0x000214B0 File Offset: 0x0001F6B0
				public unsafe static void Constructor()
				{
					RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060006B1 RID: 1713 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060006B2 RID: 1714 RVA: 0x000214C1 File Offset: 0x0001F6C1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000056D$BurstDirectCall()
				{
					RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.Constructor();
				}

				// Token: 0x060006B3 RID: 1715 RVA: 0x000214C8 File Offset: 0x0001F6C8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000056D$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RerollShopAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000549 RID: 1353
				private static IntPtr Pointer;

				// Token: 0x0400054A RID: 1354
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
