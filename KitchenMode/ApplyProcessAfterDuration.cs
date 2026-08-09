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
	// Token: 0x02000104 RID: 260
	[UpdateAfter(typeof(ApplyItemProcesses))]
	public class ApplyProcessAfterDuration : GameSystemBase
	{
		// Token: 0x06000216 RID: 534 RVA: 0x0000C1F0 File Offset: 0x0000A3F0
		protected override void OnUpdate()
		{
			ApplyProcessAfterDuration.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ApplyProcessAfterDuration.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				CS$<>8__locals1.ecb.Playback(base.EntityManager);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ecb).Dispose();
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000C2F8 File Offset: 0x0000A4F8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ApplyProcessAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000C348 File Offset: 0x0000A548
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<CApplyProcessAfterDuration>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000C3EE File Offset: 0x0000A5EE
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000001F2$BurstDirectCall()
		{
			ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.Initialize();
		}

		// Token: 0x04000227 RID: 551
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000228 RID: 552
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000106 RID: 262
		[NoAlias]
		[DOTSCompilerGenerated]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600021D RID: 541 RVA: 0x0000C40C File Offset: 0x0000A60C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CTakesDuration duration, in CItemHolder item, in CApplyProcessAfterDuration change)
			{
				if (!duration.Active)
				{
					return;
				}
				if (this._ComponentDataFromEntity_CItemUndergoingProcess_0.HasComponent(item.HeldItem))
				{
					CItemUndergoingProcess citemUndergoingProcess = this._ComponentDataFromEntity_CItemUndergoingProcess_0[item.HeldItem];
					if (citemUndergoingProcess.Appliance == e)
					{
						citemUndergoingProcess.Progress = 1f - duration.Remaining / duration.Total;
						this.ecb.SetComponent<CItemUndergoingProcess>(item.HeldItem, citemUndergoingProcess);
					}
				}
			}

			// Token: 0x0600021E RID: 542 RVA: 0x0000C483 File Offset: 0x0000A683
			public void ReadFromDisplayClass(ref ApplyProcessAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600021F RID: 543 RVA: 0x0000C491 File Offset: 0x0000A691
			public void WriteToDisplayClass(ref ApplyProcessAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000220 RID: 544 RVA: 0x0000C4A0 File Offset: 0x0000A6A0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000221 RID: 545 RVA: 0x0000C4E4 File Offset: 0x0000A6E4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_item.For(i), runtimes.runtime_change.For(i));
				}
			}

			// Token: 0x06000222 RID: 546 RVA: 0x0000C566 File Offset: 0x0000A766
			public void ScheduleTimeInitialize(ApplyProcessAfterDuration componentSystem, ref ApplyProcessAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CItemUndergoingProcess_0 = componentSystem.GetComponentDataFromEntity<CItemUndergoingProcess>(true);
			}

			// Token: 0x06000223 RID: 547 RVA: 0x0000C58B File Offset: 0x0000A78B
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000224 RID: 548 RVA: 0x0000C594 File Offset: 0x0000A794
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400022B RID: 555
			public EntityCommandBuffer ecb;

			// Token: 0x0400022C RID: 556
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CItemUndergoingProcess> _ComponentDataFromEntity_CItemUndergoingProcess_0;

			// Token: 0x0400022D RID: 557
			private ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400022E RID: 558
			[NativeDisableUnsafePtrRestriction]
			private unsafe ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400022F RID: 559
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000230 RID: 560
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000107 RID: 263
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000225 RID: 549 RVA: 0x0000C5B5 File Offset: 0x0000A7B5
				public void ScheduleTimeInitialize(ApplyProcessAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_change.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000226 RID: 550 RVA: 0x0000C5EC File Offset: 0x0000A7EC
				public ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000231 RID: 561
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000232 RID: 562
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000233 RID: 563
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_item;

				// Token: 0x04000234 RID: 564
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplyProcessAfterDuration> forParameter_change;

				// Token: 0x02000108 RID: 264
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000235 RID: 565
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000236 RID: 566
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000237 RID: 567
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_item;

					// Token: 0x04000238 RID: 568
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplyProcessAfterDuration>.Runtime runtime_change;
				}
			}

			// Token: 0x02000109 RID: 265
			// (Invoke) Token: 0x06000228 RID: 552
			public unsafe delegate void RunWithoutJobSystem_000001F2$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200010A RID: 266
			internal static class RunWithoutJobSystem_000001F2$BurstDirectCall
			{
				// Token: 0x0600022B RID: 555 RVA: 0x0000C65B File Offset: 0x0000A85B
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.Pointer == 0)
					{
						ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.DeferredCompilation, methodof(ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.Pointer;
				}

				// Token: 0x0600022C RID: 556 RVA: 0x0000C688 File Offset: 0x0000A888
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600022D RID: 557 RVA: 0x0000C6A0 File Offset: 0x0000A8A0
				public unsafe static void Constructor()
				{
					ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600022E RID: 558 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600022F RID: 559 RVA: 0x0000C6B1 File Offset: 0x0000A8B1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000001F2$BurstDirectCall()
				{
					ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.Constructor();
				}

				// Token: 0x06000230 RID: 560 RVA: 0x0000C6B8 File Offset: 0x0000A8B8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001F2$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ApplyProcessAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000239 RID: 569
				private static IntPtr Pointer;

				// Token: 0x0400023A RID: 570
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
