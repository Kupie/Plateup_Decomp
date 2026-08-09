using System;
using System.Runtime.InteropServices;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000309 RID: 777
	[Serializable]
	public class GhostChairView : UpdatableObjectView<GhostChairView.ViewData>
	{
		// Token: 0x060008D7 RID: 2263 RVA: 0x00024294 File Offset: 0x00022494
		protected override void UpdateData(GhostChairView.ViewData view_data)
		{
			if (this.Renderers == null)
			{
				this.Renderers = this.Container.GetComponentsInChildren<Renderer>();
			}
			Renderer[] renderers = this.Renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].sharedMaterial = (view_data.IsDisabled ? this.InactiveMaterial : (view_data.IsPathable ? this.ActiveMaterial : this.NonPathableMaterial));
			}
			if (this.ColourblindIcon)
			{
				this.ColourblindIcon.text = (view_data.IsDisabled ? "<sprite name=\"path_disable\">" : (view_data.IsPathable ? "<sprite name=\"path_succeed\">" : "<sprite name=\"path_fail\">"));
			}
		}

		// Token: 0x0400080F RID: 2063
		[Header("References")]
		[SerializeField]
		private Transform Container;

		// Token: 0x04000810 RID: 2064
		[SerializeField]
		private Material ActiveMaterial;

		// Token: 0x04000811 RID: 2065
		[SerializeField]
		private Material InactiveMaterial;

		// Token: 0x04000812 RID: 2066
		[SerializeField]
		private Material NonPathableMaterial;

		// Token: 0x04000813 RID: 2067
		[SerializeField]
		private TextMeshPro ColourblindIcon;

		// Token: 0x04000814 RID: 2068
		[Header("State")]
		private Renderer[] Renderers;

		// Token: 0x0200030A RID: 778
		public class UpdateView : IncrementalViewSystemBase<GhostChairView.ViewData>
		{
			// Token: 0x060008D9 RID: 2265 RVA: 0x00024340 File Offset: 0x00022540
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060008DC RID: 2268 RVA: 0x00024409 File Offset: 0x00022609
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = GhostChairView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060008DD RID: 2269 RVA: 0x00024440 File Offset: 0x00022640
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CApplianceGhostChair>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000815 RID: 2069
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000816 RID: 2070
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200030B RID: 779
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060008DE RID: 2270 RVA: 0x000244B3 File Offset: 0x000226B3
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CApplianceGhostChair chair)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in chair);
				}

				// Token: 0x060008DF RID: 2271 RVA: 0x000244D0 File Offset: 0x000226D0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060008E0 RID: 2272 RVA: 0x00024514 File Offset: 0x00022714
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_chair.For(i));
					}
				}

				// Token: 0x060008E1 RID: 2273 RVA: 0x00024596 File Offset: 0x00022796
				public void ScheduleTimeInitialize(GhostChairView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060008E2 RID: 2274 RVA: 0x000245B0 File Offset: 0x000227B0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000817 RID: 2071
				public GhostChairView.UpdateView hostInstance;

				// Token: 0x04000818 RID: 2072
				private GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000819 RID: 2073
				[NativeDisableUnsafePtrRestriction]
				private unsafe GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400081A RID: 2074
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200030C RID: 780
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060008E3 RID: 2275 RVA: 0x000245D1 File Offset: 0x000227D1
					public void ScheduleTimeInitialize(GhostChairView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_chair.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060008E4 RID: 2276 RVA: 0x00024608 File Offset: 0x00022808
					public GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new GhostChairView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_chair = this.forParameter_chair.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400081B RID: 2075
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400081C RID: 2076
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400081D RID: 2077
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400081E RID: 2078
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplianceGhostChair> forParameter_chair;

					// Token: 0x0200030D RID: 781
					public struct Runtimes
					{
						// Token: 0x0400081F RID: 2079
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000820 RID: 2080
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000821 RID: 2081
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000822 RID: 2082
						public LambdaParameterValueProvider_IComponentData<CApplianceGhostChair>.Runtime runtime_chair;
					}
				}
			}
		}

		// Token: 0x0200030E RID: 782
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<GhostChairView.ViewData>
		{
			// Token: 0x060008E5 RID: 2277 RVA: 0x00024679 File Offset: 0x00022879
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<GhostChairView>(false);
			}

			// Token: 0x060008E6 RID: 2278 RVA: 0x00024682 File Offset: 0x00022882
			public bool IsChangedFrom(GhostChairView.ViewData check)
			{
				return this.IsDisabled != check.IsDisabled || this.IsPathable != check.IsPathable;
			}

			// Token: 0x04000823 RID: 2083
			[Key(0)]
			public bool IsDisabled;

			// Token: 0x04000824 RID: 2084
			[Key(1)]
			public bool IsPathable;
		}
	}
}
