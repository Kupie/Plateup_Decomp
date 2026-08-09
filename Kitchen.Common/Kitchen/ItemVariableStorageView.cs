using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KitchenData;
using MessagePack;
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
	// Token: 0x020000BF RID: 191
	[Serializable]
	public class ItemVariableStorageView : UpdatableObjectView<ItemVariableStorageView.ViewData>
	{
		// Token: 0x060001EB RID: 491 RVA: 0x000088FC File Offset: 0x00006AFC
		protected override void UpdateData(ItemVariableStorageView.ViewData data)
		{
			if (this.Storage == null)
			{
				return;
			}
			int num = 0;
			num += (this.SetPrefab(0, data.Item1) ? 1 : 0);
			num += (this.SetPrefab(1, data.Item2) ? 1 : 0);
			num += (this.SetPrefab(2, data.Item3) ? 1 : 0);
			num += (this.SetPrefab(3, data.Item4) ? 1 : 0);
			num += (this.SetPrefab(4, data.Item5) ? 1 : 0);
			if (this.GenericStorage != null)
			{
				for (int i = 0; i < this.GenericStorage.Count; i++)
				{
					this.GenericStorage[i].SetActive(this.OnlyExactGenericCount ? (i == num - 1) : (i < num));
				}
			}
			if (this.MoveHeldItemPosition && num < this.Storage.Count)
			{
				this.HeldItemPosition.position = this.Storage[num].transform.position;
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x000089FC File Offset: 0x00006BFC
		public bool SetPrefab(int i, ItemVariableStorageView.ItemData item_data)
		{
			if (i >= this.Storage.Count)
			{
				return false;
			}
			int item = item_data.Item;
			ItemList itemList = item_data.ItemList;
			Item item2;
			if (item == 0 || !itemList.IsValid || !GameData.Main.TryGet<Item>(item, out item2, false))
			{
				this.Storage[i].SetActive(false);
				return false;
			}
			GameObject gameObject = this.Storage[i];
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(item2.Prefab, gameObject.transform.parent, true);
			gameObject2.transform.position = gameObject.transform.position;
			gameObject2.transform.rotation = gameObject.transform.rotation;
			gameObject2.transform.localScale = gameObject.transform.localScale;
			gameObject2.SetActive(true);
			ItemGroupView itemGroupView;
			if (gameObject2.TryGetComponent<ItemGroupView>(out itemGroupView))
			{
				itemGroupView.PerformUpdate(item, itemList, false);
			}
			SplittableItemView splittableItemView;
			if (gameObject2.TryGetComponent<SplittableItemView>(out splittableItemView))
			{
				splittableItemView.UpdateData(new SplittableItemView.ViewData
				{
					Remaining = item_data.SplitCount,
					Total = item_data.SplitMax
				});
			}
			ObjectsSplittableView componentInChildren = gameObject2.GetComponentInChildren<ObjectsSplittableView>();
			if (componentInChildren)
			{
				componentInChildren.UpdateData(new SplittableItemView.ViewData
				{
					Remaining = item_data.SplitCount,
					Total = item_data.SplitMax
				});
			}
			PassthroughItemView passthroughItemView;
			if (gameObject2.TryGetComponent<PassthroughItemView>(out passthroughItemView))
			{
				passthroughItemView.PerformUpdate(item, itemList, false);
			}
			this.Storage[i] = gameObject2;
			global::UnityEngine.Object.Destroy(gameObject);
			return true;
		}

		// Token: 0x040001AE RID: 430
		[SerializeField]
		[Header("References")]
		private List<GameObject> Storage;

		// Token: 0x040001AF RID: 431
		[SerializeField]
		private List<GameObject> GenericStorage;

		// Token: 0x040001B0 RID: 432
		[Header("Configuration")]
		[SerializeField]
		private bool MoveHeldItemPosition;

		// Token: 0x040001B1 RID: 433
		[SerializeField]
		private bool OnlyExactGenericCount = true;

		// Token: 0x020000C0 RID: 192
		public class UpdateView : BurstIncrementalViewSystemBase<ItemVariableStorageView.ViewData>
		{
			// Token: 0x060001EE RID: 494 RVA: 0x00008B98 File Offset: 0x00006D98
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ItemVariableStorageView.ViewData>.BurstContext bctx)
			{
				ItemVariableStorageView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ItemVariableStorageView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
				ForEachLambdaJobDescription entities = base.Entities;
				ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x060001F0 RID: 496 RVA: 0x00008C70 File Offset: 0x00006E70
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ItemVariableStorageView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x060001F1 RID: 497 RVA: 0x00008CC0 File Offset: 0x00006EC0
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CItemStored>(),
					ComponentType.ReadOnly<CItemStorage>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x060001F2 RID: 498 RVA: 0x00008D66 File Offset: 0x00006F66
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000178$BurstDirectCall()
			{
				ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.Initialize();
			}

			// Token: 0x040001B2 RID: 434
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x040001B3 RID: 435
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x020000C3 RID: 195
			[DOTSCompilerGenerated]
			[NoAlias]
			[BurstCompile]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x060001F6 RID: 502 RVA: 0x00008D9C File Offset: 0x00006F9C
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in DynamicBuffer<CItemStored> stored_items, in CItemStorage storage, in CLinkedView linked_view)
				{
					ItemVariableStorageView.ViewData viewData = default(ItemVariableStorageView.ViewData);
					ItemVariableStorageView.UpdateView.<>c__DisplayClass0_1 CS$<>8__locals1;
					CS$<>8__locals1.stored = stored_items;
					viewData.Item1 = this.<PopulateNewViewUpdates>g__get_from_index|1(0, ref CS$<>8__locals1);
					viewData.Item2 = this.<PopulateNewViewUpdates>g__get_from_index|1(1, ref CS$<>8__locals1);
					viewData.Item3 = this.<PopulateNewViewUpdates>g__get_from_index|1(2, ref CS$<>8__locals1);
					viewData.Item4 = this.<PopulateNewViewUpdates>g__get_from_index|1(3, ref CS$<>8__locals1);
					viewData.Item5 = this.<PopulateNewViewUpdates>g__get_from_index|1(4, ref CS$<>8__locals1);
					this.bctx.ProposeUpdate(linked_view.Identifier, viewData, 0);
				}

				// Token: 0x060001F7 RID: 503 RVA: 0x00008E24 File Offset: 0x00007024
				internal ItemVariableStorageView.ItemData <PopulateNewViewUpdates>g__get_from_index|1(int i, ref ItemVariableStorageView.UpdateView.<>c__DisplayClass0_1 A_2)
				{
					ItemVariableStorageView.ItemData itemData = default(ItemVariableStorageView.ItemData);
					if (A_2.stored.Length > i)
					{
						CSplittableItem csplittableItem;
						if (this.ctx.Require<CSplittableItem>(A_2.stored[i].StoredItem, out csplittableItem))
						{
							itemData.SplitCount = csplittableItem.RemainingCount;
							itemData.SplitMax = csplittableItem.TotalCount;
						}
						CItem citem;
						if (this.ctx.Require<CItem>(A_2.stored[i].StoredItem, out citem))
						{
							itemData.Item = citem.ID;
							itemData.ItemList = citem.Items;
						}
					}
					return itemData;
				}

				// Token: 0x060001F8 RID: 504 RVA: 0x00008EBC File Offset: 0x000070BC
				public void ReadFromDisplayClass(ref ItemVariableStorageView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.bctx = displayClass.bctx;
					this.ctx = displayClass.ctx;
				}

				// Token: 0x060001F9 RID: 505 RVA: 0x00008ED6 File Offset: 0x000070D6
				public void WriteToDisplayClass(ref ItemVariableStorageView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.bctx = this.bctx;
					displayClass.ctx = this.ctx;
				}

				// Token: 0x060001FA RID: 506 RVA: 0x00008EF0 File Offset: 0x000070F0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060001FB RID: 507 RVA: 0x00008F34 File Offset: 0x00007134
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						DynamicBuffer<CItemStored> dynamicBuffer = runtimes.runtime_stored_items.For(i);
						this.OriginalLambdaBody(entity, num, in dynamicBuffer, runtimes.runtime_storage.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060001FC RID: 508 RVA: 0x00008FCD File Offset: 0x000071CD
				public void ScheduleTimeInitialize(ItemVariableStorageView.UpdateView componentSystem, ref ItemVariableStorageView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060001FD RID: 509 RVA: 0x00008FE5 File Offset: 0x000071E5
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060001FE RID: 510 RVA: 0x00008FF0 File Offset: 0x000071F0
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040001B7 RID: 439
				public BurstIncrementalViewSystemBase<ItemVariableStorageView.ViewData>.BurstContext bctx;

				// Token: 0x040001B8 RID: 440
				public EntityContext ctx;

				// Token: 0x040001B9 RID: 441
				private ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040001BA RID: 442
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040001BB RID: 443
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040001BC RID: 444
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020000C4 RID: 196
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060001FF RID: 511 RVA: 0x00009014 File Offset: 0x00007214
					public void ScheduleTimeInitialize(ItemVariableStorageView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_stored_items.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_storage.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000200 RID: 512 RVA: 0x00009064 File Offset: 0x00007264
					public ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_stored_items = this.forParameter_stored_items.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_storage = this.forParameter_storage.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040001BD RID: 445
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040001BE RID: 446
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040001BF RID: 447
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_DynamicBuffer<CItemStored> forParameter_stored_items;

					// Token: 0x040001C0 RID: 448
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItemStorage> forParameter_storage;

					// Token: 0x040001C1 RID: 449
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020000C5 RID: 197
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040001C2 RID: 450
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040001C3 RID: 451
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040001C4 RID: 452
						[NoAlias]
						public LambdaParameterValueProvider_DynamicBuffer<CItemStored>.Runtime runtime_stored_items;

						// Token: 0x040001C5 RID: 453
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItemStorage>.Runtime runtime_storage;

						// Token: 0x040001C6 RID: 454
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}

				// Token: 0x020000C6 RID: 198
				// (Invoke) Token: 0x06000202 RID: 514
				public unsafe delegate void RunWithoutJobSystem_00000178$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020000C7 RID: 199
				internal static class RunWithoutJobSystem_00000178$BurstDirectCall
				{
					// Token: 0x06000205 RID: 517 RVA: 0x000090EA File Offset: 0x000072EA
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.Pointer == 0)
						{
							ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.DeferredCompilation, methodof(ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.Pointer;
					}

					// Token: 0x06000206 RID: 518 RVA: 0x00009118 File Offset: 0x00007318
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06000207 RID: 519 RVA: 0x00009130 File Offset: 0x00007330
					public unsafe static void Constructor()
					{
						ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06000208 RID: 520 RVA: 0x000034D0 File Offset: 0x000016D0
					public static void Initialize()
					{
					}

					// Token: 0x06000209 RID: 521 RVA: 0x00009141 File Offset: 0x00007341
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000178$BurstDirectCall()
					{
						ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.Constructor();
					}

					// Token: 0x0600020A RID: 522 RVA: 0x00009148 File Offset: 0x00007348
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000178$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ItemVariableStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040001C7 RID: 455
					private static IntPtr Pointer;

					// Token: 0x040001C8 RID: 456
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020000C8 RID: 200
		[MessagePackObject(false)]
		[Serializable]
		public struct ItemData
		{
			// Token: 0x0600020B RID: 523 RVA: 0x0000917C File Offset: 0x0000737C
			public bool IsChangedFrom(ItemVariableStorageView.ItemData check)
			{
				return this.Item != check.Item || !this.ItemList.IsEquivalent(check.ItemList, false) || this.SplitCount != check.SplitCount || this.SplitMax != check.SplitMax;
			}

			// Token: 0x040001C9 RID: 457
			[Key(0)]
			public int Item;

			// Token: 0x040001CA RID: 458
			[Key(1)]
			public ItemList ItemList;

			// Token: 0x040001CB RID: 459
			[Key(2)]
			public int SplitCount;

			// Token: 0x040001CC RID: 460
			[Key(3)]
			public int SplitMax;
		}

		// Token: 0x020000C9 RID: 201
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ItemVariableStorageView.ViewData>
		{
			// Token: 0x0600020C RID: 524 RVA: 0x000091CC File Offset: 0x000073CC
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ItemVariableStorageView>(false);
			}

			// Token: 0x0600020D RID: 525 RVA: 0x000091D8 File Offset: 0x000073D8
			public bool IsChangedFrom(ItemVariableStorageView.ViewData check)
			{
				return this.Item1.IsChangedFrom(check.Item1) || this.Item2.IsChangedFrom(check.Item2) || this.Item3.IsChangedFrom(check.Item3) || this.Item4.IsChangedFrom(check.Item4) || this.Item5.IsChangedFrom(check.Item5);
			}

			// Token: 0x040001CD RID: 461
			[Key(0)]
			public ItemVariableStorageView.ItemData Item1;

			// Token: 0x040001CE RID: 462
			[Key(1)]
			public ItemVariableStorageView.ItemData Item2;

			// Token: 0x040001CF RID: 463
			[Key(2)]
			public ItemVariableStorageView.ItemData Item3;

			// Token: 0x040001D0 RID: 464
			[Key(3)]
			public ItemVariableStorageView.ItemData Item4;

			// Token: 0x040001D1 RID: 465
			[Key(4)]
			public ItemVariableStorageView.ItemData Item5;
		}
	}
}
