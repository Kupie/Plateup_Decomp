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
	// Token: 0x0200011D RID: 285
	public class DestroyAfterDuration : GameSystemBase
	{
		// Token: 0x06000269 RID: 617 RVA: 0x0000D4B8 File Offset: 0x0000B6B8
		protected override void OnUpdate()
		{
			DestroyAfterDuration.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DestroyAfterDuration.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000D598 File Offset: 0x0000B798
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000D5E8 File Offset: 0x0000B7E8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CDestroyAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000D65B File Offset: 0x0000B85B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000022D$BurstDirectCall()
		{
			DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.Initialize();
		}

		// Token: 0x04000273 RID: 627
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000274 RID: 628
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200011F RID: 287
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000270 RID: 624 RVA: 0x0000D662 File Offset: 0x0000B862
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CTakesDuration duration, in CDestroyAfterDuration change)
			{
				if (!duration.Active)
				{
					return;
				}
				if (duration.Remaining <= 0f)
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x06000271 RID: 625 RVA: 0x0000D686 File Offset: 0x0000B886
			public void ReadFromDisplayClass(ref DestroyAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000272 RID: 626 RVA: 0x0000D694 File Offset: 0x0000B894
			public void WriteToDisplayClass(ref DestroyAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000273 RID: 627 RVA: 0x0000D6A4 File Offset: 0x0000B8A4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000274 RID: 628 RVA: 0x0000D6E8 File Offset: 0x0000B8E8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CTakesDuration ptr = ref runtimes.runtime_duration.For(i);
					CDestroyAfterDuration cdestroyAfterDuration = runtimes.runtime_change.For(i);
					this.OriginalLambdaBody(entity, in ptr, in cdestroyAfterDuration);
				}
			}

			// Token: 0x06000275 RID: 629 RVA: 0x0000D763 File Offset: 0x0000B963
			public void ScheduleTimeInitialize(DestroyAfterDuration componentSystem, ref DestroyAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000276 RID: 630 RVA: 0x0000D77B File Offset: 0x0000B97B
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000277 RID: 631 RVA: 0x0000D784 File Offset: 0x0000B984
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000276 RID: 630
			public EntityCommandBuffer ecb;

			// Token: 0x04000277 RID: 631
			private DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000278 RID: 632
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000279 RID: 633
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400027A RID: 634
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000120 RID: 288
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000278 RID: 632 RVA: 0x0000D7A5 File Offset: 0x0000B9A5
				public void ScheduleTimeInitialize(DestroyAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_change.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000279 RID: 633 RVA: 0x0000D7D0 File Offset: 0x0000B9D0
				public DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400027B RID: 635
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400027C RID: 636
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0400027D RID: 637
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CDestroyAfterDuration> forParameter_change;

				// Token: 0x02000121 RID: 289
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400027E RID: 638
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400027F RID: 639
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000280 RID: 640
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CDestroyAfterDuration>.Runtime runtime_change;
				}
			}

			// Token: 0x02000122 RID: 290
			// (Invoke) Token: 0x0600027B RID: 635
			public unsafe delegate void RunWithoutJobSystem_0000022D$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000123 RID: 291
			internal static class RunWithoutJobSystem_0000022D$BurstDirectCall
			{
				// Token: 0x0600027E RID: 638 RVA: 0x0000D82A File Offset: 0x0000BA2A
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.Pointer == 0)
					{
						DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.DeferredCompilation, methodof(DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.Pointer;
				}

				// Token: 0x0600027F RID: 639 RVA: 0x0000D858 File Offset: 0x0000BA58
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000280 RID: 640 RVA: 0x0000D870 File Offset: 0x0000BA70
				public unsafe static void Constructor()
				{
					DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000281 RID: 641 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000282 RID: 642 RVA: 0x0000D881 File Offset: 0x0000BA81
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000022D$BurstDirectCall()
				{
					DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.Constructor();
				}

				// Token: 0x06000283 RID: 643 RVA: 0x0000D888 File Offset: 0x0000BA88
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000022D$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DestroyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000281 RID: 641
				private static IntPtr Pointer;

				// Token: 0x04000282 RID: 642
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
