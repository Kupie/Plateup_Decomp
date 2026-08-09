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
	// Token: 0x0200069D RID: 1693
	[Serializable]
	public class RemoveLayoutDoorsView : UpdatableObjectView<RemoveLayoutDoorsView.ViewData>
	{
		// Token: 0x0600132A RID: 4906 RVA: 0x0005275D File Offset: 0x0005095D
		protected override void UpdateData(RemoveLayoutDoorsView.ViewData view_data)
		{
			if (this.LayoutView != null && this.LayoutView.Builder != null)
			{
				this.LayoutView.Builder.SetDoorRemoveSet(view_data.DoorRemovers);
			}
		}

		// Token: 0x040012F8 RID: 4856
		[SerializeField]
		[Header("References")]
		private LayoutView LayoutView;

		// Token: 0x0200069E RID: 1694
		public class UpdateView : IncrementalViewSystemBase<RemoveLayoutDoorsView.ViewData>
		{
			// Token: 0x0600132C RID: 4908 RVA: 0x00052798 File Offset: 0x00050998
			protected override void Initialise()
			{
				base.Initialise();
				this.Appliances = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
				{
					typeof(CAppliance),
					typeof(CPosition)
				}).None(new ComponentType[]
				{
					typeof(CApplianceGhost),
					typeof(CApplianceChair),
					typeof(CDoesNotOccupy),
					typeof(CShopEntity)
				}) });
				this.Layouts = base.GetEntityQuery(new ComponentType[]
				{
					typeof(CLayoutView),
					typeof(CLinkedView)
				});
			}

			// Token: 0x0600132D RID: 4909 RVA: 0x000528A4 File Offset: 0x00050AA4
			protected override void OnUpdate()
			{
				RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass3_0 CS$<>8__locals1 = default(RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass3_0);
				if (!base.Has<SLayout>())
				{
					return;
				}
				NativeArray<CLinkedView> nativeArray = this.Layouts.ToComponentDataArray<CLinkedView>(Allocator.Temp);
				CS$<>8__locals1.appliances_pos = this.Appliances.ToComponentDataArray<CPosition>(Allocator.Temp);
				CS$<>8__locals1.appliances_app = this.Appliances.ToComponentDataArray<CAppliance>(Allocator.Temp);
				CS$<>8__locals1.tiles = base.Tiles;
				CS$<>8__locals1.remover_locations = new NativeHashSet<IntVector3>(base.Tiles.Length, Allocator.Temp);
				CS$<>8__locals1.removers = new NativeList<Vector3>(base.Tiles.Length, Allocator.Temp);
				CS$<>8__locals1.has_created_removers = false;
				ForEachLambdaJobDescription entities = base.Entities;
				RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				if (!CS$<>8__locals1.has_created_removers)
				{
					return;
				}
				List<Vector3> list = new List<Vector3>(CS$<>8__locals1.removers.Length);
				foreach (Vector3 vector in CS$<>8__locals1.removers)
				{
					list.Add(vector);
				}
				foreach (CLinkedView clinkedView in nativeArray)
				{
					this.SendUpdate(clinkedView, new RemoveLayoutDoorsView.ViewData
					{
						DoorRemovers = list
					}, MessageType.ViewUpdate, 0);
				}
			}

			// Token: 0x0600132F RID: 4911 RVA: 0x00052B30 File Offset: 0x00050D30
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = RemoveLayoutDoorsView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06001330 RID: 4912 RVA: 0x00052B80 File Offset: 0x00050D80
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadWrite<CLinkedView>(),
					ComponentType.ReadOnly<CLayoutView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06001331 RID: 4913 RVA: 0x00052BF3 File Offset: 0x00050DF3
			public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000F91$BurstDirectCall()
			{
				RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.Initialize();
			}

			// Token: 0x040012F9 RID: 4857
			private EntityQuery Appliances;

			// Token: 0x040012FA RID: 4858
			private EntityQuery Layouts;

			// Token: 0x040012FB RID: 4859
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040012FC RID: 4860
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020006A0 RID: 1696
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06001334 RID: 4916 RVA: 0x00052C10 File Offset: 0x00050E10
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CLinkedView linked_view, in CLayoutView layout)
				{
					if (!this.has_created_removers)
					{
						this.has_created_removers = true;
						for (int i = 0; i < this.appliances_app.Length; i++)
						{
							ref CAppliance ptr = this.appliances_app[i];
							CPosition cposition = this.appliances_pos[i];
							if (ptr.Layer == OccupancyLayer.Default)
							{
								this.remover_locations.Add(cposition);
							}
						}
						foreach (CLayoutRoomTile clayoutRoomTile in this.tiles)
						{
							if (clayoutRoomTile.HasFeature && this.remover_locations.Contains(clayoutRoomTile.Position))
							{
								this.removers.Add(in clayoutRoomTile.Position);
							}
						}
					}
				}

				// Token: 0x06001335 RID: 4917 RVA: 0x00052CE8 File Offset: 0x00050EE8
				public void ReadFromDisplayClass(ref RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass3_0 displayClass)
				{
					this.has_created_removers = displayClass.has_created_removers;
					this.appliances_app = displayClass.appliances_app;
					this.appliances_pos = displayClass.appliances_pos;
					this.remover_locations = displayClass.remover_locations;
					this.tiles = displayClass.tiles;
					this.removers = displayClass.removers;
				}

				// Token: 0x06001336 RID: 4918 RVA: 0x00052D40 File Offset: 0x00050F40
				public void WriteToDisplayClass(ref RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass3_0 displayClass)
				{
					displayClass.has_created_removers = this.has_created_removers;
					displayClass.appliances_app = this.appliances_app;
					displayClass.appliances_pos = this.appliances_pos;
					displayClass.remover_locations = this.remover_locations;
					displayClass.tiles = this.tiles;
					displayClass.removers = this.removers;
				}

				// Token: 0x06001337 RID: 4919 RVA: 0x00052D98 File Offset: 0x00050F98
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06001338 RID: 4920 RVA: 0x00052DDC File Offset: 0x00050FDC
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_layout.For(i));
					}
				}

				// Token: 0x06001339 RID: 4921 RVA: 0x00052E5E File Offset: 0x0005105E
				public void ScheduleTimeInitialize(RemoveLayoutDoorsView.UpdateView componentSystem, ref RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass3_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600133A RID: 4922 RVA: 0x00052E76 File Offset: 0x00051076
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x0600133B RID: 4923 RVA: 0x00052E80 File Offset: 0x00051080
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04001303 RID: 4867
				public bool has_created_removers;

				// Token: 0x04001304 RID: 4868
				public NativeArray<CAppliance> appliances_app;

				// Token: 0x04001305 RID: 4869
				public NativeArray<CPosition> appliances_pos;

				// Token: 0x04001306 RID: 4870
				public NativeHashSet<IntVector3> remover_locations;

				// Token: 0x04001307 RID: 4871
				public DynamicBuffer<CLayoutRoomTile> tiles;

				// Token: 0x04001308 RID: 4872
				public NativeList<Vector3> removers;

				// Token: 0x04001309 RID: 4873
				private RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400130A RID: 4874
				[NativeDisableUnsafePtrRestriction]
				private unsafe RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400130B RID: 4875
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0400130C RID: 4876
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020006A1 RID: 1697
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600133C RID: 4924 RVA: 0x00052EA1 File Offset: 0x000510A1
					public void ScheduleTimeInitialize(RemoveLayoutDoorsView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_layout.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600133D RID: 4925 RVA: 0x00052ED8 File Offset: 0x000510D8
					public RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_layout = this.forParameter_layout.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400130D RID: 4877
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400130E RID: 4878
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400130F RID: 4879
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04001310 RID: 4880
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLayoutView> forParameter_layout;

					// Token: 0x020006A2 RID: 1698
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04001311 RID: 4881
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04001312 RID: 4882
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04001313 RID: 4883
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04001314 RID: 4884
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLayoutView>.Runtime runtime_layout;
					}
				}

				// Token: 0x020006A3 RID: 1699
				// (Invoke) Token: 0x0600133F RID: 4927
				public unsafe delegate void RunWithoutJobSystem_00000F91$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020006A4 RID: 1700
				internal static class RunWithoutJobSystem_00000F91$BurstDirectCall
				{
					// Token: 0x06001342 RID: 4930 RVA: 0x00052F49 File Offset: 0x00051149
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.Pointer == 0)
						{
							RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.DeferredCompilation, methodof(RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.Pointer;
					}

					// Token: 0x06001343 RID: 4931 RVA: 0x00052F78 File Offset: 0x00051178
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06001344 RID: 4932 RVA: 0x00052F90 File Offset: 0x00051190
					public unsafe static void Constructor()
					{
						RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06001345 RID: 4933 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x06001346 RID: 4934 RVA: 0x00052FA1 File Offset: 0x000511A1
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000F91$BurstDirectCall()
					{
						RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.Constructor();
					}

					// Token: 0x06001347 RID: 4935 RVA: 0x00052FA8 File Offset: 0x000511A8
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000F91$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						RemoveLayoutDoorsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04001315 RID: 4885
					private static IntPtr Pointer;

					// Token: 0x04001316 RID: 4886
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020006A5 RID: 1701
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<RemoveLayoutDoorsView.ViewData>
		{
			// Token: 0x06001348 RID: 4936 RVA: 0x00052FDB File Offset: 0x000511DB
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<RemoveLayoutDoorsView>(false);
			}

			// Token: 0x06001349 RID: 4937 RVA: 0x00052FE4 File Offset: 0x000511E4
			public bool IsChangedFrom(RemoveLayoutDoorsView.ViewData check)
			{
				return !this.DoorRemovers.IsEqual(check.DoorRemovers);
			}

			// Token: 0x04001317 RID: 4887
			[Key(0)]
			public List<Vector3> DoorRemovers;
		}
	}
}
