using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200019E RID: 414
	[UpdateInGroup(typeof(EndOfDayProgressionGroup), OrderFirst = true)]
	public class HandleUnlockChoice : RestaurantSystem
	{
		// Token: 0x06000552 RID: 1362 RVA: 0x00019D6C File Offset: 0x00017F6C
		protected override void OnUpdate()
		{
			HandleUnlockChoice.<>c__DisplayClass0_0 CS$<>8__locals1 = default(HandleUnlockChoice.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			this.CleanUpOrphanedSelectors(CS$<>8__locals1.ecb);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00019E58 File Offset: 0x00018058
		private void CleanUpOrphanedSelectors(EntityCommandBuffer ecb)
		{
			HandleUnlockChoice.<>c__DisplayClass1_0 CS$<>8__locals1 = default(HandleUnlockChoice.<>c__DisplayClass1_0);
			CS$<>8__locals1.ecb = ecb;
			CS$<>8__locals1.performed_actions = false;
			ForEachLambdaJobDescription entities = base.Entities;
			HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0 <>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob = default(HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0);
			<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>CleanUpOrphanedSelectors_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>CleanUpOrphanedSelectors_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0>(ref <>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>CleanUpOrphanedSelectors_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.performed_actions)
			{
				Debug.LogError("Had to clean up orphaned selection entities");
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00019F38 File Offset: 0x00018138
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = HandleUnlockChoice.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>CleanUpOrphanedSelectors_LambdaJob0_entityQuery = HandleUnlockChoice.<>GetEntityQuery_ForCleanUpOrphanedSelectors_LambdaJob0_From(this);
			HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem);
			HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>CleanUpOrphanedSelectors_LambdaJob0_profilerMarker = new ProfilerMarker("CleanUpOrphanedSelectors_LambdaJob0");
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00019FB4 File Offset: 0x000181B4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPopup>(),
				ComponentType.ReadOnly<CUnlockSelectPopupOption>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001A028 File Offset: 0x00018228
		public static EntityQuery <>GetEntityQuery_ForCleanUpOrphanedSelectors_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CUnlockSelectPopupOption>() };
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CPopup>(),
				ComponentType.ReadWrite<CUnlockSelectPopupResult>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001A0BE File Offset: 0x000182BE
		public static void Initialize$<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0_RunWithoutJobSystem_00000457$BurstDirectCall()
		{
			HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.Initialize();
		}

		// Token: 0x0400040A RID: 1034
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400040B RID: 1035
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0400040C RID: 1036
		private EntityQuery <>CleanUpOrphanedSelectors_LambdaJob0_entityQuery;

		// Token: 0x0400040D RID: 1037
		private ProfilerMarker <>CleanUpOrphanedSelectors_LambdaJob0_profilerMarker;

		// Token: 0x020001A1 RID: 417
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600055D RID: 1373 RVA: 0x0001A0DC File Offset: 0x000182DC
			internal void OriginalLambdaBody(Entity e, ref CPopup popup, in DynamicBuffer<CUnlockSelectPopupOption> unlocks)
			{
				if (popup.Dismiss)
				{
					return;
				}
				CUnlockSelectPopupResult cunlockSelectPopupResult;
				DynamicBuffer<CUnlockSelectPopupOption> dynamicBuffer;
				if (this.<>4__this.Require<CUnlockSelectPopupResult>(e, out cunlockSelectPopupResult))
				{
					Entity selection = cunlockSelectPopupResult.Selection;
					if (!this._ComponentDataFromEntity_Selected_0.HasComponent(selection))
					{
						this.ecb.AddComponent<CProgressionOption.Selected>(selection);
					}
					dynamicBuffer = unlocks;
					using (NativeArray<CUnlockSelectPopupOption>.Enumerator enumerator = dynamicBuffer.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							CUnlockSelectPopupOption cunlockSelectPopupOption = enumerator.Current;
							if (cunlockSelectPopupOption.Entity != selection && cunlockSelectPopupOption.Entity != default(Entity))
							{
								this.ecb.DestroyEntity(cunlockSelectPopupOption.Entity);
							}
						}
						goto IL_0192;
					}
				}
				CUnlockSelectAction cunlockSelectAction;
				if (!this.<>4__this.Require<CUnlockSelectAction>(e, out cunlockSelectAction))
				{
					return;
				}
				dynamicBuffer = unlocks;
				foreach (CUnlockSelectPopupOption cunlockSelectPopupOption2 in dynamicBuffer)
				{
					if (cunlockSelectPopupOption2.Entity != default(Entity))
					{
						this.ecb.DestroyEntity(cunlockSelectPopupOption2.Entity);
					}
				}
				if (cunlockSelectAction.RequestReroll)
				{
					this.ecb.AddComponent<FindBonusUnlocks.CRequestReroll>(this.ecb.CreateEntity());
				}
				this.ecb.AddComponent<CReportUsedCardAction>(this.ecb.CreateEntity(), new CReportUsedCardAction
				{
					Day = this.<>4__this.GetOrDefault<SDay>().Day,
					UsedReroll = cunlockSelectAction.RequestReroll,
					UsedSkip = cunlockSelectAction.RequestSkip
				});
				IL_0192:
				this.ecb.AddComponent<CRequireStartDayWarningRecalculation>(this.ecb.CreateEntity());
				popup.Dismiss = true;
			}

			// Token: 0x0600055E RID: 1374 RVA: 0x0001A2B4 File Offset: 0x000184B4
			public void ReadFromDisplayClass(ref HandleUnlockChoice.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600055F RID: 1375 RVA: 0x0001A2CE File Offset: 0x000184CE
			public void WriteToDisplayClass(ref HandleUnlockChoice.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000560 RID: 1376 RVA: 0x0001A2E8 File Offset: 0x000184E8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000561 RID: 1377 RVA: 0x0001A32C File Offset: 0x0001852C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPopup ptr = ref runtimes.runtime_popup.For(i);
					DynamicBuffer<CUnlockSelectPopupOption> dynamicBuffer = runtimes.runtime_unlocks.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in dynamicBuffer);
				}
			}

			// Token: 0x06000562 RID: 1378 RVA: 0x0001A3A7 File Offset: 0x000185A7
			public void ScheduleTimeInitialize(HandleUnlockChoice componentSystem, ref HandleUnlockChoice.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_Selected_0 = componentSystem.GetComponentDataFromEntity<CProgressionOption.Selected>(true);
			}

			// Token: 0x06000563 RID: 1379 RVA: 0x0001A3CC File Offset: 0x000185CC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000412 RID: 1042
			public HandleUnlockChoice <>4__this;

			// Token: 0x04000413 RID: 1043
			public EntityCommandBuffer ecb;

			// Token: 0x04000414 RID: 1044
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CProgressionOption.Selected> _ComponentDataFromEntity_Selected_0;

			// Token: 0x04000415 RID: 1045
			private HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000416 RID: 1046
			[NativeDisableUnsafePtrRestriction]
			private unsafe HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000417 RID: 1047
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020001A2 RID: 418
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000564 RID: 1380 RVA: 0x0001A3ED File Offset: 0x000185ED
				public void ScheduleTimeInitialize(HandleUnlockChoice componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_popup.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_unlocks.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000565 RID: 1381 RVA: 0x0001A418 File Offset: 0x00018618
				public HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HandleUnlockChoice.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_popup = this.forParameter_popup.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_unlocks = this.forParameter_unlocks.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000418 RID: 1048
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000419 RID: 1049
				private LambdaParameterValueProvider_IComponentData<CPopup> forParameter_popup;

				// Token: 0x0400041A RID: 1050
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CUnlockSelectPopupOption> forParameter_unlocks;

				// Token: 0x020001A3 RID: 419
				public struct Runtimes
				{
					// Token: 0x0400041B RID: 1051
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400041C RID: 1052
					public LambdaParameterValueProvider_IComponentData<CPopup>.Runtime runtime_popup;

					// Token: 0x0400041D RID: 1053
					public LambdaParameterValueProvider_DynamicBuffer<CUnlockSelectPopupOption>.Runtime runtime_unlocks;
				}
			}
		}

		// Token: 0x020001A4 RID: 420
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000566 RID: 1382 RVA: 0x0001A472 File Offset: 0x00018672
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CUnlockSelectPopupOption> unlocks)
			{
				this.performed_actions = true;
				this.ecb.DestroyEntity(e);
			}

			// Token: 0x06000567 RID: 1383 RVA: 0x0001A487 File Offset: 0x00018687
			public void ReadFromDisplayClass(ref HandleUnlockChoice.<>c__DisplayClass1_0 displayClass)
			{
				this.performed_actions = displayClass.performed_actions;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000568 RID: 1384 RVA: 0x0001A4A1 File Offset: 0x000186A1
			public void WriteToDisplayClass(ref HandleUnlockChoice.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.performed_actions = this.performed_actions;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000569 RID: 1385 RVA: 0x0001A4BC File Offset: 0x000186BC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600056A RID: 1386 RVA: 0x0001A500 File Offset: 0x00018700
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CUnlockSelectPopupOption> dynamicBuffer = runtimes.runtime_unlocks.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer);
				}
			}

			// Token: 0x0600056B RID: 1387 RVA: 0x0001A56C File Offset: 0x0001876C
			public void ScheduleTimeInitialize(HandleUnlockChoice componentSystem, ref HandleUnlockChoice.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600056C RID: 1388 RVA: 0x0001A584 File Offset: 0x00018784
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600056D RID: 1389 RVA: 0x0001A590 File Offset: 0x00018790
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400041E RID: 1054
			public bool performed_actions;

			// Token: 0x0400041F RID: 1055
			public EntityCommandBuffer ecb;

			// Token: 0x04000420 RID: 1056
			private HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000421 RID: 1057
			[NativeDisableUnsafePtrRestriction]
			private unsafe HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000422 RID: 1058
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000423 RID: 1059
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001A5 RID: 421
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600056E RID: 1390 RVA: 0x0001A5B1 File Offset: 0x000187B1
				public void ScheduleTimeInitialize(HandleUnlockChoice componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_unlocks.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600056F RID: 1391 RVA: 0x0001A5D0 File Offset: 0x000187D0
				public HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_unlocks = this.forParameter_unlocks.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000424 RID: 1060
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000425 RID: 1061
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CUnlockSelectPopupOption> forParameter_unlocks;

				// Token: 0x020001A6 RID: 422
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000426 RID: 1062
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000427 RID: 1063
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CUnlockSelectPopupOption>.Runtime runtime_unlocks;
				}
			}

			// Token: 0x020001A7 RID: 423
			// (Invoke) Token: 0x06000571 RID: 1393
			public unsafe delegate void RunWithoutJobSystem_00000457$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001A8 RID: 424
			internal static class RunWithoutJobSystem_00000457$BurstDirectCall
			{
				// Token: 0x06000574 RID: 1396 RVA: 0x0001A615 File Offset: 0x00018815
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.Pointer == 0)
					{
						HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.DeferredCompilation, methodof(HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.Pointer;
				}

				// Token: 0x06000575 RID: 1397 RVA: 0x0001A644 File Offset: 0x00018844
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000576 RID: 1398 RVA: 0x0001A65C File Offset: 0x0001885C
				public unsafe static void Constructor()
				{
					HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000577 RID: 1399 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000578 RID: 1400 RVA: 0x0001A66D File Offset: 0x0001886D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000457$BurstDirectCall()
				{
					HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.Constructor();
				}

				// Token: 0x06000579 RID: 1401 RVA: 0x0001A674 File Offset: 0x00018874
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem_00000457$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					HandleUnlockChoice.<>c__DisplayClass_CleanUpOrphanedSelectors_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000428 RID: 1064
				private static IntPtr Pointer;

				// Token: 0x04000429 RID: 1065
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
