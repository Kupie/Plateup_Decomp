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
	// Token: 0x0200048E RID: 1166
	public class MembersUpdateState : GameSystemBase
	{
		// Token: 0x06000CF7 RID: 3319 RVA: 0x000380E0 File Offset: 0x000362E0
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00038180 File Offset: 0x00036380
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MembersUpdateState.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x000381D0 File Offset: 0x000363D0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCustomerGroup>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00038243 File Offset: 0x00036443
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000A78$BurstDirectCall()
		{
			MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.Initialize();
		}

		// Token: 0x04000C83 RID: 3203
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000C84 RID: 3204
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200048F RID: 1167
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000CFD RID: 3325 RVA: 0x0003824C File Offset: 0x0003644C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private void OriginalLambdaBody(Entity e, in CCustomerGroup group, in DynamicBuffer<CGroupMember> members)
			{
				CCustomerState.State state = CCustomerState.State.Normal;
				if (this._ComponentDataFromEntity_CGroupPhaseQueue_0.HasComponent(e))
				{
					state = CCustomerState.State.Queue;
				}
				if (this._ComponentDataFromEntity_CGroupAtWaitingTable_1.HasComponent(e))
				{
					state = CCustomerState.State.AtTable;
				}
				if (this._ComponentDataFromEntity_CGroupPhaseFood_2.HasComponent(e))
				{
					state = CCustomerState.State.AtTable;
				}
				if (this._ComponentDataFromEntity_CGroupPhaseOrder_3.HasComponent(e))
				{
					state = CCustomerState.State.AtTable;
				}
				if (this._ComponentDataFromEntity_CGroupStartLeaving_4.HasComponent(e))
				{
					state = CCustomerState.State.Normal;
				}
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CGroupMember> dynamicBuffer = members;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					dynamicBuffer = members;
					this._ComponentDataFromEntity_CCustomerState_5[dynamicBuffer[num]] = state;
					num++;
				}
			}

			// Token: 0x06000CFE RID: 3326 RVA: 0x000382EC File Offset: 0x000364EC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000CFF RID: 3327 RVA: 0x00038330 File Offset: 0x00036530
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					CCustomerGroup ccustomerGroup = runtimes.runtime_group.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_members.For(i);
					this.OriginalLambdaBody(entity, in ccustomerGroup, in dynamicBuffer);
				}
			}

			// Token: 0x06000D00 RID: 3328 RVA: 0x000383B4 File Offset: 0x000365B4
			public void ScheduleTimeInitialize(MembersUpdateState componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this._ComponentDataFromEntity_CGroupPhaseQueue_0 = componentSystem.GetComponentDataFromEntity<CGroupPhaseQueue>(true);
				this._ComponentDataFromEntity_CGroupAtWaitingTable_1 = componentSystem.GetComponentDataFromEntity<CGroupAtWaitingTable>(true);
				this._ComponentDataFromEntity_CGroupPhaseFood_2 = componentSystem.GetComponentDataFromEntity<CGroupPhaseFood>(true);
				this._ComponentDataFromEntity_CGroupPhaseOrder_3 = componentSystem.GetComponentDataFromEntity<CGroupPhaseOrder>(true);
				this._ComponentDataFromEntity_CGroupStartLeaving_4 = componentSystem.GetComponentDataFromEntity<CGroupStartLeaving>(true);
				this._ComponentDataFromEntity_CCustomerState_5 = componentSystem.GetComponentDataFromEntity<CCustomerState>(false);
			}

			// Token: 0x06000D01 RID: 3329 RVA: 0x0003841E File Offset: 0x0003661E
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000D02 RID: 3330 RVA: 0x00038428 File Offset: 0x00036628
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C85 RID: 3205
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupPhaseQueue> _ComponentDataFromEntity_CGroupPhaseQueue_0;

			// Token: 0x04000C86 RID: 3206
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CGroupAtWaitingTable> _ComponentDataFromEntity_CGroupAtWaitingTable_1;

			// Token: 0x04000C87 RID: 3207
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupPhaseFood> _ComponentDataFromEntity_CGroupPhaseFood_2;

			// Token: 0x04000C88 RID: 3208
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupPhaseOrder> _ComponentDataFromEntity_CGroupPhaseOrder_3;

			// Token: 0x04000C89 RID: 3209
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupStartLeaving> _ComponentDataFromEntity_CGroupStartLeaving_4;

			// Token: 0x04000C8A RID: 3210
			[NoAlias]
			private ComponentDataFromEntity<CCustomerState> _ComponentDataFromEntity_CCustomerState_5;

			// Token: 0x04000C8B RID: 3211
			private MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C8C RID: 3212
			[NativeDisableUnsafePtrRestriction]
			private unsafe MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C8D RID: 3213
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000C8E RID: 3214
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000490 RID: 1168
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000D03 RID: 3331 RVA: 0x00038449 File Offset: 0x00036649
				public void ScheduleTimeInitialize(MembersUpdateState componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_members.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000D04 RID: 3332 RVA: 0x00038474 File Offset: 0x00036674
				public MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_members = this.forParameter_members.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C8F RID: 3215
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C90 RID: 3216
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CCustomerGroup> forParameter_group;

				// Token: 0x04000C91 RID: 3217
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_members;

				// Token: 0x02000491 RID: 1169
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000C92 RID: 3218
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C93 RID: 3219
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CCustomerGroup>.Runtime runtime_group;

					// Token: 0x04000C94 RID: 3220
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_members;
				}
			}

			// Token: 0x02000492 RID: 1170
			// (Invoke) Token: 0x06000D06 RID: 3334
			public unsafe delegate void RunWithoutJobSystem_00000A78$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000493 RID: 1171
			internal static class RunWithoutJobSystem_00000A78$BurstDirectCall
			{
				// Token: 0x06000D09 RID: 3337 RVA: 0x000384CE File Offset: 0x000366CE
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.Pointer == 0)
					{
						MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.DeferredCompilation, methodof(MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.Pointer;
				}

				// Token: 0x06000D0A RID: 3338 RVA: 0x000384FC File Offset: 0x000366FC
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000D0B RID: 3339 RVA: 0x00038514 File Offset: 0x00036714
				public unsafe static void Constructor()
				{
					MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000D0C RID: 3340 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000D0D RID: 3341 RVA: 0x00038525 File Offset: 0x00036725
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000A78$BurstDirectCall()
				{
					MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.Constructor();
				}

				// Token: 0x06000D0E RID: 3342 RVA: 0x0003852C File Offset: 0x0003672C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A78$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					MembersUpdateState.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000C95 RID: 3221
				private static IntPtr Pointer;

				// Token: 0x04000C96 RID: 3222
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
