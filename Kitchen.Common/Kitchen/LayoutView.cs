using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Kitchen.Layouts;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AI;

namespace Kitchen
{
	// Token: 0x02000311 RID: 785
	[Serializable]
	public class LayoutView : UpdatableObjectView<LayoutView.InitialViewData>
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x000298DC File Offset: 0x00027ADC
		private Vector3 NavMeshSurfaceCentre
		{
			get
			{
				return new Vector3(-10f, 0f, 0f);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x000298F2 File Offset: 0x00027AF2
		private Vector3 NavMeshSurfaceSize
		{
			get
			{
				return new Vector3(40f, 0.01f, 20f);
			}
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00029908 File Offset: 0x00027B08
		public void UpdateNavmesh()
		{
			foreach (NavMeshSurface navMeshSurface in this.Surfaces)
			{
				navMeshSurface.BuildNavMesh();
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00029958 File Offset: 0x00027B58
		public override void Initialise()
		{
			base.Initialise();
			NavMeshSurface navMeshSurface = base.gameObject.AddComponent<NavMeshSurface>();
			navMeshSurface.collectObjects = CollectObjects.Children;
			navMeshSurface.layerMask = LayerMask.GetMask(new string[] { "Statics", "NavMesh Level Geometry" });
			navMeshSurface.tileSize = 32;
			navMeshSurface.overrideTileSize = true;
			navMeshSurface.voxelSize = 0.075f;
			navMeshSurface.overrideVoxelSize = true;
			navMeshSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
			this.Surfaces.Add(navMeshSurface);
			BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
			boxCollider.center = this.NavMeshSurfaceCentre;
			boxCollider.size = this.NavMeshSurfaceSize;
			base.gameObject.SetLayer(LayerMask.NameToLayer("NavMesh Level Geometry"));
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00029A10 File Offset: 0x00027C10
		protected GameObject CreateExteriorNavSurface(Vector3 centre, Vector3 size)
		{
			GameObject gameObject = new GameObject("NavSurface");
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.Reset();
			gameObject.transform.localPosition = centre;
			NavMeshSurface navMeshSurface = gameObject.AddComponent<NavMeshSurface>();
			navMeshSurface.collectObjects = CollectObjects.Children;
			navMeshSurface.layerMask = LayerMask.GetMask(new string[] { "NavMesh Exterior Geometry" });
			navMeshSurface.tileSize = 256;
			navMeshSurface.overrideTileSize = true;
			navMeshSurface.voxelSize = 0.1f;
			navMeshSurface.overrideVoxelSize = true;
			navMeshSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
			this.Surfaces.Add(navMeshSurface);
			gameObject.AddComponent<BoxCollider>().size = size;
			gameObject.SetLayer(LayerMask.NameToLayer("NavMesh Exterior Geometry"));
			return gameObject;
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00029AD0 File Offset: 0x00027CD0
		protected override void UpdateData(LayoutView.InitialViewData view_data)
		{
			if (this.IsInitialised)
			{
				return;
			}
			this.IsInitialised = true;
			this.Builder = new LayoutBuilder(view_data.Floorplan, this.Prefabs, base.transform);
			LayoutMapGenerator.GenerateFor(view_data.Floorplan, true);
			this.Builder.Build();
			this.UpdateNavmesh();
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00029B28 File Offset: 0x00027D28
		protected override void OnDestroy()
		{
			base.OnDestroy();
			this.Builder.Dispose();
		}

		// Token: 0x04000841 RID: 2113
		[SerializeField]
		[Header("References")]
		private LayoutPrefabSet Prefabs;

		// Token: 0x04000842 RID: 2114
		[Header("State")]
		public LayoutBuilder Builder;

		// Token: 0x04000843 RID: 2115
		public bool IsInitialised;

		// Token: 0x04000844 RID: 2116
		private List<NavMeshSurface> Surfaces = new List<NavMeshSurface>();

		// Token: 0x02000312 RID: 786
		[Serializable]
		public class UpdateView : ViewSystemBase
		{
			// Token: 0x0600097C RID: 2428 RVA: 0x00029B4E File Offset: 0x00027D4E
			protected override void Initialise()
			{
				base.Initialise();
				this.Blueprint = LayoutBlueprint.New;
			}

			// Token: 0x0600097D RID: 2429 RVA: 0x00029B64 File Offset: 0x00027D64
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000980 RID: 2432 RVA: 0x00029C43 File Offset: 0x00027E43
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = LayoutView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000981 RID: 2433 RVA: 0x00029C78 File Offset: 0x00027E78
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

			// Token: 0x04000845 RID: 2117
			private LayoutBlueprint Blueprint;

			// Token: 0x04000846 RID: 2118
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000847 RID: 2119
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000313 RID: 787
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000982 RID: 2434 RVA: 0x00029CEB File Offset: 0x00027EEB
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CLinkedView linked_view, [In] ref CLayoutView layout)
				{
					this.hostInstance.<OnUpdate>b__2_0(entity, entityInQueryIndex, ref linked_view, in layout);
				}

				// Token: 0x06000983 RID: 2435 RVA: 0x00029D08 File Offset: 0x00027F08
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000984 RID: 2436 RVA: 0x00029D4C File Offset: 0x00027F4C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_layout.For(i));
					}
				}

				// Token: 0x06000985 RID: 2437 RVA: 0x00029DCE File Offset: 0x00027FCE
				public void ScheduleTimeInitialize(LayoutView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000986 RID: 2438 RVA: 0x00029DE8 File Offset: 0x00027FE8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000848 RID: 2120
				public LayoutView.UpdateView hostInstance;

				// Token: 0x04000849 RID: 2121
				private LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400084A RID: 2122
				[NativeDisableUnsafePtrRestriction]
				private unsafe LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400084B RID: 2123
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000314 RID: 788
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000987 RID: 2439 RVA: 0x00029E09 File Offset: 0x00028009
					public void ScheduleTimeInitialize(LayoutView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_layout.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000988 RID: 2440 RVA: 0x00029E40 File Offset: 0x00028040
					public LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new LayoutView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_layout = this.forParameter_layout.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400084C RID: 2124
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400084D RID: 2125
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400084E RID: 2126
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400084F RID: 2127
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLayoutView> forParameter_layout;

					// Token: 0x02000315 RID: 789
					public struct Runtimes
					{
						// Token: 0x04000850 RID: 2128
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000851 RID: 2129
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000852 RID: 2130
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000853 RID: 2131
						public LambdaParameterValueProvider_IComponentData<CLayoutView>.Runtime runtime_layout;
					}
				}
			}
		}

		// Token: 0x02000316 RID: 790
		[MessagePackObject(false)]
		[Serializable]
		public struct InitialViewData : IViewData, IViewResponseData
		{
			// Token: 0x04000854 RID: 2132
			[Key(0)]
			public LayoutBlueprint Floorplan;
		}
	}
}
