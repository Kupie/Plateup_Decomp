using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MessagePack;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000A2 RID: 162
	[Serializable]
	public class ItemHolderView : GenericObjectView
	{
		// Token: 0x020000A3 RID: 163
		[MessagePackObject(false)]
		[Serializable]
		public struct ItemHolderData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ItemHolderView.ItemHolderData>
		{
			// Token: 0x06000187 RID: 391 RVA: 0x000074F9 File Offset: 0x000056F9
			public bool IsChangedFrom(ItemHolderView.ItemHolderData check)
			{
				return this.Item != check.Item || this.StorageIndex != check.StorageIndex;
			}

			// Token: 0x04000159 RID: 345
			[Key(0)]
			public ViewIdentifier Item;

			// Token: 0x0400015A RID: 346
			[Key(1)]
			public int StorageIndex;

			// Token: 0x0400015B RID: 347
			[Key(2)]
			public bool IsStorage;

			// Token: 0x0400015C RID: 348
			[Key(3)]
			public bool IsTool;
		}

		// Token: 0x020000A4 RID: 164
		public class UpdateStorageView : IncrementalViewSystemBase<ItemHolderView.ItemHolderData>
		{
			// Token: 0x06000188 RID: 392 RVA: 0x00007524 File Offset: 0x00005724
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600018B RID: 395 RVA: 0x00007661 File Offset: 0x00005861
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ItemHolderView.UpdateStorageView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600018C RID: 396 RVA: 0x00007698 File Offset: 0x00005898
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CItemStorage>(),
					ComponentType.ReadOnly<CItemStored>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400015D RID: 349
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400015E RID: 350
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020000A5 RID: 165
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600018D RID: 397 RVA: 0x0000773E File Offset: 0x0000593E
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CItemStorage storage, [In] ref DynamicBuffer<CItemStored> stored)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in storage, in stored);
				}

				// Token: 0x0600018E RID: 398 RVA: 0x00007760 File Offset: 0x00005960
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600018F RID: 399 RVA: 0x000077A4 File Offset: 0x000059A4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						ref CItemStorage ptr2 = ref runtimes.runtime_storage.For(i);
						DynamicBuffer<CItemStored> dynamicBuffer = runtimes.runtime_stored.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, ref ptr2, ref dynamicBuffer);
					}
				}

				// Token: 0x06000190 RID: 400 RVA: 0x0000783D File Offset: 0x00005A3D
				public void ScheduleTimeInitialize(ItemHolderView.UpdateStorageView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000191 RID: 401 RVA: 0x00007858 File Offset: 0x00005A58
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400015F RID: 351
				public ItemHolderView.UpdateStorageView hostInstance;

				// Token: 0x04000160 RID: 352
				private ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000161 RID: 353
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000162 RID: 354
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000A6 RID: 166
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000192 RID: 402 RVA: 0x0000787C File Offset: 0x00005A7C
					public void ScheduleTimeInitialize(ItemHolderView.UpdateStorageView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_storage.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_stored.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000193 RID: 403 RVA: 0x000078CC File Offset: 0x00005ACC
					public ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemHolderView.UpdateStorageView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_storage = this.forParameter_storage.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_stored = this.forParameter_stored.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000163 RID: 355
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000164 RID: 356
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000165 RID: 357
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000166 RID: 358
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItemStorage> forParameter_storage;

					// Token: 0x04000167 RID: 359
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CItemStored> forParameter_stored;

					// Token: 0x020000A7 RID: 167
					public struct Runtimes
					{
						// Token: 0x04000168 RID: 360
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000169 RID: 361
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400016A RID: 362
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400016B RID: 363
						public LambdaParameterValueProvider_IComponentData<CItemStorage>.Runtime runtime_storage;

						// Token: 0x0400016C RID: 364
						public LambdaParameterValueProvider_DynamicBuffer<CItemStored>.Runtime runtime_stored;
					}
				}
			}
		}

		// Token: 0x020000A8 RID: 168
		public class UpdateToolView : BurstIncrementalViewSystemBase<ItemHolderView.ItemHolderData>
		{
			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000194 RID: 404 RVA: 0x000031ED File Offset: 0x000013ED
			protected override MessageType MessageType
			{
				get
				{
					return MessageType.ViewReparent;
				}
			}

			// Token: 0x06000195 RID: 405 RVA: 0x00007954 File Offset: 0x00005B54
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ItemHolderView.ItemHolderData>.BurstContext bctx)
			{
				ItemHolderView.UpdateToolView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ItemHolderView.UpdateToolView.<>c__DisplayClass2_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
				ForEachLambdaJobDescription entities = base.Entities;
				ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000197 RID: 407 RVA: 0x00007A2C File Offset: 0x00005C2C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ItemHolderView.UpdateToolView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x06000198 RID: 408 RVA: 0x00007A7C File Offset: 0x00005C7C
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CToolUser>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000199 RID: 409 RVA: 0x00007AEF File Offset: 0x00005CEF
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000141$BurstDirectCall()
			{
				ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.Initialize();
			}

			// Token: 0x0400016D RID: 365
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x0400016E RID: 366
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x020000AA RID: 170
			[BurstCompile]
			[NoAlias]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600019C RID: 412 RVA: 0x00007B0C File Offset: 0x00005D0C
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CToolUser tool_user)
				{
					Entity currentTool = tool_user.CurrentTool;
					if (currentTool == default(Entity))
					{
						ViewIdentifier identifier = linked_view.Identifier;
						ItemHolderView.ItemHolderData itemHolderData = new ItemHolderView.ItemHolderData
						{
							Item = default(ViewIdentifier),
							IsTool = true
						};
						this.bctx.ProposeUpdate(identifier, itemHolderData, 0);
						return;
					}
					if (this.ctx.Has<CLinkedView>(currentTool) && !this.ctx.Has<CRemoveView>(currentTool))
					{
						ViewIdentifier identifier2 = this.ctx.Get<CLinkedView>(currentTool).Identifier;
						ViewIdentifier identifier3 = linked_view.Identifier;
						ItemHolderView.ItemHolderData itemHolderData = new ItemHolderView.ItemHolderData
						{
							Item = identifier2,
							IsTool = true
						};
						this.bctx.ProposeUpdate(identifier3, itemHolderData, 0);
					}
				}

				// Token: 0x0600019D RID: 413 RVA: 0x00007BBC File Offset: 0x00005DBC
				public void ReadFromDisplayClass(ref ItemHolderView.UpdateToolView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
					this.ctx = displayClass.ctx;
				}

				// Token: 0x0600019E RID: 414 RVA: 0x00007BD6 File Offset: 0x00005DD6
				public void WriteToDisplayClass(ref ItemHolderView.UpdateToolView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
					displayClass.ctx = this.ctx;
				}

				// Token: 0x0600019F RID: 415 RVA: 0x00007BF0 File Offset: 0x00005DF0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060001A0 RID: 416 RVA: 0x00007C34 File Offset: 0x00005E34
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_tool_user.For(i));
					}
				}

				// Token: 0x060001A1 RID: 417 RVA: 0x00007CB6 File Offset: 0x00005EB6
				public void ScheduleTimeInitialize(ItemHolderView.UpdateToolView componentSystem, ref ItemHolderView.UpdateToolView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060001A2 RID: 418 RVA: 0x00007CCE File Offset: 0x00005ECE
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060001A3 RID: 419 RVA: 0x00007CD8 File Offset: 0x00005ED8
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000171 RID: 369
				public BurstIncrementalViewSystemBase<ItemHolderView.ItemHolderData>.BurstContext bctx;

				// Token: 0x04000172 RID: 370
				public EntityContext ctx;

				// Token: 0x04000173 RID: 371
				private ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000174 RID: 372
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000175 RID: 373
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04000176 RID: 374
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020000AB RID: 171
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060001A4 RID: 420 RVA: 0x00007CF9 File Offset: 0x00005EF9
					public void ScheduleTimeInitialize(ItemHolderView.UpdateToolView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_tool_user.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060001A5 RID: 421 RVA: 0x00007D30 File Offset: 0x00005F30
					public ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_tool_user = this.forParameter_tool_user.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000177 RID: 375
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000178 RID: 376
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000179 RID: 377
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400017A RID: 378
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CToolUser> forParameter_tool_user;

					// Token: 0x020000AC RID: 172
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x0400017B RID: 379
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400017C RID: 380
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400017D RID: 381
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400017E RID: 382
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CToolUser>.Runtime runtime_tool_user;
					}
				}

				// Token: 0x020000AD RID: 173
				// (Invoke) Token: 0x060001A7 RID: 423
				public unsafe delegate void RunWithoutJobSystem_00000141$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020000AE RID: 174
				internal static class RunWithoutJobSystem_00000141$BurstDirectCall
				{
					// Token: 0x060001AA RID: 426 RVA: 0x00007DA1 File Offset: 0x00005FA1
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.Pointer == 0)
						{
							ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.DeferredCompilation, methodof(ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.Pointer;
					}

					// Token: 0x060001AB RID: 427 RVA: 0x00007DD0 File Offset: 0x00005FD0
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060001AC RID: 428 RVA: 0x00007DE8 File Offset: 0x00005FE8
					public unsafe static void Constructor()
					{
						ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060001AD RID: 429 RVA: 0x000034D0 File Offset: 0x000016D0
					public static void Initialize()
					{
					}

					// Token: 0x060001AE RID: 430 RVA: 0x00007DF9 File Offset: 0x00005FF9
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000141$BurstDirectCall()
					{
						ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.Constructor();
					}

					// Token: 0x060001AF RID: 431 RVA: 0x00007E00 File Offset: 0x00006000
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000141$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ItemHolderView.UpdateToolView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x0400017F RID: 383
					private static IntPtr Pointer;

					// Token: 0x04000180 RID: 384
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020000AF RID: 175
		public class UpdateView : BurstIncrementalViewSystemBase<ItemHolderView.ItemHolderData>
		{
			// Token: 0x17000009 RID: 9
			// (get) Token: 0x060001B0 RID: 432 RVA: 0x000031ED File Offset: 0x000013ED
			protected override MessageType MessageType
			{
				get
				{
					return MessageType.ViewReparent;
				}
			}

			// Token: 0x060001B1 RID: 433 RVA: 0x00007E34 File Offset: 0x00006034
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ItemHolderView.ItemHolderData>.BurstContext bctx)
			{
				ItemHolderView.UpdateView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ItemHolderView.UpdateView.<>c__DisplayClass2_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
				ForEachLambdaJobDescription entities = base.Entities;
				ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x060001B3 RID: 435 RVA: 0x00007F04 File Offset: 0x00006104
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ItemHolderView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x060001B4 RID: 436 RVA: 0x00007F54 File Offset: 0x00006154
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CItemHolder>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x060001B5 RID: 437 RVA: 0x00007FEA File Offset: 0x000061EA
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000151$BurstDirectCall()
			{
				ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.Initialize();
			}

			// Token: 0x04000181 RID: 385
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x04000182 RID: 386
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x020000B1 RID: 177
			[DOTSCompilerGenerated]
			[NoAlias]
			[BurstCompile]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x060001B8 RID: 440 RVA: 0x00008008 File Offset: 0x00006208
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CItemHolder item_holder)
				{
					if (item_holder.HeldItem == default(Entity))
					{
						ViewIdentifier identifier = linked_view.Identifier;
						ItemHolderView.ItemHolderData itemHolderData = new ItemHolderView.ItemHolderData
						{
							Item = default(ViewIdentifier)
						};
						this.bctx.ProposeUpdate(identifier, itemHolderData, 0);
						return;
					}
					if (this.ctx.Has<CLinkedView>(item_holder.HeldItem) && !this.ctx.Has<CRemoveView>(item_holder.HeldItem))
					{
						ViewIdentifier identifier2 = this.ctx.Get<CLinkedView>(item_holder.HeldItem).Identifier;
						ViewIdentifier identifier3 = linked_view.Identifier;
						ItemHolderView.ItemHolderData itemHolderData = new ItemHolderView.ItemHolderData
						{
							Item = identifier2
						};
						this.bctx.ProposeUpdate(identifier3, itemHolderData, 0);
					}
				}

				// Token: 0x060001B9 RID: 441 RVA: 0x000080B8 File Offset: 0x000062B8
				public void ReadFromDisplayClass(ref ItemHolderView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
					this.ctx = displayClass.ctx;
				}

				// Token: 0x060001BA RID: 442 RVA: 0x000080D2 File Offset: 0x000062D2
				public void WriteToDisplayClass(ref ItemHolderView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
					displayClass.ctx = this.ctx;
				}

				// Token: 0x060001BB RID: 443 RVA: 0x000080EC File Offset: 0x000062EC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060001BC RID: 444 RVA: 0x00008130 File Offset: 0x00006330
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_item_holder.For(i));
					}
				}

				// Token: 0x060001BD RID: 445 RVA: 0x000081B2 File Offset: 0x000063B2
				public void ScheduleTimeInitialize(ItemHolderView.UpdateView componentSystem, ref ItemHolderView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060001BE RID: 446 RVA: 0x000081CA File Offset: 0x000063CA
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060001BF RID: 447 RVA: 0x000081D4 File Offset: 0x000063D4
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000185 RID: 389
				public BurstIncrementalViewSystemBase<ItemHolderView.ItemHolderData>.BurstContext bctx;

				// Token: 0x04000186 RID: 390
				public EntityContext ctx;

				// Token: 0x04000187 RID: 391
				private ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000188 RID: 392
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000189 RID: 393
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0400018A RID: 394
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020000B2 RID: 178
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060001C0 RID: 448 RVA: 0x000081F5 File Offset: 0x000063F5
					public void ScheduleTimeInitialize(ItemHolderView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_item_holder.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060001C1 RID: 449 RVA: 0x0000822C File Offset: 0x0000642C
					public ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_item_holder = this.forParameter_item_holder.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400018B RID: 395
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400018C RID: 396
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400018D RID: 397
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400018E RID: 398
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_item_holder;

					// Token: 0x020000B3 RID: 179
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x0400018F RID: 399
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000190 RID: 400
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000191 RID: 401
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000192 RID: 402
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_item_holder;
					}
				}

				// Token: 0x020000B4 RID: 180
				// (Invoke) Token: 0x060001C3 RID: 451
				public unsafe delegate void RunWithoutJobSystem_00000151$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020000B5 RID: 181
				internal static class RunWithoutJobSystem_00000151$BurstDirectCall
				{
					// Token: 0x060001C6 RID: 454 RVA: 0x0000829D File Offset: 0x0000649D
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.Pointer == 0)
						{
							ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.DeferredCompilation, methodof(ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.Pointer;
					}

					// Token: 0x060001C7 RID: 455 RVA: 0x000082CC File Offset: 0x000064CC
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060001C8 RID: 456 RVA: 0x000082E4 File Offset: 0x000064E4
					public unsafe static void Constructor()
					{
						ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060001C9 RID: 457 RVA: 0x000034D0 File Offset: 0x000016D0
					public static void Initialize()
					{
					}

					// Token: 0x060001CA RID: 458 RVA: 0x000082F5 File Offset: 0x000064F5
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000151$BurstDirectCall()
					{
						ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.Constructor();
					}

					// Token: 0x060001CB RID: 459 RVA: 0x000082FC File Offset: 0x000064FC
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000151$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ItemHolderView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000193 RID: 403
					private static IntPtr Pointer;

					// Token: 0x04000194 RID: 404
					private static IntPtr DeferredCompilation;
				}
			}
		}
	}
}
