using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
	// Token: 0x020000B6 RID: 182
	[Serializable]
	public class ItemStorageView : UpdatableObjectView<ItemStorageView.ViewData>
	{
		// Token: 0x060001CC RID: 460 RVA: 0x00008330 File Offset: 0x00006530
		protected override void UpdateData(ItemStorageView.ViewData data)
		{
			if (this.Storage == null)
			{
				return;
			}
			for (int i = 0; i < this.Storage.Count; i++)
			{
				this.Storage[i].SetActive(i < data.Count);
			}
			if (this.MoveHeldItemPosition && data.Count < this.Storage.Count)
			{
				this.HeldItemPosition.position = this.Storage[data.Count].transform.position;
			}
		}

		// Token: 0x04000195 RID: 405
		[SerializeField]
		[Header("References")]
		private List<GameObject> Storage;

		// Token: 0x04000196 RID: 406
		[SerializeField]
		[Header("Configuration")]
		private bool MoveHeldItemPosition;

		// Token: 0x020000B7 RID: 183
		public class UpdateView : BurstIncrementalViewSystemBase<ItemStorageView.ViewData>
		{
			// Token: 0x060001CE RID: 462 RVA: 0x000083C0 File Offset: 0x000065C0
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ItemStorageView.ViewData>.BurstContext bctx)
			{
				ItemStorageView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ItemStorageView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
				ForEachLambdaJobDescription entities = base.Entities;
				ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x060001D0 RID: 464 RVA: 0x00008498 File Offset: 0x00006698
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ItemStorageView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x060001D1 RID: 465 RVA: 0x000084E8 File Offset: 0x000066E8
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

			// Token: 0x060001D2 RID: 466 RVA: 0x0000858E File Offset: 0x0000678E
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000162$BurstDirectCall()
			{
				ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.Initialize();
			}

			// Token: 0x04000197 RID: 407
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x04000198 RID: 408
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x020000B9 RID: 185
			[NoAlias]
			[BurstCompile]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x060001D5 RID: 469 RVA: 0x000085AC File Offset: 0x000067AC
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in DynamicBuffer<CItemStored> stored_items, in CItemStorage storage)
				{
					int num = 0;
					int num2 = 0;
					for (;;)
					{
						int num3 = num2;
						DynamicBuffer<CItemStored> dynamicBuffer = stored_items;
						if (num3 >= dynamicBuffer.Length)
						{
							break;
						}
						dynamicBuffer = stored_items;
						if (this.ctx.Has<CItem>(dynamicBuffer[num2].StoredItem))
						{
							num++;
						}
						num2++;
					}
					this.bctx.ProposeUpdate(linked_view.Identifier, new ItemStorageView.ViewData
					{
						Count = num
					}, 0);
				}

				// Token: 0x060001D6 RID: 470 RVA: 0x0000861E File Offset: 0x0000681E
				public void ReadFromDisplayClass(ref ItemStorageView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.ctx = displayClass.ctx;
					this.bctx = displayClass.bctx;
				}

				// Token: 0x060001D7 RID: 471 RVA: 0x00008638 File Offset: 0x00006838
				public void WriteToDisplayClass(ref ItemStorageView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.ctx = this.ctx;
					displayClass.bctx = this.bctx;
				}

				// Token: 0x060001D8 RID: 472 RVA: 0x00008654 File Offset: 0x00006854
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060001D9 RID: 473 RVA: 0x00008698 File Offset: 0x00006898
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						DynamicBuffer<CItemStored> dynamicBuffer = runtimes.runtime_stored_items.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in dynamicBuffer, runtimes.runtime_storage.For(i));
					}
				}

				// Token: 0x060001DA RID: 474 RVA: 0x00008731 File Offset: 0x00006931
				public void ScheduleTimeInitialize(ItemStorageView.UpdateView componentSystem, ref ItemStorageView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060001DB RID: 475 RVA: 0x00008749 File Offset: 0x00006949
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060001DC RID: 476 RVA: 0x00008754 File Offset: 0x00006954
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400019B RID: 411
				public EntityContext ctx;

				// Token: 0x0400019C RID: 412
				public BurstIncrementalViewSystemBase<ItemStorageView.ViewData>.BurstContext bctx;

				// Token: 0x0400019D RID: 413
				private ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400019E RID: 414
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400019F RID: 415
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040001A0 RID: 416
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020000BA RID: 186
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060001DD RID: 477 RVA: 0x00008778 File Offset: 0x00006978
					public void ScheduleTimeInitialize(ItemStorageView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_stored_items.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_storage.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060001DE RID: 478 RVA: 0x000087C8 File Offset: 0x000069C8
					public ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_stored_items = this.forParameter_stored_items.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_storage = this.forParameter_storage.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040001A1 RID: 417
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040001A2 RID: 418
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040001A3 RID: 419
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040001A4 RID: 420
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_DynamicBuffer<CItemStored> forParameter_stored_items;

					// Token: 0x040001A5 RID: 421
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItemStorage> forParameter_storage;

					// Token: 0x020000BB RID: 187
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040001A6 RID: 422
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040001A7 RID: 423
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040001A8 RID: 424
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040001A9 RID: 425
						[NoAlias]
						public LambdaParameterValueProvider_DynamicBuffer<CItemStored>.Runtime runtime_stored_items;

						// Token: 0x040001AA RID: 426
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItemStorage>.Runtime runtime_storage;
					}
				}

				// Token: 0x020000BC RID: 188
				// (Invoke) Token: 0x060001E0 RID: 480
				public unsafe delegate void RunWithoutJobSystem_00000162$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020000BD RID: 189
				internal static class RunWithoutJobSystem_00000162$BurstDirectCall
				{
					// Token: 0x060001E3 RID: 483 RVA: 0x0000884E File Offset: 0x00006A4E
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.Pointer == 0)
						{
							ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.DeferredCompilation, methodof(ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.Pointer;
					}

					// Token: 0x060001E4 RID: 484 RVA: 0x0000887C File Offset: 0x00006A7C
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060001E5 RID: 485 RVA: 0x00008894 File Offset: 0x00006A94
					public unsafe static void Constructor()
					{
						ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060001E6 RID: 486 RVA: 0x000034D0 File Offset: 0x000016D0
					public static void Initialize()
					{
					}

					// Token: 0x060001E7 RID: 487 RVA: 0x000088A5 File Offset: 0x00006AA5
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000162$BurstDirectCall()
					{
						ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.Constructor();
					}

					// Token: 0x060001E8 RID: 488 RVA: 0x000088AC File Offset: 0x00006AAC
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000162$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ItemStorageView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040001AB RID: 427
					private static IntPtr Pointer;

					// Token: 0x040001AC RID: 428
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020000BE RID: 190
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ItemStorageView.ViewData>
		{
			// Token: 0x060001E9 RID: 489 RVA: 0x000088DF File Offset: 0x00006ADF
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ItemStorageView>(false);
			}

			// Token: 0x060001EA RID: 490 RVA: 0x000088E8 File Offset: 0x00006AE8
			public bool IsChangedFrom(ItemStorageView.ViewData check)
			{
				return this.Count != check.Count;
			}

			// Token: 0x040001AD RID: 429
			[Key(0)]
			public int Count;
		}
	}
}
