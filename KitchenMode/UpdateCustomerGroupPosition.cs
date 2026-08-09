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
	// Token: 0x020004CB RID: 1227
	public class UpdateCustomerGroupPosition : GameSystemBase
	{
		// Token: 0x06000DD3 RID: 3539 RVA: 0x0003B5F0 File Offset: 0x000397F0
		protected override void OnUpdate()
		{
			UpdateCustomerGroupPosition.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdateCustomerGroupPosition.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0003B6C0 File Offset: 0x000398C0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateCustomerGroupPosition.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0003B710 File Offset: 0x00039910
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCustomerGroup>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0003B793 File Offset: 0x00039993
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000B1B$BurstDirectCall()
		{
			UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.Initialize();
		}

		// Token: 0x04000D30 RID: 3376
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000D31 RID: 3377
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020004CD RID: 1229
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000DDA RID: 3546 RVA: 0x0003B7B0 File Offset: 0x000399B0
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CPosition position, in DynamicBuffer<CGroupMember> group)
			{
				if (this._ComponentDataFromEntity_CAssignedTable_0.HasComponent(e) && this._ComponentDataFromEntity_CAtTable_1.HasComponent(e))
				{
					CPosition cposition = this._ComponentDataFromEntity_CPosition_2[this._ComponentDataFromEntity_CAssignedTable_0[e]];
					this.ecb.SetComponent<CPosition>(e, new CPosition(cposition.Position));
					return;
				}
				if (this._ComponentDataFromEntity_CAssignedStand_3.HasComponent(e))
				{
					CPosition cposition2 = this._ComponentDataFromEntity_CPosition_2[this._ComponentDataFromEntity_CAssignedStand_3[e]];
					this.ecb.SetComponent<CPosition>(e, new CPosition(cposition2.Position));
					return;
				}
				Vector3 vector = Vector3.zero;
				int num = 0;
				DynamicBuffer<CGroupMember> dynamicBuffer;
				for (;;)
				{
					int num2 = num;
					dynamicBuffer = group;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					Vector3 vector2 = vector;
					dynamicBuffer = group;
					vector = vector2 + this._ComponentDataFromEntity_CPosition_2[dynamicBuffer[num]];
					num++;
				}
				Vector3 vector3 = vector;
				dynamicBuffer = group;
				this.ecb.SetComponent<CPosition>(e, new CPosition(vector3 / (float)dynamicBuffer.Length));
			}

			// Token: 0x06000DDB RID: 3547 RVA: 0x0003B8CC File Offset: 0x00039ACC
			public void ReadFromDisplayClass(ref UpdateCustomerGroupPosition.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000DDC RID: 3548 RVA: 0x0003B8DA File Offset: 0x00039ADA
			public void WriteToDisplayClass(ref UpdateCustomerGroupPosition.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000DDD RID: 3549 RVA: 0x0003B8E8 File Offset: 0x00039AE8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000DDE RID: 3550 RVA: 0x0003B92C File Offset: 0x00039B2C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPosition ptr = ref runtimes.runtime_position.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, in ptr, in dynamicBuffer);
				}
			}

			// Token: 0x06000DDF RID: 3551 RVA: 0x0003B9A8 File Offset: 0x00039BA8
			public void ScheduleTimeInitialize(UpdateCustomerGroupPosition componentSystem, ref UpdateCustomerGroupPosition.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CAssignedTable_0 = componentSystem.GetComponentDataFromEntity<CAssignedTable>(true);
				this._ComponentDataFromEntity_CAtTable_1 = componentSystem.GetComponentDataFromEntity<CAtTable>(true);
				this._ComponentDataFromEntity_CPosition_2 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
				this._ComponentDataFromEntity_CAssignedStand_3 = componentSystem.GetComponentDataFromEntity<CAssignedStand>(true);
			}

			// Token: 0x06000DE0 RID: 3552 RVA: 0x0003B9FF File Offset: 0x00039BFF
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000DE1 RID: 3553 RVA: 0x0003BA08 File Offset: 0x00039C08
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000D34 RID: 3380
			public EntityCommandBuffer ecb;

			// Token: 0x04000D35 RID: 3381
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CAssignedTable> _ComponentDataFromEntity_CAssignedTable_0;

			// Token: 0x04000D36 RID: 3382
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CAtTable> _ComponentDataFromEntity_CAtTable_1;

			// Token: 0x04000D37 RID: 3383
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_2;

			// Token: 0x04000D38 RID: 3384
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CAssignedStand> _ComponentDataFromEntity_CAssignedStand_3;

			// Token: 0x04000D39 RID: 3385
			private UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000D3A RID: 3386
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000D3B RID: 3387
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000D3C RID: 3388
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020004CE RID: 1230
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000DE2 RID: 3554 RVA: 0x0003BA29 File Offset: 0x00039C29
				public void ScheduleTimeInitialize(UpdateCustomerGroupPosition componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000DE3 RID: 3555 RVA: 0x0003BA54 File Offset: 0x00039C54
				public UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000D3D RID: 3389
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000D3E RID: 3390
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x04000D3F RID: 3391
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x020004CF RID: 1231
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000D40 RID: 3392
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000D41 RID: 3393
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;

					// Token: 0x04000D42 RID: 3394
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;
				}
			}

			// Token: 0x020004D0 RID: 1232
			// (Invoke) Token: 0x06000DE5 RID: 3557
			public unsafe delegate void RunWithoutJobSystem_00000B1B$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020004D1 RID: 1233
			internal static class RunWithoutJobSystem_00000B1B$BurstDirectCall
			{
				// Token: 0x06000DE8 RID: 3560 RVA: 0x0003BAAE File Offset: 0x00039CAE
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.Pointer == 0)
					{
						UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.DeferredCompilation, methodof(UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.Pointer;
				}

				// Token: 0x06000DE9 RID: 3561 RVA: 0x0003BADC File Offset: 0x00039CDC
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000DEA RID: 3562 RVA: 0x0003BAF4 File Offset: 0x00039CF4
				public unsafe static void Constructor()
				{
					UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000DEB RID: 3563 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000DEC RID: 3564 RVA: 0x0003BB05 File Offset: 0x00039D05
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000B1B$BurstDirectCall()
				{
					UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.Constructor();
				}

				// Token: 0x06000DED RID: 3565 RVA: 0x0003BB0C File Offset: 0x00039D0C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B1B$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateCustomerGroupPosition.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000D43 RID: 3395
				private static IntPtr Pointer;

				// Token: 0x04000D44 RID: 3396
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
