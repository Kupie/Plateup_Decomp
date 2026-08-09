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
	// Token: 0x020004B0 RID: 1200
	public class UpdateTableDirtyStatus : GameSystemBase
	{
		// Token: 0x06000D75 RID: 3445 RVA: 0x0003A2C0 File Offset: 0x000384C0
		protected override void Initialise()
		{
			base.Initialise();
			this.OccupiedReadyTables = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CTableReadyForCustomers),
				typeof(COccupiedByGroup)
			});
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0003A314 File Offset: 0x00038514
		protected override void OnUpdate()
		{
			UpdateTableDirtyStatus.<>c__DisplayClass2_0 CS$<>8__locals1 = default(UpdateTableDirtyStatus.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			base.EntityManager.RemoveComponent<CTableReadyForCustomers>(this.OccupiedReadyTables);
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0003A400 File Offset: 0x00038600
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateTableDirtyStatus.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0003A450 File Offset: 0x00038650
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CTableSetParts>(),
				ComponentType.ReadOnly<CTableSetModifier>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<COccupiedByGroup>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0003A4E6 File Offset: 0x000386E6
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000AD6$BurstDirectCall()
		{
			UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.Initialize();
		}

		// Token: 0x04000CE5 RID: 3301
		private EntityQuery OccupiedReadyTables;

		// Token: 0x04000CE6 RID: 3302
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000CE7 RID: 3303
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020004B2 RID: 1202
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000D7D RID: 3453 RVA: 0x0003A504 File Offset: 0x00038704
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CTableSetParts> parts, in CTableSetModifier mods)
			{
				bool flag = this._ComponentDataFromEntity_CTableReadyForCustomers_0.HasComponent(e);
				bool flag2 = this._ComponentDataFromEntity_CTableSpawnDirt_1.HasComponent(e);
				if (!flag2)
				{
					int num = 0;
					for (;;)
					{
						int num2 = num;
						DynamicBuffer<CTableSetParts> dynamicBuffer = parts;
						if (num2 >= dynamicBuffer.Length)
						{
							break;
						}
						dynamicBuffer = parts;
						if (this._ComponentDataFromEntity_CPreventUse_2.HasComponent(dynamicBuffer[num]))
						{
							flag2 = true;
						}
						dynamicBuffer = parts;
						if (this._ComponentDataFromEntity_CItemHolder_3[dynamicBuffer[num]].HeldItem != default(Entity))
						{
							flag2 = true;
						}
						if (flag2)
						{
							break;
						}
						dynamicBuffer = parts;
						if (this._ComponentDataFromEntity_CItemStorage_4.HasComponent(dynamicBuffer[num]))
						{
							dynamicBuffer = parts;
							DynamicBuffer<CItemStored> dynamicBuffer2 = this._BufferFromEntity_CItemStored_5[dynamicBuffer[num]];
							for (int i = 0; i < dynamicBuffer2.Length; i++)
							{
								if (dynamicBuffer2[i].StoredItem != default(Entity))
								{
									flag2 = true;
								}
							}
						}
						if (flag2)
						{
							break;
						}
						num++;
					}
				}
				flag2 &= !mods.OrderingModifiers.SeatWithoutClear;
				if (flag)
				{
					if (flag2)
					{
						this.ecb.RemoveComponent<CTableReadyForCustomers>(e);
						return;
					}
				}
				else if (!flag2)
				{
					this.ecb.AddComponent<CTableReadyForCustomers>(e);
				}
			}

			// Token: 0x06000D7E RID: 3454 RVA: 0x0003A665 File Offset: 0x00038865
			public void ReadFromDisplayClass(ref UpdateTableDirtyStatus.<>c__DisplayClass2_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000D7F RID: 3455 RVA: 0x0003A673 File Offset: 0x00038873
			public void WriteToDisplayClass(ref UpdateTableDirtyStatus.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000D80 RID: 3456 RVA: 0x0003A684 File Offset: 0x00038884
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000D81 RID: 3457 RVA: 0x0003A6C8 File Offset: 0x000388C8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CTableSetParts> dynamicBuffer = runtimes.runtime_parts.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, runtimes.runtime_mods.For(i));
				}
			}

			// Token: 0x06000D82 RID: 3458 RVA: 0x0003A744 File Offset: 0x00038944
			public void ScheduleTimeInitialize(UpdateTableDirtyStatus componentSystem, ref UpdateTableDirtyStatus.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CTableReadyForCustomers_0 = componentSystem.GetComponentDataFromEntity<CTableReadyForCustomers>(true);
				this._ComponentDataFromEntity_CTableSpawnDirt_1 = componentSystem.GetComponentDataFromEntity<CTableSpawnDirt>(true);
				this._ComponentDataFromEntity_CPreventUse_2 = componentSystem.GetComponentDataFromEntity<CPreventUse>(true);
				this._ComponentDataFromEntity_CItemHolder_3 = componentSystem.GetComponentDataFromEntity<CItemHolder>(true);
				this._ComponentDataFromEntity_CItemStorage_4 = componentSystem.GetComponentDataFromEntity<CItemStorage>(true);
				this._BufferFromEntity_CItemStored_5 = componentSystem.GetBufferFromEntity<CItemStored>(false);
			}

			// Token: 0x06000D83 RID: 3459 RVA: 0x0003A7B5 File Offset: 0x000389B5
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000D84 RID: 3460 RVA: 0x0003A7C0 File Offset: 0x000389C0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000CEA RID: 3306
			public EntityCommandBuffer ecb;

			// Token: 0x04000CEB RID: 3307
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CTableReadyForCustomers> _ComponentDataFromEntity_CTableReadyForCustomers_0;

			// Token: 0x04000CEC RID: 3308
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CTableSpawnDirt> _ComponentDataFromEntity_CTableSpawnDirt_1;

			// Token: 0x04000CED RID: 3309
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPreventUse> _ComponentDataFromEntity_CPreventUse_2;

			// Token: 0x04000CEE RID: 3310
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CItemHolder> _ComponentDataFromEntity_CItemHolder_3;

			// Token: 0x04000CEF RID: 3311
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CItemStorage> _ComponentDataFromEntity_CItemStorage_4;

			// Token: 0x04000CF0 RID: 3312
			[NoAlias]
			private BufferFromEntity<CItemStored> _BufferFromEntity_CItemStored_5;

			// Token: 0x04000CF1 RID: 3313
			private UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000CF2 RID: 3314
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000CF3 RID: 3315
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000CF4 RID: 3316
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020004B3 RID: 1203
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000D85 RID: 3461 RVA: 0x0003A7E1 File Offset: 0x000389E1
				public void ScheduleTimeInitialize(UpdateTableDirtyStatus componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_parts.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_mods.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000D86 RID: 3462 RVA: 0x0003A80C File Offset: 0x00038A0C
				public UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_parts = this.forParameter_parts.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_mods = this.forParameter_mods.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000CF5 RID: 3317
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000CF6 RID: 3318
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CTableSetParts> forParameter_parts;

				// Token: 0x04000CF7 RID: 3319
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTableSetModifier> forParameter_mods;

				// Token: 0x020004B4 RID: 1204
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000CF8 RID: 3320
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000CF9 RID: 3321
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CTableSetParts>.Runtime runtime_parts;

					// Token: 0x04000CFA RID: 3322
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTableSetModifier>.Runtime runtime_mods;
				}
			}

			// Token: 0x020004B5 RID: 1205
			// (Invoke) Token: 0x06000D88 RID: 3464
			public unsafe delegate void RunWithoutJobSystem_00000AD6$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020004B6 RID: 1206
			internal static class RunWithoutJobSystem_00000AD6$BurstDirectCall
			{
				// Token: 0x06000D8B RID: 3467 RVA: 0x0003A866 File Offset: 0x00038A66
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.Pointer == 0)
					{
						UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.DeferredCompilation, methodof(UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.Pointer;
				}

				// Token: 0x06000D8C RID: 3468 RVA: 0x0003A894 File Offset: 0x00038A94
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000D8D RID: 3469 RVA: 0x0003A8AC File Offset: 0x00038AAC
				public unsafe static void Constructor()
				{
					UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000D8E RID: 3470 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000D8F RID: 3471 RVA: 0x0003A8BD File Offset: 0x00038ABD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000AD6$BurstDirectCall()
				{
					UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.Constructor();
				}

				// Token: 0x06000D90 RID: 3472 RVA: 0x0003A8C4 File Offset: 0x00038AC4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000AD6$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateTableDirtyStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000CFB RID: 3323
				private static IntPtr Pointer;

				// Token: 0x04000CFC RID: 3324
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
