using System;
using KitchenData;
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
	// Token: 0x02000250 RID: 592
	[Serializable]
	public class BlueprintDeskView : UpdatableObjectView<BlueprintDeskView.ViewData>
	{
		// Token: 0x0600065A RID: 1626 RVA: 0x0001A6D4 File Offset: 0x000188D4
		protected override void UpdateData(BlueprintDeskView.ViewData view_data)
		{
			Appliance appliance;
			if (GameData.Main.TryGet<Appliance>(view_data.GrantsBlueprint, out appliance, false))
			{
				this.Animator.SetBool(BlueprintDeskView.IsActive, view_data.Show && !view_data.IsLocked);
				if (this.Renderer != null)
				{
					base.RegisterDisposable<Material>(this.Renderer.material).SetTexture("_Image", PrefabSnapshot.GetSnapshot(appliance.Prefab, false));
				}
				if (this.Title != null)
				{
					this.Title.text = appliance.Name;
				}
				if (this.LockedIndicator != null)
				{
					this.LockedIndicator.SetActive(view_data.IsLocked);
					return;
				}
			}
			else
			{
				this.Animator.SetBool(BlueprintDeskView.IsActive, true);
			}
		}

		// Token: 0x04000580 RID: 1408
		[SerializeField]
		[Header("References")]
		private TextMeshPro Title;

		// Token: 0x04000581 RID: 1409
		[SerializeField]
		private MeshRenderer Renderer;

		// Token: 0x04000582 RID: 1410
		[SerializeField]
		private GameObject LockedIndicator;

		// Token: 0x04000583 RID: 1411
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000584 RID: 1412
		private static readonly int IsActive = Animator.StringToHash("IsActive");

		// Token: 0x02000251 RID: 593
		public class UpdateView : IncrementalViewSystemBase<BlueprintDeskView.ViewData>
		{
			// Token: 0x0600065D RID: 1629 RVA: 0x0001A7BC File Offset: 0x000189BC
			protected override void OnUpdate()
			{
				BlueprintDeskView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(BlueprintDeskView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.show = base.Has<SIsDayTime>();
				ForEachLambdaJobDescription entities = base.Entities;
				BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600065F RID: 1631 RVA: 0x0001A87C File Offset: 0x00018A7C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = BlueprintDeskView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000660 RID: 1632 RVA: 0x0001A8B4 File Offset: 0x00018AB4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CGrantsExtraBlueprint>(),
					ComponentType.ReadOnly<CApplianceDeskIterate>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000585 RID: 1413
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000586 RID: 1414
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000253 RID: 595
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000663 RID: 1635 RVA: 0x0001A970 File Offset: 0x00018B70
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CGrantsExtraBlueprint grants, in CApplianceDeskIterate iterate, in CLinkedView linked_view)
				{
					this.<>4__this.SendUpdate(linked_view, new BlueprintDeskView.ViewData
					{
						GrantsBlueprint = grants.ID,
						IsLocked = iterate.IsLocked,
						Show = this.show
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x06000664 RID: 1636 RVA: 0x0001A9C7 File Offset: 0x00018BC7
				public void ReadFromDisplayClass(ref BlueprintDeskView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.show = displayClass.show;
				}

				// Token: 0x06000665 RID: 1637 RVA: 0x0001A9E1 File Offset: 0x00018BE1
				public void WriteToDisplayClass(ref BlueprintDeskView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.show = this.show;
				}

				// Token: 0x06000666 RID: 1638 RVA: 0x0001A9FC File Offset: 0x00018BFC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000667 RID: 1639 RVA: 0x0001AA40 File Offset: 0x00018C40
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_grants.For(i), runtimes.runtime_iterate.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x06000668 RID: 1640 RVA: 0x0001AAD1 File Offset: 0x00018CD1
				public void ScheduleTimeInitialize(BlueprintDeskView.UpdateView componentSystem, ref BlueprintDeskView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000669 RID: 1641 RVA: 0x0001AAEC File Offset: 0x00018CEC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000589 RID: 1417
				public BlueprintDeskView.UpdateView <>4__this;

				// Token: 0x0400058A RID: 1418
				public bool show;

				// Token: 0x0400058B RID: 1419
				private BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400058C RID: 1420
				[NativeDisableUnsafePtrRestriction]
				private unsafe BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400058D RID: 1421
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000254 RID: 596
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600066A RID: 1642 RVA: 0x0001AB10 File Offset: 0x00018D10
					public void ScheduleTimeInitialize(BlueprintDeskView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_grants.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_iterate.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600066B RID: 1643 RVA: 0x0001AB60 File Offset: 0x00018D60
					public BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new BlueprintDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_grants = this.forParameter_grants.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_iterate = this.forParameter_iterate.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400058E RID: 1422
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400058F RID: 1423
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000590 RID: 1424
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CGrantsExtraBlueprint> forParameter_grants;

					// Token: 0x04000591 RID: 1425
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate> forParameter_iterate;

					// Token: 0x04000592 RID: 1426
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x02000255 RID: 597
					public struct Runtimes
					{
						// Token: 0x04000593 RID: 1427
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000594 RID: 1428
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000595 RID: 1429
						public LambdaParameterValueProvider_IComponentData<CGrantsExtraBlueprint>.Runtime runtime_grants;

						// Token: 0x04000596 RID: 1430
						public LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate>.Runtime runtime_iterate;

						// Token: 0x04000597 RID: 1431
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x02000256 RID: 598
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<BlueprintDeskView.ViewData>
		{
			// Token: 0x0600066C RID: 1644 RVA: 0x0001ABE6 File Offset: 0x00018DE6
			public bool IsChangedFrom(BlueprintDeskView.ViewData check)
			{
				return this.GrantsBlueprint != check.GrantsBlueprint || this.IsLocked != check.IsLocked || this.Show != check.Show;
			}

			// Token: 0x0600066D RID: 1645 RVA: 0x0001AC17 File Offset: 0x00018E17
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<BlueprintDeskView>(false);
			}

			// Token: 0x04000598 RID: 1432
			[Key(0)]
			public int GrantsBlueprint;

			// Token: 0x04000599 RID: 1433
			[Key(1)]
			public bool IsLocked;

			// Token: 0x0400059A RID: 1434
			[Key(2)]
			public bool Show;
		}
	}
}
