using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KitchenData;
using MessagePack;
using TMPro;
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
	// Token: 0x020002B7 RID: 695
	[Serializable]
	public class ItemView : UpdatableObjectView<ItemView.ViewData>
	{
		// Token: 0x06000887 RID: 2183 RVA: 0x000237A7 File Offset: 0x000219A7
		public override void Initialise()
		{
			base.Initialise();
			base.gameObject.SetActive(false);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x000237BC File Offset: 0x000219BC
		protected override void UpdateData(ItemView.ViewData view_data)
		{
			ItemView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.DemoLock != null)
			{
				this.DemoLock.SetActive(view_data.IsDemoLocked);
				this.DemoLockText.gameObject.SetActive(false);
				this.DemoLockVisibilityCollider.enabled = view_data.IsDemoLocked;
			}
			Item item;
			if (!GameData.Main.TryGet<Item>(this.Data.ItemID, out item, false))
			{
				return;
			}
			if (this.Data.ItemID != data.ItemID)
			{
				if (this.PrefabContainer != null)
				{
					global::UnityEngine.Object.Destroy(this.PrefabContainer);
				}
				this.PrefabContainer = global::UnityEngine.Object.Instantiate<GameObject>(GameData.Main.GetPrefab(this.Data.ItemID), base.transform, true);
				this.PrefabContainer.transform.localPosition = Vector3.zero;
				this.PrefabContainer.transform.localRotation = Quaternion.identity;
				this.PrefabContainer.transform.localScale = Vector3.one;
				this.SpecificView = this.PrefabContainer.GetComponent<IItemSpecificView>();
				if (this.SideHighlighter != null)
				{
					this.SideHighlighter.SetActive(item.IsMergeableSide);
				}
				base.PurgeComponentCache();
			}
			if (this.ProcessIcons != null)
			{
				bool flag = !this.Data.UndergoingProcess && !this.Data.IsPartial;
				this.ProcessIcons.text = (flag ? Item.GetIconSet(item) : "");
			}
			IItemSpecificView specificView = this.SpecificView;
			if (specificView == null)
			{
				return;
			}
			specificView.PerformUpdate(this.Data.ItemID, this.Data.Components, false);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void SetPosition(UpdateViewPositionData pos)
		{
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00023970 File Offset: 0x00021B70
		private void OnTriggerEnter(Collider other)
		{
			if (other == null || !this.Data.IsDemoLocked)
			{
				return;
			}
			PlayerView component = other.gameObject.GetComponent<PlayerView>();
			if (component == null)
			{
				return;
			}
			if (!this.CollidingPlayers.Contains(component))
			{
				this.CollidingPlayers.Add(component);
			}
			this.DemoLockText.gameObject.SetActive(true);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000239D8 File Offset: 0x00021BD8
		private void OnTriggerExit(Collider other)
		{
			if (other == null || !this.Data.IsDemoLocked)
			{
				return;
			}
			PlayerView component = other.gameObject.GetComponent<PlayerView>();
			if (component == null)
			{
				return;
			}
			this.CollidingPlayers.Remove(component);
			this.DemoLockText.gameObject.SetActive(this.CollidingPlayers.Count != 0);
		}

		// Token: 0x0400074D RID: 1869
		[SerializeField]
		[Header("References")]
		private TextMeshPro ProcessIcons;

		// Token: 0x0400074E RID: 1870
		[SerializeField]
		private GameObject DemoLock;

		// Token: 0x0400074F RID: 1871
		[SerializeField]
		private TextMeshPro DemoLockText;

		// Token: 0x04000750 RID: 1872
		[SerializeField]
		private GameObject SideHighlighter;

		// Token: 0x04000751 RID: 1873
		[SerializeField]
		private BoxCollider DemoLockVisibilityCollider;

		// Token: 0x04000752 RID: 1874
		[Header("State")]
		private GameObject PrefabContainer;

		// Token: 0x04000753 RID: 1875
		private ItemView.ViewData Data;

		// Token: 0x04000754 RID: 1876
		private IItemSpecificView SpecificView;

		// Token: 0x04000755 RID: 1877
		private readonly List<PlayerView> CollidingPlayers = new List<PlayerView>();

		// Token: 0x020002B8 RID: 696
		public class UpdateItemView : BurstIncrementalViewSystemBase<ItemView.ViewData>
		{
			// Token: 0x0600088D RID: 2189 RVA: 0x00023A50 File Offset: 0x00021C50
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ItemView.ViewData>.BurstContext bctx)
			{
				ItemView.UpdateItemView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ItemView.UpdateItemView.<>c__DisplayClass0_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
				ForEachLambdaJobDescription entities = base.Entities;
				ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities2 = base.Entities;
				ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 = default(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600088F RID: 2191 RVA: 0x00023BC8 File Offset: 0x00021DC8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ItemView.UpdateItemView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
				this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery = ItemView.UpdateItemView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(this);
				ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem);
				ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob1");
			}

			// Token: 0x06000890 RID: 2192 RVA: 0x00023C54 File Offset: 0x00021E54
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CItem>()
				};
				entityQueryDesc.None = new ComponentType[]
				{
					ComponentType.ReadWrite<CDemoLock>(),
					ComponentType.ReadWrite<CItemUndergoingProcess>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000891 RID: 2193 RVA: 0x00023CFC File Offset: 0x00021EFC
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CItem>()
				};
				entityQueryDesc.Any = new ComponentType[]
				{
					ComponentType.ReadWrite<CDemoLock>(),
					ComponentType.ReadWrite<CItemUndergoingProcess>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000892 RID: 2194 RVA: 0x00023DA2 File Offset: 0x00021FA2
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_000007C3$BurstDirectCall()
			{
				ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.Initialize();
			}

			// Token: 0x06000893 RID: 2195 RVA: 0x00023DA9 File Offset: 0x00021FA9
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1_RunWithoutJobSystem_000007CC$BurstDirectCall()
			{
				ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.Initialize();
			}

			// Token: 0x04000756 RID: 1878
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x04000757 RID: 1879
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x04000758 RID: 1880
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob1_entityQuery;

			// Token: 0x04000759 RID: 1881
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob1_profilerMarker;

			// Token: 0x020002BA RID: 698
			[BurstCompile]
			[NoAlias]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000897 RID: 2199 RVA: 0x00023DD8 File Offset: 0x00021FD8
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CItem item, in CLinkedView linked_view)
				{
					this.bctx.ProposeUpdate(linked_view, new ItemView.ViewData
					{
						ItemID = item.ID,
						Components = item.Items,
						IsDemoLocked = false,
						UndergoingProcess = false,
						IsPartial = (item.IsGroup && item.IsPartial)
					}, 0);
				}

				// Token: 0x06000898 RID: 2200 RVA: 0x00023E48 File Offset: 0x00022048
				public void ReadFromDisplayClass(ref ItemView.UpdateItemView.<>c__DisplayClass0_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x06000899 RID: 2201 RVA: 0x00023E56 File Offset: 0x00022056
				public void WriteToDisplayClass(ref ItemView.UpdateItemView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x0600089A RID: 2202 RVA: 0x00023E64 File Offset: 0x00022064
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600089B RID: 2203 RVA: 0x00023EA8 File Offset: 0x000220A8
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_item.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x0600089C RID: 2204 RVA: 0x00023F2A File Offset: 0x0002212A
				public void ScheduleTimeInitialize(ItemView.UpdateItemView componentSystem, ref ItemView.UpdateItemView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600089D RID: 2205 RVA: 0x00023F42 File Offset: 0x00022142
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x0600089E RID: 2206 RVA: 0x00023F4C File Offset: 0x0002214C
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400075C RID: 1884
				public BurstIncrementalViewSystemBase<ItemView.ViewData>.BurstContext bctx;

				// Token: 0x0400075D RID: 1885
				private ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400075E RID: 1886
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400075F RID: 1887
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04000760 RID: 1888
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002BB RID: 699
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600089F RID: 2207 RVA: 0x00023F6D File Offset: 0x0002216D
					public void ScheduleTimeInitialize(ItemView.UpdateItemView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060008A0 RID: 2208 RVA: 0x00023FA4 File Offset: 0x000221A4
					public ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000761 RID: 1889
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000762 RID: 1890
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000763 RID: 1891
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item;

					// Token: 0x04000764 RID: 1892
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020002BC RID: 700
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04000765 RID: 1893
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000766 RID: 1894
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000767 RID: 1895
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item;

						// Token: 0x04000768 RID: 1896
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}

				// Token: 0x020002BD RID: 701
				// (Invoke) Token: 0x060008A2 RID: 2210
				public unsafe delegate void RunWithoutJobSystem_000007C3$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002BE RID: 702
				internal static class RunWithoutJobSystem_000007C3$BurstDirectCall
				{
					// Token: 0x060008A5 RID: 2213 RVA: 0x00024015 File Offset: 0x00022215
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.Pointer == 0)
						{
							ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.DeferredCompilation, methodof(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.Pointer;
					}

					// Token: 0x060008A6 RID: 2214 RVA: 0x00024044 File Offset: 0x00022244
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060008A7 RID: 2215 RVA: 0x0002405C File Offset: 0x0002225C
					public unsafe static void Constructor()
					{
						ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060008A8 RID: 2216 RVA: 0x000034D0 File Offset: 0x000016D0
					public static void Initialize()
					{
					}

					// Token: 0x060008A9 RID: 2217 RVA: 0x0002406D File Offset: 0x0002226D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_000007C3$BurstDirectCall()
					{
						ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.Constructor();
					}

					// Token: 0x060008AA RID: 2218 RVA: 0x00024074 File Offset: 0x00022274
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000007C3$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000769 RID: 1897
					private static IntPtr Pointer;

					// Token: 0x0400076A RID: 1898
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020002BF RID: 703
			[BurstCompile]
			[DOTSCompilerGenerated]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 : IJobChunk
			{
				// Token: 0x060008AB RID: 2219 RVA: 0x000240A8 File Offset: 0x000222A8
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CItem item, in CLinkedView linked_view)
				{
					this.bctx.ProposeUpdate(linked_view, new ItemView.ViewData
					{
						ItemID = item.ID,
						Components = item.Items,
						IsDemoLocked = this.ctx.Has<CDemoLock>(entity),
						UndergoingProcess = this.ctx.Has<CItemUndergoingProcess>(entity),
						IsPartial = (item.IsGroup && item.IsPartial)
					}, 0);
				}

				// Token: 0x060008AC RID: 2220 RVA: 0x0002412E File Offset: 0x0002232E
				public void ReadFromDisplayClass(ref ItemView.UpdateItemView.<>c__DisplayClass0_0 displayClass)
				{
					this.bctx = displayClass.bctx;
					this.ctx = displayClass.ctx;
				}

				// Token: 0x060008AD RID: 2221 RVA: 0x00024148 File Offset: 0x00022348
				public void WriteToDisplayClass(ref ItemView.UpdateItemView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.bctx = this.bctx;
					displayClass.ctx = this.ctx;
				}

				// Token: 0x060008AE RID: 2222 RVA: 0x00024164 File Offset: 0x00022364
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060008AF RID: 2223 RVA: 0x000241A8 File Offset: 0x000223A8
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_item.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060008B0 RID: 2224 RVA: 0x0002422A File Offset: 0x0002242A
				public void ScheduleTimeInitialize(ItemView.UpdateItemView componentSystem, ref ItemView.UpdateItemView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060008B1 RID: 2225 RVA: 0x00024242 File Offset: 0x00022442
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060008B2 RID: 2226 RVA: 0x0002424C File Offset: 0x0002244C
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400076B RID: 1899
				public BurstIncrementalViewSystemBase<ItemView.ViewData>.BurstContext bctx;

				// Token: 0x0400076C RID: 1900
				public EntityContext ctx;

				// Token: 0x0400076D RID: 1901
				private ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400076E RID: 1902
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400076F RID: 1903
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04000770 RID: 1904
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002C0 RID: 704
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060008B3 RID: 2227 RVA: 0x0002426D File Offset: 0x0002246D
					public void ScheduleTimeInitialize(ItemView.UpdateItemView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060008B4 RID: 2228 RVA: 0x000242A4 File Offset: 0x000224A4
					public ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000771 RID: 1905
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000772 RID: 1906
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000773 RID: 1907
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item;

					// Token: 0x04000774 RID: 1908
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020002C1 RID: 705
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04000775 RID: 1909
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000776 RID: 1910
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000777 RID: 1911
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item;

						// Token: 0x04000778 RID: 1912
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}

				// Token: 0x020002C2 RID: 706
				// (Invoke) Token: 0x060008B6 RID: 2230
				public unsafe delegate void RunWithoutJobSystem_000007CC$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002C3 RID: 707
				internal static class RunWithoutJobSystem_000007CC$BurstDirectCall
				{
					// Token: 0x060008B9 RID: 2233 RVA: 0x00024315 File Offset: 0x00022515
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.Pointer == 0)
						{
							ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.DeferredCompilation, methodof(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.Pointer;
					}

					// Token: 0x060008BA RID: 2234 RVA: 0x00024344 File Offset: 0x00022544
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060008BB RID: 2235 RVA: 0x0002435C File Offset: 0x0002255C
					public unsafe static void Constructor()
					{
						ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060008BC RID: 2236 RVA: 0x000034D0 File Offset: 0x000016D0
					public static void Initialize()
					{
					}

					// Token: 0x060008BD RID: 2237 RVA: 0x0002436D File Offset: 0x0002256D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_000007CC$BurstDirectCall()
					{
						ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.Constructor();
					}

					// Token: 0x060008BE RID: 2238 RVA: 0x00024374 File Offset: 0x00022574
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000007CC$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ItemView.UpdateItemView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000779 RID: 1913
					private static IntPtr Pointer;

					// Token: 0x0400077A RID: 1914
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020002C4 RID: 708
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ItemView.ViewData>
		{
			// Token: 0x060008BF RID: 2239 RVA: 0x000243A8 File Offset: 0x000225A8
			public bool IsChangedFrom(ItemView.ViewData check)
			{
				if (this.ItemID != check.ItemID)
				{
					return true;
				}
				if (this.IsDemoLocked != check.IsDemoLocked)
				{
					return true;
				}
				if (this.UndergoingProcess != check.UndergoingProcess)
				{
					return true;
				}
				if (this.IsPartial != check.IsPartial)
				{
					return true;
				}
				if (this.Components.Count != check.Components.Count)
				{
					return true;
				}
				for (int i = 0; i < this.Components.Count; i++)
				{
					if (this.Components[i] != check.Components[i])
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0400077B RID: 1915
			[Key(0)]
			public int ItemID;

			// Token: 0x0400077C RID: 1916
			[Key(1)]
			public ItemList Components;

			// Token: 0x0400077D RID: 1917
			[Key(2)]
			public bool IsDemoLocked;

			// Token: 0x0400077E RID: 1918
			[Key(3)]
			public bool UndergoingProcess;

			// Token: 0x0400077F RID: 1919
			[Key(4)]
			public bool IsPartial;
		}
	}
}
