using System;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000359 RID: 857
	[Serializable]
	public class OutfitSelectorView : UpdatableObjectView<OutfitSelectorView.ViewData>
	{
		// Token: 0x06000A15 RID: 2581 RVA: 0x0002CB4C File Offset: 0x0002AD4C
		protected override void UpdateData(OutfitSelectorView.ViewData view_data)
		{
			if (this.PlayerCosmeticSubview != null)
			{
				this.PlayerCosmeticSubview.UpdateData(new PlayerCosmeticSubview.ViewData
				{
					Cosmetics = view_data.Outfit
				});
			}
			if (this.Renderer != null)
			{
				base.RegisterDisposable<Material>(this.Renderer.material).SetColor(OutfitSelectorView.Color0, view_data.PlayerColour);
			}
		}

		// Token: 0x04000915 RID: 2325
		[SerializeField]
		[Header("References")]
		private Renderer Renderer;

		// Token: 0x04000916 RID: 2326
		[SerializeField]
		private PlayerCosmeticSubview PlayerCosmeticSubview;

		// Token: 0x04000917 RID: 2327
		private static readonly int Color0 = Shader.PropertyToID("_Color0");

		// Token: 0x0200035A RID: 858
		public class UpdateView : IncrementalViewSystemBase<OutfitSelectorView.ViewData>
		{
			// Token: 0x06000A18 RID: 2584 RVA: 0x0002CBD8 File Offset: 0x0002ADD8
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000A1B RID: 2587 RVA: 0x0002CCEC File Offset: 0x0002AEEC
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = OutfitSelectorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000A1C RID: 2588 RVA: 0x0002CD24 File Offset: 0x0002AF24
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCosmeticSelector>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000918 RID: 2328
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000919 RID: 2329
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200035B RID: 859
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000A1D RID: 2589 RVA: 0x0002CD97 File Offset: 0x0002AF97
				public void OriginalLambdaBody(Entity entity, [In] ref CLinkedView linked_view, [In] ref CCosmeticSelector selector)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, in linked_view, in selector);
				}

				// Token: 0x06000A1E RID: 2590 RVA: 0x0002CDB0 File Offset: 0x0002AFB0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000A1F RID: 2591 RVA: 0x0002CDF4 File Offset: 0x0002AFF4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_selector.For(i));
					}
				}

				// Token: 0x06000A20 RID: 2592 RVA: 0x0002CE67 File Offset: 0x0002B067
				public void ScheduleTimeInitialize(OutfitSelectorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000A21 RID: 2593 RVA: 0x0002CE80 File Offset: 0x0002B080
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400091A RID: 2330
				public OutfitSelectorView.UpdateView hostInstance;

				// Token: 0x0400091B RID: 2331
				private OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400091C RID: 2332
				[NativeDisableUnsafePtrRestriction]
				private unsafe OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400091D RID: 2333
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200035C RID: 860
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000A22 RID: 2594 RVA: 0x0002CEA1 File Offset: 0x0002B0A1
					public void ScheduleTimeInitialize(OutfitSelectorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_selector.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000A23 RID: 2595 RVA: 0x0002CECC File Offset: 0x0002B0CC
					public OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new OutfitSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400091E RID: 2334
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400091F RID: 2335
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000920 RID: 2336
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCosmeticSelector> forParameter_selector;

					// Token: 0x0200035D RID: 861
					public struct Runtimes
					{
						// Token: 0x04000921 RID: 2337
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000922 RID: 2338
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000923 RID: 2339
						public LambdaParameterValueProvider_IComponentData<CCosmeticSelector>.Runtime runtime_selector;
					}
				}
			}
		}

		// Token: 0x0200035E RID: 862
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<OutfitSelectorView.ViewData>
		{
			// Token: 0x06000A24 RID: 2596 RVA: 0x0002CF26 File Offset: 0x0002B126
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<OutfitSelectorView>(false);
			}

			// Token: 0x06000A25 RID: 2597 RVA: 0x0002CF2F File Offset: 0x0002B12F
			public bool IsChangedFrom(OutfitSelectorView.ViewData check)
			{
				return !this.Outfit.IsEquivalent(check.Outfit) || this.PlayerColour != check.PlayerColour;
			}

			// Token: 0x04000924 RID: 2340
			[Key(0)]
			public DataObjectList Outfit;

			// Token: 0x04000925 RID: 2341
			[Key(1)]
			public Color PlayerColour;
		}
	}
}
