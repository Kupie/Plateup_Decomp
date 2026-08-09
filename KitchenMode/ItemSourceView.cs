using System;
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
	// Token: 0x02000327 RID: 807
	[Serializable]
	public class ItemSourceView : UpdatableObjectView<ItemSourceView.ViewData>
	{
		// Token: 0x0600092B RID: 2347 RVA: 0x00025A00 File Offset: 0x00023C00
		protected override void UpdateData(ItemSourceView.ViewData data)
		{
			if (this.Animator != null)
			{
				this.Animator.SetBool(ItemSourceView.ShouldOpen, data.IsGrabbed);
			}
			if (data.IconPrefab == 0)
			{
				return;
			}
			if (this.Renderer == null)
			{
				return;
			}
			this.Renderer.gameObject.SetActive(true);
			base.RegisterDisposable<Material>(this.Renderer.material).SetTexture(ItemSourceView.Image, PrefabSnapshot.GetSnapshot(GameData.Main.GetPrefab(data.IconPrefab), false));
		}

		// Token: 0x04000878 RID: 2168
		[SerializeField]
		[Header("References")]
		private MeshRenderer Renderer;

		// Token: 0x04000879 RID: 2169
		[SerializeField]
		private Animator Animator;

		// Token: 0x0400087A RID: 2170
		private static readonly int Image = Shader.PropertyToID("_Image");

		// Token: 0x0400087B RID: 2171
		private static readonly int ShouldOpen = Animator.StringToHash("ShouldOpen");

		// Token: 0x02000328 RID: 808
		public class UpdateItemSourceView : BurstIncrementalViewSystemBase<ItemSourceView.ViewData>
		{
			// Token: 0x1700002D RID: 45
			// (get) Token: 0x0600092E RID: 2350 RVA: 0x0001F055 File Offset: 0x0001D255
			protected override MessageType MessageType
			{
				get
				{
					return MessageType.SpecificViewUpdate;
				}
			}

			// Token: 0x0600092F RID: 2351 RVA: 0x00025AB4 File Offset: 0x00023CB4
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ItemSourceView.ViewData>.BurstContext bctx)
			{
				ItemSourceView.UpdateItemSourceView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass2_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
				ForEachLambdaJobDescription entities = base.Entities;
				ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities2 = base.Entities;
				ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 = default(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000931 RID: 2353 RVA: 0x00025C28 File Offset: 0x00023E28
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ItemSourceView.UpdateItemSourceView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
				this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery = ItemSourceView.UpdateItemSourceView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(this);
				ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem);
				ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob1");
			}

			// Token: 0x06000932 RID: 2354 RVA: 0x00025CB4 File Offset: 0x00023EB4
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CItemProvider>(),
					ComponentType.ReadOnly<CBeingGrabbed>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000933 RID: 2355 RVA: 0x00025D6C File Offset: 0x00023F6C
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
					ComponentType.ReadWrite<CBeingGrabbed>(),
					ComponentType.ReadWrite<CHeldAppliance>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000934 RID: 2356 RVA: 0x00025E22 File Offset: 0x00024022
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000745$BurstDirectCall()
			{
				ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.Initialize();
			}

			// Token: 0x06000935 RID: 2357 RVA: 0x00025E29 File Offset: 0x00024029
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1_RunWithoutJobSystem_0000074E$BurstDirectCall()
			{
				ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.Initialize();
			}

			// Token: 0x0400087C RID: 2172
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x0400087D RID: 2173
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x0400087E RID: 2174
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob1_entityQuery;

			// Token: 0x0400087F RID: 2175
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob1_profilerMarker;

			// Token: 0x0200032A RID: 810
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000939 RID: 2361 RVA: 0x00025E58 File Offset: 0x00024058
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CAppliance appliance, in CItemProvider provider, in CBeingGrabbed grabbed)
				{
					CAttemptingInteraction cattemptingInteraction;
					bool flag = this.ctx.Require<CAttemptingInteraction>(grabbed.Interactor, out cattemptingInteraction) && cattemptingInteraction.Result == InteractionResult.Performed;
					this.bctx.ProposeUpdate(linked_view, new ItemSourceView.ViewData
					{
						IsGrabbed = flag,
						IconPrefab = provider.ProvidedItem
					}, 0);
				}

				// Token: 0x0600093A RID: 2362 RVA: 0x00025EBE File Offset: 0x000240BE
				public void ReadFromDisplayClass(ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					this.ctx = displayClass.ctx;
					this.bctx = displayClass.bctx;
				}

				// Token: 0x0600093B RID: 2363 RVA: 0x00025ED8 File Offset: 0x000240D8
				public void WriteToDisplayClass(ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.ctx = this.ctx;
					displayClass.bctx = this.bctx;
				}

				// Token: 0x0600093C RID: 2364 RVA: 0x00025EF4 File Offset: 0x000240F4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600093D RID: 2365 RVA: 0x00025F38 File Offset: 0x00024138
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_appliance.For(i), runtimes.runtime_provider.For(i), runtimes.runtime_grabbed.For(i));
					}
				}

				// Token: 0x0600093E RID: 2366 RVA: 0x00025FD8 File Offset: 0x000241D8
				public void ScheduleTimeInitialize(ItemSourceView.UpdateItemSourceView componentSystem, ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600093F RID: 2367 RVA: 0x00025FF0 File Offset: 0x000241F0
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06000940 RID: 2368 RVA: 0x00025FFC File Offset: 0x000241FC
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000882 RID: 2178
				public EntityContext ctx;

				// Token: 0x04000883 RID: 2179
				public BurstIncrementalViewSystemBase<ItemSourceView.ViewData>.BurstContext bctx;

				// Token: 0x04000884 RID: 2180
				private ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000885 RID: 2181
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000886 RID: 2182
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04000887 RID: 2183
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x0200032B RID: 811
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000941 RID: 2369 RVA: 0x00026020 File Offset: 0x00024220
					public void ScheduleTimeInitialize(ItemSourceView.UpdateItemSourceView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_provider.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_grabbed.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000942 RID: 2370 RVA: 0x0002607C File Offset: 0x0002427C
					public ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_grabbed = this.forParameter_grabbed.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000888 RID: 2184
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000889 RID: 2185
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400088A RID: 2186
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400088B RID: 2187
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

					// Token: 0x0400088C RID: 2188
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

					// Token: 0x0400088D RID: 2189
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CBeingGrabbed> forParameter_grabbed;

					// Token: 0x0200032C RID: 812
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x0400088E RID: 2190
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400088F RID: 2191
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000890 RID: 2192
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000891 RID: 2193
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;

						// Token: 0x04000892 RID: 2194
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;

						// Token: 0x04000893 RID: 2195
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CBeingGrabbed>.Runtime runtime_grabbed;
					}
				}

				// Token: 0x0200032D RID: 813
				// (Invoke) Token: 0x06000944 RID: 2372
				public unsafe delegate void RunWithoutJobSystem_00000745$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x0200032E RID: 814
				internal static class RunWithoutJobSystem_00000745$BurstDirectCall
				{
					// Token: 0x06000947 RID: 2375 RVA: 0x00026117 File Offset: 0x00024317
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.Pointer == 0)
						{
							ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.DeferredCompilation, methodof(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.Pointer;
					}

					// Token: 0x06000948 RID: 2376 RVA: 0x00026144 File Offset: 0x00024344
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06000949 RID: 2377 RVA: 0x0002615C File Offset: 0x0002435C
					public unsafe static void Constructor()
					{
						ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x0600094A RID: 2378 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x0600094B RID: 2379 RVA: 0x0002616D File Offset: 0x0002436D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000745$BurstDirectCall()
					{
						ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.Constructor();
					}

					// Token: 0x0600094C RID: 2380 RVA: 0x00026174 File Offset: 0x00024374
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000745$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000894 RID: 2196
					private static IntPtr Pointer;

					// Token: 0x04000895 RID: 2197
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x0200032F RID: 815
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 : IJobChunk
			{
				// Token: 0x0600094D RID: 2381 RVA: 0x000261A8 File Offset: 0x000243A8
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CAppliance appliance, in CItemProvider provider)
				{
					this.bctx.ProposeUpdate(linked_view, new ItemSourceView.ViewData
					{
						IsGrabbed = false,
						IconPrefab = provider.ProvidedItem
					}, 0);
				}

				// Token: 0x0600094E RID: 2382 RVA: 0x000261EB File Offset: 0x000243EB
				public void ReadFromDisplayClass(ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x0600094F RID: 2383 RVA: 0x000261F9 File Offset: 0x000243F9
				public void WriteToDisplayClass(ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x06000950 RID: 2384 RVA: 0x00026208 File Offset: 0x00024408
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000951 RID: 2385 RVA: 0x0002624C File Offset: 0x0002444C
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_appliance.For(i), runtimes.runtime_provider.For(i));
					}
				}

				// Token: 0x06000952 RID: 2386 RVA: 0x000262DD File Offset: 0x000244DD
				public void ScheduleTimeInitialize(ItemSourceView.UpdateItemSourceView componentSystem, ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000953 RID: 2387 RVA: 0x000262F5 File Offset: 0x000244F5
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06000954 RID: 2388 RVA: 0x00026300 File Offset: 0x00024500
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000896 RID: 2198
				public BurstIncrementalViewSystemBase<ItemSourceView.ViewData>.BurstContext bctx;

				// Token: 0x04000897 RID: 2199
				private ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000898 RID: 2200
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000899 RID: 2201
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0400089A RID: 2202
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x02000330 RID: 816
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000955 RID: 2389 RVA: 0x00026324 File Offset: 0x00024524
					public void ScheduleTimeInitialize(ItemSourceView.UpdateItemSourceView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_provider.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000956 RID: 2390 RVA: 0x00026374 File Offset: 0x00024574
					public ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400089B RID: 2203
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400089C RID: 2204
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400089D RID: 2205
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400089E RID: 2206
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

					// Token: 0x0400089F RID: 2207
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

					// Token: 0x02000331 RID: 817
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040008A0 RID: 2208
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040008A1 RID: 2209
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040008A2 RID: 2210
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040008A3 RID: 2211
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;

						// Token: 0x040008A4 RID: 2212
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;
					}
				}

				// Token: 0x02000332 RID: 818
				// (Invoke) Token: 0x06000958 RID: 2392
				public unsafe delegate void RunWithoutJobSystem_0000074E$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x02000333 RID: 819
				internal static class RunWithoutJobSystem_0000074E$BurstDirectCall
				{
					// Token: 0x0600095B RID: 2395 RVA: 0x000263FA File Offset: 0x000245FA
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.Pointer == 0)
						{
							ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.DeferredCompilation, methodof(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.Pointer;
					}

					// Token: 0x0600095C RID: 2396 RVA: 0x00026428 File Offset: 0x00024628
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x0600095D RID: 2397 RVA: 0x00026440 File Offset: 0x00024640
					public unsafe static void Constructor()
					{
						ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x0600095E RID: 2398 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x0600095F RID: 2399 RVA: 0x00026451 File Offset: 0x00024651
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_0000074E$BurstDirectCall()
					{
						ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.Constructor();
					}

					// Token: 0x06000960 RID: 2400 RVA: 0x00026458 File Offset: 0x00024658
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_0000074E$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ItemSourceView.UpdateItemSourceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040008A5 RID: 2213
					private static IntPtr Pointer;

					// Token: 0x040008A6 RID: 2214
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x02000334 RID: 820
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ItemSourceView.ViewData>
		{
			// Token: 0x06000961 RID: 2401 RVA: 0x0002648B File Offset: 0x0002468B
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ItemSourceView>(false);
			}

			// Token: 0x06000962 RID: 2402 RVA: 0x00026494 File Offset: 0x00024694
			public bool IsChangedFrom(ItemSourceView.ViewData check)
			{
				return this.IconPrefab != check.IconPrefab || this.IsGrabbed != check.IsGrabbed;
			}

			// Token: 0x040008A7 RID: 2215
			[Key(0)]
			public bool IsGrabbed;

			// Token: 0x040008A8 RID: 2216
			[Key(1)]
			public int IconPrefab;
		}
	}
}
