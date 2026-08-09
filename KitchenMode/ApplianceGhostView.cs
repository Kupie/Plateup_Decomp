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
using UnityEngine.AI;
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x0200028E RID: 654
	[Serializable]
	public class ApplianceGhostView : UpdatableObjectView<ApplianceGhostView.ViewData>
	{
		// Token: 0x0600072A RID: 1834 RVA: 0x0001D9F4 File Offset: 0x0001BBF4
		protected override void UpdateData(ApplianceGhostView.ViewData view_data)
		{
			ApplianceGhostView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.Data.ApplianceID != data.ApplianceID || this.Data.IsHappy != data.IsHappy)
			{
				if (this.Container != null)
				{
					global::UnityEngine.Object.Destroy(this.Container);
				}
				this.Container = global::UnityEngine.Object.Instantiate<GameObject>(GameData.Main.GetPrefab(this.Data.ApplianceID), base.transform, true);
				this.Container.transform.localPosition = Vector3.zero;
				this.Container.transform.localRotation = Quaternion.identity;
				Transform[] componentsInChildren = this.Container.GetComponentsInChildren<Transform>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = base.gameObject.layer;
				}
				NavMeshObstacle[] componentsInChildren2 = this.Container.GetComponentsInChildren<NavMeshObstacle>(true);
				for (int i = 0; i < componentsInChildren2.Length; i++)
				{
					componentsInChildren2[i].enabled = false;
				}
				HoldPointContainer component = this.Container.GetComponent<HoldPointContainer>();
				if (component != null)
				{
					this.HeldItemPosition = component.HoldPoint;
				}
				foreach (Renderer renderer in this.Container.GetComponentsInChildren<Renderer>())
				{
					VisualEffect visualEffect;
					if (renderer.TryGetComponent<VisualEffect>(out visualEffect))
					{
						renderer.enabled = false;
					}
					else
					{
						Material[] array = new Material[renderer.sharedMaterials.Length];
						for (int j = 0; j < renderer.sharedMaterials.Length; j++)
						{
							array[j] = (this.Data.IsHappy ? (this.Data.IsSale ? this.GhostReplaceMaterialSale : this.GhostReplaceMaterialHappy) : this.GhostReplaceMaterialSad);
						}
						renderer.sharedMaterials = array;
					}
				}
			}
		}

		// Token: 0x04000657 RID: 1623
		[SerializeField]
		[Header("References")]
		private Material GhostReplaceMaterialHappy;

		// Token: 0x04000658 RID: 1624
		[SerializeField]
		private Material GhostReplaceMaterialSad;

		// Token: 0x04000659 RID: 1625
		[SerializeField]
		private Material GhostReplaceMaterialSale;

		// Token: 0x0400065A RID: 1626
		[Header("State")]
		private ApplianceGhostView.ViewData Data;

		// Token: 0x0400065B RID: 1627
		private GameObject Container;

		// Token: 0x0200028F RID: 655
		public class UpdateView : IncrementalViewSystemBase<ApplianceGhostView.ViewData>
		{
			// Token: 0x0600072C RID: 1836 RVA: 0x0001DBC8 File Offset: 0x0001BDC8
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600072F RID: 1839 RVA: 0x0001DC9F File Offset: 0x0001BE9F
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ApplianceGhostView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000730 RID: 1840 RVA: 0x0001DCD4 File Offset: 0x0001BED4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CApplianceGhost>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400065C RID: 1628
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400065D RID: 1629
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000290 RID: 656
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000731 RID: 1841 RVA: 0x0001DD47 File Offset: 0x0001BF47
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CApplianceGhost ghost)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in ghost);
				}

				// Token: 0x06000732 RID: 1842 RVA: 0x0001DD64 File Offset: 0x0001BF64
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000733 RID: 1843 RVA: 0x0001DDA8 File Offset: 0x0001BFA8
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_ghost.For(i));
					}
				}

				// Token: 0x06000734 RID: 1844 RVA: 0x0001DE2A File Offset: 0x0001C02A
				public void ScheduleTimeInitialize(ApplianceGhostView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000735 RID: 1845 RVA: 0x0001DE44 File Offset: 0x0001C044
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400065E RID: 1630
				public ApplianceGhostView.UpdateView hostInstance;

				// Token: 0x0400065F RID: 1631
				private ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000660 RID: 1632
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000661 RID: 1633
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000291 RID: 657
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000736 RID: 1846 RVA: 0x0001DE65 File Offset: 0x0001C065
					public void ScheduleTimeInitialize(ApplianceGhostView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_ghost.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000737 RID: 1847 RVA: 0x0001DE9C File Offset: 0x0001C09C
					public ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_ghost = this.forParameter_ghost.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000662 RID: 1634
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000663 RID: 1635
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000664 RID: 1636
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000665 RID: 1637
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplianceGhost> forParameter_ghost;

					// Token: 0x02000292 RID: 658
					public struct Runtimes
					{
						// Token: 0x04000666 RID: 1638
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000667 RID: 1639
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000668 RID: 1640
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000669 RID: 1641
						public LambdaParameterValueProvider_IComponentData<CApplianceGhost>.Runtime runtime_ghost;
					}
				}
			}
		}

		// Token: 0x02000293 RID: 659
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ApplianceGhostView.ViewData>
		{
			// Token: 0x06000738 RID: 1848 RVA: 0x0001DF0D File Offset: 0x0001C10D
			public bool IsChangedFrom(ApplianceGhostView.ViewData check)
			{
				return this.IsHappy != check.IsHappy || this.ApplianceID != check.ApplianceID || this.IsSale != check.IsSale;
			}

			// Token: 0x0400066A RID: 1642
			[Key(0)]
			public int ApplianceID;

			// Token: 0x0400066B RID: 1643
			[Key(1)]
			public bool IsHappy;

			// Token: 0x0400066C RID: 1644
			[Key(2)]
			public bool IsSale;
		}
	}
}
