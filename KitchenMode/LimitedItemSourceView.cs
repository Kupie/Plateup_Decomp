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
	// Token: 0x02000340 RID: 832
	[Serializable]
	public class LimitedItemSourceView : UpdatableObjectView<LimitedItemSourceView.ViewData>
	{
		// Token: 0x06000988 RID: 2440 RVA: 0x00026B20 File Offset: 0x00024D20
		public void SetPrefab(GameObject prefab, int item_id, ItemList item_components)
		{
			for (int i = 0; i < this.Items.Count; i++)
			{
				GameObject gameObject = this.Items[i];
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(prefab, gameObject.transform.parent, true);
				gameObject2.transform.position = gameObject.transform.position;
				gameObject2.transform.rotation = gameObject.transform.rotation;
				gameObject2.transform.localScale = gameObject.transform.localScale;
				gameObject2.SetActive(gameObject.activeSelf);
				ItemGroupView itemGroupView;
				if (gameObject2.TryGetComponent<ItemGroupView>(out itemGroupView))
				{
					itemGroupView.PerformUpdate(item_id, item_components, false);
				}
				this.Items[i] = gameObject2;
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00026BE0 File Offset: 0x00024DE0
		public void SetAmount(int amount)
		{
			if (this.Empty != null)
			{
				this.Empty.SetActive(amount == 0);
			}
			if (amount == this.DisplayedItems)
			{
				return;
			}
			for (int i = 0; i < this.Items.Count; i++)
			{
				this.Items[i].SetActive(this.OnlyShowOne ? (i == amount - 1) : (i < amount));
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00026C50 File Offset: 0x00024E50
		protected override void UpdateData(LimitedItemSourceView.ViewData data)
		{
			LimitedItemSourceView.ViewData data2 = this.Data;
			this.Data = data;
			if (!this.FixedType && (this.Data.DisplayedType != data2.DisplayedType || !this.Data.DisplayedComponents.IsEquivalent(data2.DisplayedComponents, false)) && this.Data.DisplayedType != 0)
			{
				this.SetPrefab(GameData.Main.GetPrefab(this.Data.DisplayedType), this.Data.DisplayedType, this.Data.DisplayedComponents);
			}
			this.SetAmount(this.Data.Amount);
		}

		// Token: 0x040008CB RID: 2251
		[SerializeField]
		[Header("References")]
		private List<GameObject> Items;

		// Token: 0x040008CC RID: 2252
		[SerializeField]
		private GameObject Empty;

		// Token: 0x040008CD RID: 2253
		[Header("Configuration")]
		[SerializeField]
		private bool OnlyShowOne;

		// Token: 0x040008CE RID: 2254
		[SerializeField]
		private bool FixedType;

		// Token: 0x040008CF RID: 2255
		[Header("State")]
		private int DisplayedItems = -1;

		// Token: 0x040008D0 RID: 2256
		private LimitedItemSourceView.ViewData Data;

		// Token: 0x02000341 RID: 833
		public class UpdateLimitedItemSourceView : BurstIncrementalViewSystemBase<LimitedItemSourceView.ViewData>
		{
			// Token: 0x17000031 RID: 49
			// (get) Token: 0x0600098C RID: 2444 RVA: 0x0001F055 File Offset: 0x0001D255
			protected override MessageType MessageType
			{
				get
				{
					return MessageType.SpecificViewUpdate;
				}
			}

			// Token: 0x0600098D RID: 2445 RVA: 0x00026D00 File Offset: 0x00024F00
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<LimitedItemSourceView.ViewData>.BurstContext bctx)
			{
				LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass2_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.is_night = base.Has<SIsNightTime>();
				ForEachLambdaJobDescription entities = base.Entities;
				LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities2 = base.Entities;
				LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 = default(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600098F RID: 2447 RVA: 0x00026E70 File Offset: 0x00025070
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = LimitedItemSourceView.UpdateLimitedItemSourceView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
				this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery = LimitedItemSourceView.UpdateLimitedItemSourceView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(this);
				LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem);
				LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob1");
			}

			// Token: 0x06000990 RID: 2448 RVA: 0x00026EFC File Offset: 0x000250FC
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CDynamicMenuProvider>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CItemProvider>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000991 RID: 2449 RVA: 0x00026FB4 File Offset: 0x000251B4
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CItemProvider>()
				};
				entityQueryDesc.None = new ComponentType[]
				{
					ComponentType.ReadWrite<CDynamicMenuProvider>(),
					ComponentType.ReadWrite<CHeldAppliance>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000992 RID: 2450 RVA: 0x0002706A File Offset: 0x0002526A
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_0000077F$BurstDirectCall()
			{
				LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.Initialize();
			}

			// Token: 0x06000993 RID: 2451 RVA: 0x00027071 File Offset: 0x00025271
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1_RunWithoutJobSystem_00000788$BurstDirectCall()
			{
				LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.Initialize();
			}

			// Token: 0x040008D1 RID: 2257
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x040008D2 RID: 2258
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x040008D3 RID: 2259
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob1_entityQuery;

			// Token: 0x040008D4 RID: 2260
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob1_profilerMarker;

			// Token: 0x02000343 RID: 835
			[BurstCompile]
			[NoAlias]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000997 RID: 2455 RVA: 0x000270A0 File Offset: 0x000252A0
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CAppliance appliance, in CLinkedView linked_view, in CItemProvider provider)
				{
					LimitedItemSourceView.ViewData viewData = new LimitedItemSourceView.ViewData
					{
						DisplayedType = provider.ProvidedItem,
						DisplayedComponents = provider.ProvidedComponents,
						Amount = ((provider.Maximum == 0) ? 99 : provider.Available)
					};
					if (this.is_night)
					{
						viewData.Amount = 0;
					}
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x06000998 RID: 2456 RVA: 0x00027117 File Offset: 0x00025317
				public void ReadFromDisplayClass(ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					this.is_night = displayClass.is_night;
					this.bctx = displayClass.bctx;
				}

				// Token: 0x06000999 RID: 2457 RVA: 0x00027131 File Offset: 0x00025331
				public void WriteToDisplayClass(ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.is_night = this.is_night;
					displayClass.bctx = this.bctx;
				}

				// Token: 0x0600099A RID: 2458 RVA: 0x0002714C File Offset: 0x0002534C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600099B RID: 2459 RVA: 0x00027190 File Offset: 0x00025390
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_appliance.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_provider.For(i));
					}
				}

				// Token: 0x0600099C RID: 2460 RVA: 0x00027221 File Offset: 0x00025421
				public void ScheduleTimeInitialize(LimitedItemSourceView.UpdateLimitedItemSourceView componentSystem, ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600099D RID: 2461 RVA: 0x00027239 File Offset: 0x00025439
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x0600099E RID: 2462 RVA: 0x00027244 File Offset: 0x00025444
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040008D7 RID: 2263
				public bool is_night;

				// Token: 0x040008D8 RID: 2264
				public BurstIncrementalViewSystemBase<LimitedItemSourceView.ViewData>.BurstContext bctx;

				// Token: 0x040008D9 RID: 2265
				private LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040008DA RID: 2266
				[NativeDisableUnsafePtrRestriction]
				private unsafe LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040008DB RID: 2267
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040008DC RID: 2268
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x02000344 RID: 836
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600099F RID: 2463 RVA: 0x00027268 File Offset: 0x00025468
					public void ScheduleTimeInitialize(LimitedItemSourceView.UpdateLimitedItemSourceView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_provider.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060009A0 RID: 2464 RVA: 0x000272B8 File Offset: 0x000254B8
					public LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040008DD RID: 2269
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040008DE RID: 2270
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040008DF RID: 2271
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

					// Token: 0x040008E0 RID: 2272
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040008E1 RID: 2273
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

					// Token: 0x02000345 RID: 837
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040008E2 RID: 2274
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040008E3 RID: 2275
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040008E4 RID: 2276
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;

						// Token: 0x040008E5 RID: 2277
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040008E6 RID: 2278
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;
					}
				}

				// Token: 0x02000346 RID: 838
				// (Invoke) Token: 0x060009A2 RID: 2466
				public unsafe delegate void RunWithoutJobSystem_0000077F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x02000347 RID: 839
				internal static class RunWithoutJobSystem_0000077F$BurstDirectCall
				{
					// Token: 0x060009A5 RID: 2469 RVA: 0x0002733E File Offset: 0x0002553E
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.Pointer == 0)
						{
							LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.DeferredCompilation, methodof(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.Pointer;
					}

					// Token: 0x060009A6 RID: 2470 RVA: 0x0002736C File Offset: 0x0002556C
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060009A7 RID: 2471 RVA: 0x00027384 File Offset: 0x00025584
					public unsafe static void Constructor()
					{
						LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060009A8 RID: 2472 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060009A9 RID: 2473 RVA: 0x00027395 File Offset: 0x00025595
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_0000077F$BurstDirectCall()
					{
						LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.Constructor();
					}

					// Token: 0x060009AA RID: 2474 RVA: 0x0002739C File Offset: 0x0002559C
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_0000077F$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040008E7 RID: 2279
					private static IntPtr Pointer;

					// Token: 0x040008E8 RID: 2280
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x02000348 RID: 840
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 : IJobChunk
			{
				// Token: 0x060009AB RID: 2475 RVA: 0x000273D0 File Offset: 0x000255D0
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CAppliance appliance, in CLinkedView linked_view, in CItemProvider provider)
				{
					LimitedItemSourceView.ViewData viewData = new LimitedItemSourceView.ViewData
					{
						DisplayedType = provider.ProvidedItem,
						DisplayedComponents = provider.ProvidedComponents,
						Amount = ((provider.Maximum == 0) ? 99 : provider.Available)
					};
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x060009AC RID: 2476 RVA: 0x00027437 File Offset: 0x00025637
				public void ReadFromDisplayClass(ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x060009AD RID: 2477 RVA: 0x00027445 File Offset: 0x00025645
				public void WriteToDisplayClass(ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x060009AE RID: 2478 RVA: 0x00027454 File Offset: 0x00025654
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060009AF RID: 2479 RVA: 0x00027498 File Offset: 0x00025698
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_appliance.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_provider.For(i));
					}
				}

				// Token: 0x060009B0 RID: 2480 RVA: 0x00027529 File Offset: 0x00025729
				public void ScheduleTimeInitialize(LimitedItemSourceView.UpdateLimitedItemSourceView componentSystem, ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060009B1 RID: 2481 RVA: 0x00027541 File Offset: 0x00025741
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060009B2 RID: 2482 RVA: 0x0002754C File Offset: 0x0002574C
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 ptr = ref UnsafeUtility.AsRef<LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040008E9 RID: 2281
				public BurstIncrementalViewSystemBase<LimitedItemSourceView.ViewData>.BurstContext bctx;

				// Token: 0x040008EA RID: 2282
				private LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040008EB RID: 2283
				[NativeDisableUnsafePtrRestriction]
				private unsafe LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040008EC RID: 2284
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040008ED RID: 2285
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x02000349 RID: 841
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060009B3 RID: 2483 RVA: 0x00027570 File Offset: 0x00025770
					public void ScheduleTimeInitialize(LimitedItemSourceView.UpdateLimitedItemSourceView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_provider.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060009B4 RID: 2484 RVA: 0x000275C0 File Offset: 0x000257C0
					public LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040008EE RID: 2286
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040008EF RID: 2287
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040008F0 RID: 2288
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

					// Token: 0x040008F1 RID: 2289
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040008F2 RID: 2290
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

					// Token: 0x0200034A RID: 842
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040008F3 RID: 2291
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040008F4 RID: 2292
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040008F5 RID: 2293
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;

						// Token: 0x040008F6 RID: 2294
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040008F7 RID: 2295
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;
					}
				}

				// Token: 0x0200034B RID: 843
				// (Invoke) Token: 0x060009B6 RID: 2486
				public unsafe delegate void RunWithoutJobSystem_00000788$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x0200034C RID: 844
				internal static class RunWithoutJobSystem_00000788$BurstDirectCall
				{
					// Token: 0x060009B9 RID: 2489 RVA: 0x00027646 File Offset: 0x00025846
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.Pointer == 0)
						{
							LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.DeferredCompilation, methodof(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.Pointer;
					}

					// Token: 0x060009BA RID: 2490 RVA: 0x00027674 File Offset: 0x00025874
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060009BB RID: 2491 RVA: 0x0002768C File Offset: 0x0002588C
					public unsafe static void Constructor()
					{
						LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060009BC RID: 2492 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060009BD RID: 2493 RVA: 0x0002769D File Offset: 0x0002589D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000788$BurstDirectCall()
					{
						LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.Constructor();
					}

					// Token: 0x060009BE RID: 2494 RVA: 0x000276A4 File Offset: 0x000258A4
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000788$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						LimitedItemSourceView.UpdateLimitedItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040008F8 RID: 2296
					private static IntPtr Pointer;

					// Token: 0x040008F9 RID: 2297
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x0200034D RID: 845
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<LimitedItemSourceView.ViewData>
		{
			// Token: 0x060009BF RID: 2495 RVA: 0x000276D7 File Offset: 0x000258D7
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<LimitedItemSourceView>(false);
			}

			// Token: 0x060009C0 RID: 2496 RVA: 0x000276E0 File Offset: 0x000258E0
			public bool IsChangedFrom(LimitedItemSourceView.ViewData check)
			{
				return this.DisplayedType != check.DisplayedType || !this.DisplayedComponents.IsEquivalent(check.DisplayedComponents, false) || this.Amount != check.Amount;
			}

			// Token: 0x040008FA RID: 2298
			[Key(0)]
			public int DisplayedType;

			// Token: 0x040008FB RID: 2299
			[Key(1)]
			public ItemList DisplayedComponents;

			// Token: 0x040008FC RID: 2300
			[Key(2)]
			public int Amount;
		}
	}
}
