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
	// Token: 0x02000336 RID: 822
	[Serializable]
	public class LimitedItemSourceLightsView : UpdatableObjectView<LimitedItemSourceLightsView.ViewData>
	{
		// Token: 0x06000966 RID: 2406 RVA: 0x00026578 File Offset: 0x00024778
		protected override void UpdateData(LimitedItemSourceLightsView.ViewData data)
		{
			for (int i = 0; i < this.Lights.Count; i++)
			{
				Color color;
				if (i < data.Amount && LookupHelpers.TryGet<LimitedItemSourceLightsView.ColourLookup, int, Color>(this.Colours, data.DisplayedType, out color))
				{
					base.RegisterDisposable<Material>(this.Lights[i].material).color = color;
				}
				else
				{
					base.RegisterDisposable<Material>(this.Lights[i].material).color = this.Default;
				}
			}
		}

		// Token: 0x040008AF RID: 2223
		[SerializeField]
		[Header("Configuration")]
		private List<LimitedItemSourceLightsView.ColourLookup> Colours = new List<LimitedItemSourceLightsView.ColourLookup>();

		// Token: 0x040008B0 RID: 2224
		[SerializeField]
		private Color Default;

		// Token: 0x040008B1 RID: 2225
		[SerializeField]
		[Header("References")]
		private List<MeshRenderer> Lights;

		// Token: 0x040008B2 RID: 2226
		[Header("State")]
		private LimitedItemSourceLightsView.ViewData Data;

		// Token: 0x02000337 RID: 823
		public class UpdateView : BurstIncrementalViewSystemBase<LimitedItemSourceLightsView.ViewData>
		{
			// Token: 0x1700002E RID: 46
			// (get) Token: 0x06000968 RID: 2408 RVA: 0x0001F055 File Offset: 0x0001D255
			protected override MessageType MessageType
			{
				get
				{
					return MessageType.SpecificViewUpdate;
				}
			}

			// Token: 0x06000969 RID: 2409 RVA: 0x00026610 File Offset: 0x00024810
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<LimitedItemSourceLightsView.ViewData>.BurstContext bctx)
			{
				LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass2_0);
				CS$<>8__locals1.bctx = bctx;
				ForEachLambdaJobDescription entities = base.Entities;
				LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600096B RID: 2411 RVA: 0x000266D0 File Offset: 0x000248D0
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = LimitedItemSourceLightsView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x0600096C RID: 2412 RVA: 0x00026720 File Offset: 0x00024920
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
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
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0600096D RID: 2413 RVA: 0x000267C6 File Offset: 0x000249C6
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000765$BurstDirectCall()
			{
				LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.Initialize();
			}

			// Token: 0x040008B3 RID: 2227
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x040008B4 RID: 2228
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x02000339 RID: 825
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000970 RID: 2416 RVA: 0x000267E4 File Offset: 0x000249E4
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CAppliance appliance, in CLinkedView linked_view, in CItemProvider provider)
				{
					LimitedItemSourceLightsView.ViewData viewData = new LimitedItemSourceLightsView.ViewData
					{
						DisplayedType = provider.ProvidedItem,
						Amount = ((provider.Maximum == 0) ? 99 : provider.Available)
					};
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x06000971 RID: 2417 RVA: 0x0002683D File Offset: 0x00024A3D
				public void ReadFromDisplayClass(ref LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x06000972 RID: 2418 RVA: 0x0002684B File Offset: 0x00024A4B
				public void WriteToDisplayClass(ref LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x06000973 RID: 2419 RVA: 0x0002685C File Offset: 0x00024A5C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000974 RID: 2420 RVA: 0x000268A0 File Offset: 0x00024AA0
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_appliance.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_provider.For(i));
					}
				}

				// Token: 0x06000975 RID: 2421 RVA: 0x00026931 File Offset: 0x00024B31
				public void ScheduleTimeInitialize(LimitedItemSourceLightsView.UpdateView componentSystem, ref LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000976 RID: 2422 RVA: 0x00026949 File Offset: 0x00024B49
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06000977 RID: 2423 RVA: 0x00026954 File Offset: 0x00024B54
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040008B6 RID: 2230
				public BurstIncrementalViewSystemBase<LimitedItemSourceLightsView.ViewData>.BurstContext bctx;

				// Token: 0x040008B7 RID: 2231
				private LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040008B8 RID: 2232
				[NativeDisableUnsafePtrRestriction]
				private unsafe LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040008B9 RID: 2233
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040008BA RID: 2234
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x0200033A RID: 826
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000978 RID: 2424 RVA: 0x00026978 File Offset: 0x00024B78
					public void ScheduleTimeInitialize(LimitedItemSourceLightsView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_provider.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000979 RID: 2425 RVA: 0x000269C8 File Offset: 0x00024BC8
					public LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040008BB RID: 2235
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040008BC RID: 2236
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040008BD RID: 2237
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

					// Token: 0x040008BE RID: 2238
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040008BF RID: 2239
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

					// Token: 0x0200033B RID: 827
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040008C0 RID: 2240
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040008C1 RID: 2241
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040008C2 RID: 2242
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;

						// Token: 0x040008C3 RID: 2243
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040008C4 RID: 2244
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;
					}
				}

				// Token: 0x0200033C RID: 828
				// (Invoke) Token: 0x0600097B RID: 2427
				public unsafe delegate void RunWithoutJobSystem_00000765$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x0200033D RID: 829
				internal static class RunWithoutJobSystem_00000765$BurstDirectCall
				{
					// Token: 0x0600097E RID: 2430 RVA: 0x00026A4E File Offset: 0x00024C4E
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.Pointer == 0)
						{
							LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.DeferredCompilation, methodof(LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.Pointer;
					}

					// Token: 0x0600097F RID: 2431 RVA: 0x00026A7C File Offset: 0x00024C7C
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06000980 RID: 2432 RVA: 0x00026A94 File Offset: 0x00024C94
					public unsafe static void Constructor()
					{
						LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06000981 RID: 2433 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x06000982 RID: 2434 RVA: 0x00026AA5 File Offset: 0x00024CA5
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000765$BurstDirectCall()
					{
						LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.Constructor();
					}

					// Token: 0x06000983 RID: 2435 RVA: 0x00026AAC File Offset: 0x00024CAC
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000765$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						LimitedItemSourceLightsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040008C5 RID: 2245
					private static IntPtr Pointer;

					// Token: 0x040008C6 RID: 2246
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x0200033E RID: 830
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<LimitedItemSourceLightsView.ViewData>
		{
			// Token: 0x06000984 RID: 2436 RVA: 0x00026ADF File Offset: 0x00024CDF
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<LimitedItemSourceLightsView>(false);
			}

			// Token: 0x06000985 RID: 2437 RVA: 0x00026AE8 File Offset: 0x00024CE8
			public bool IsChangedFrom(LimitedItemSourceLightsView.ViewData check)
			{
				return this.DisplayedType != check.DisplayedType || this.Amount != check.Amount;
			}

			// Token: 0x040008C7 RID: 2247
			[Key(0)]
			public int DisplayedType;

			// Token: 0x040008C8 RID: 2248
			[Key(1)]
			public int Amount;
		}

		// Token: 0x0200033F RID: 831
		[Serializable]
		public struct ColourLookup : IListLookup<int, Color>
		{
			// Token: 0x1700002F RID: 47
			// (get) Token: 0x06000986 RID: 2438 RVA: 0x00026B0B File Offset: 0x00024D0B
			public int Key
			{
				get
				{
					return this.Item.ID;
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x06000987 RID: 2439 RVA: 0x00026B18 File Offset: 0x00024D18
			public Color Value
			{
				get
				{
					return this.Color;
				}
			}

			// Token: 0x040008C9 RID: 2249
			public Item Item;

			// Token: 0x040008CA RID: 2250
			public Color Color;
		}
	}
}
