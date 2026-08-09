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
	// Token: 0x02000637 RID: 1591
	public class RemoveSplitAsSelf : GameSystemBase
	{
		// Token: 0x06001235 RID: 4661 RVA: 0x0004ED10 File Offset: 0x0004CF10
		protected override void OnUpdate()
		{
			RemoveSplitAsSelf.<>c__DisplayClass0_0 CS$<>8__locals1 = default(RemoveSplitAsSelf.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x0004EDDC File Offset: 0x0004CFDC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RemoveSplitAsSelf.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x0004EE2C File Offset: 0x0004D02C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CSplittableItem>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x0004EE9F File Offset: 0x0004D09F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000EA5$BurstDirectCall()
		{
			RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.Initialize();
		}

		// Token: 0x040011F5 RID: 4597
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040011F6 RID: 4598
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000639 RID: 1593
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600123C RID: 4668 RVA: 0x0004EEBC File Offset: 0x0004D0BC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CSplittableItem split, in CHeldBy holder)
			{
				if (!split.SplitAsSelf)
				{
					return;
				}
				if (!this._ComponentDataFromEntity_CPlayer_0.HasComponent(holder) && !this._ComponentDataFromEntity_CAutomatedInteractor_1.HasComponent(holder))
				{
					return;
				}
				this.ecb.RemoveComponent<CSplittableItem>(e);
			}

			// Token: 0x0600123D RID: 4669 RVA: 0x0004EF11 File Offset: 0x0004D111
			public void ReadFromDisplayClass(ref RemoveSplitAsSelf.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600123E RID: 4670 RVA: 0x0004EF1F File Offset: 0x0004D11F
			public void WriteToDisplayClass(ref RemoveSplitAsSelf.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600123F RID: 4671 RVA: 0x0004EF30 File Offset: 0x0004D130
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06001240 RID: 4672 RVA: 0x0004EF74 File Offset: 0x0004D174
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_split.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x06001241 RID: 4673 RVA: 0x0004EFE7 File Offset: 0x0004D1E7
			public void ScheduleTimeInitialize(RemoveSplitAsSelf componentSystem, ref RemoveSplitAsSelf.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
				this._ComponentDataFromEntity_CAutomatedInteractor_1 = componentSystem.GetComponentDataFromEntity<CAutomatedInteractor>(true);
			}

			// Token: 0x06001242 RID: 4674 RVA: 0x0004F019 File Offset: 0x0004D219
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06001243 RID: 4675 RVA: 0x0004F024 File Offset: 0x0004D224
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040011F9 RID: 4601
			public EntityCommandBuffer ecb;

			// Token: 0x040011FA RID: 4602
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x040011FB RID: 4603
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CAutomatedInteractor> _ComponentDataFromEntity_CAutomatedInteractor_1;

			// Token: 0x040011FC RID: 4604
			private RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040011FD RID: 4605
			[NativeDisableUnsafePtrRestriction]
			private unsafe RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040011FE RID: 4606
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040011FF RID: 4607
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200063A RID: 1594
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001244 RID: 4676 RVA: 0x0004F045 File Offset: 0x0004D245
				public void ScheduleTimeInitialize(RemoveSplitAsSelf componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_split.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06001245 RID: 4677 RVA: 0x0004F070 File Offset: 0x0004D270
				public RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_split = this.forParameter_split.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001200 RID: 4608
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001201 RID: 4609
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CSplittableItem> forParameter_split;

				// Token: 0x04001202 RID: 4610
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

				// Token: 0x0200063B RID: 1595
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04001203 RID: 4611
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04001204 RID: 4612
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CSplittableItem>.Runtime runtime_split;

					// Token: 0x04001205 RID: 4613
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_holder;
				}
			}

			// Token: 0x0200063C RID: 1596
			// (Invoke) Token: 0x06001247 RID: 4679
			public unsafe delegate void RunWithoutJobSystem_00000EA5$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200063D RID: 1597
			internal static class RunWithoutJobSystem_00000EA5$BurstDirectCall
			{
				// Token: 0x0600124A RID: 4682 RVA: 0x0004F0CA File Offset: 0x0004D2CA
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.Pointer == 0)
					{
						RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.DeferredCompilation, methodof(RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.Pointer;
				}

				// Token: 0x0600124B RID: 4683 RVA: 0x0004F0F8 File Offset: 0x0004D2F8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600124C RID: 4684 RVA: 0x0004F110 File Offset: 0x0004D310
				public unsafe static void Constructor()
				{
					RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600124D RID: 4685 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600124E RID: 4686 RVA: 0x0004F121 File Offset: 0x0004D321
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000EA5$BurstDirectCall()
				{
					RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.Constructor();
				}

				// Token: 0x0600124F RID: 4687 RVA: 0x0004F128 File Offset: 0x0004D328
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000EA5$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RemoveSplitAsSelf.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04001206 RID: 4614
				private static IntPtr Pointer;

				// Token: 0x04001207 RID: 4615
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
