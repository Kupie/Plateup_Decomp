using System;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x02000257 RID: 599
	[Serializable]
	public class BlueprintStoreView : UpdatableObjectView<BlueprintStoreView.ViewData>
	{
		// Token: 0x0600066E RID: 1646 RVA: 0x0001AC20 File Offset: 0x00018E20
		protected override void UpdateData(BlueprintStoreView.ViewData view_data)
		{
			if (this.IsUpgrading != null)
			{
				this.IsUpgrading.SetActive(view_data.IsUpgrading);
			}
			if (this.IsMakingFree != null)
			{
				this.IsMakingFree.SetActive(view_data.IsMakingFree);
			}
			if (this.IsCopying != null)
			{
				this.IsCopying.SetActive(view_data.IsCopying);
			}
			if (this.CopyRenderer != null)
			{
				base.RegisterDisposable<Material>(this.CopyRenderer.material).SetFloat("_IsBlowout", 1f);
			}
			if (this.CopyBlueprintMaterial != null)
			{
				base.RegisterDisposable<Material>(this.CopyBlueprintMaterial.material).SetFloat(BlueprintStoreView.IsCopy, 1f);
			}
			if (this.FirstRenderer != null)
			{
				base.RegisterDisposable<Material>(this.FirstRenderer.material).SetFloat("_IsBlowout", (float)(view_data.IsDoubleCopy ? 1 : 0));
			}
			if (this.FirstBlueprintMaterial != null)
			{
				base.RegisterDisposable<Material>(this.FirstBlueprintMaterial.material).SetFloat(BlueprintStoreView.IsCopy, (float)(view_data.IsDoubleCopy ? 1 : 0));
			}
			this.CopyBlueprint.SetActive(view_data.HasCopyEvent);
			if (!view_data.InUse)
			{
				this.Animator.SetBool(BlueprintStoreView.IsActive, false);
				return;
			}
			this.Animator.SetBool(BlueprintStoreView.IsActive, true);
			Appliance appliance;
			if (this.Data.Appliance != view_data.Appliance && GameData.Main.TryGet<Appliance>(view_data.Appliance, out appliance, false))
			{
				if (this.Renderer != null)
				{
					base.RegisterDisposable<Material>(this.Renderer.material).SetTexture("_Image", PrefabSnapshot.GetSnapshot(appliance.Prefab, false));
				}
				if (this.Title != null)
				{
					this.Title.text = appliance.Name;
				}
				if (this.CopyRenderer != null)
				{
					base.RegisterDisposable<Material>(this.CopyRenderer.material).SetTexture("_Image", PrefabSnapshot.GetSnapshot(appliance.Prefab, false));
				}
				if (this.CopyTitle != null)
				{
					this.CopyTitle.text = appliance.Name;
				}
			}
			if (!this.Data.HasUpgradeEvent && view_data.HasUpgradeEvent)
			{
				this.UpgradeEffect.SendEvent("Burst");
			}
			if (!this.Data.HasCopyEvent && view_data.HasCopyEvent)
			{
				this.CopyEffect.SendEvent("BurstCopy");
			}
			if (!this.Data.HasMakeFreeEvent && view_data.HasMakeFreeEvent)
			{
				this.MakeFreeEffect.SendEvent("BurstMakeFree");
			}
			this.Data = view_data;
		}

		// Token: 0x0400059B RID: 1435
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x0400059C RID: 1436
		[SerializeField]
		private TextMeshPro Title;

		// Token: 0x0400059D RID: 1437
		[SerializeField]
		private MeshRenderer Renderer;

		// Token: 0x0400059E RID: 1438
		[SerializeField]
		private VisualEffect MakeFreeEffect;

		// Token: 0x0400059F RID: 1439
		[SerializeField]
		private GameObject IsMakingFree;

		// Token: 0x040005A0 RID: 1440
		[SerializeField]
		private VisualEffect UpgradeEffect;

		// Token: 0x040005A1 RID: 1441
		[SerializeField]
		private GameObject IsUpgrading;

		// Token: 0x040005A2 RID: 1442
		[SerializeField]
		private VisualEffect CopyEffect;

		// Token: 0x040005A3 RID: 1443
		[SerializeField]
		private GameObject IsCopying;

		// Token: 0x040005A4 RID: 1444
		[SerializeField]
		private GameObject CopyBlueprint;

		// Token: 0x040005A5 RID: 1445
		[SerializeField]
		private TextMeshPro CopyTitle;

		// Token: 0x040005A6 RID: 1446
		[SerializeField]
		private MeshRenderer FirstRenderer;

		// Token: 0x040005A7 RID: 1447
		[SerializeField]
		private MeshRenderer CopyRenderer;

		// Token: 0x040005A8 RID: 1448
		[SerializeField]
		private MeshRenderer FirstBlueprintMaterial;

		// Token: 0x040005A9 RID: 1449
		[SerializeField]
		private MeshRenderer CopyBlueprintMaterial;

		// Token: 0x040005AA RID: 1450
		[Header("State")]
		private BlueprintStoreView.ViewData Data;

		// Token: 0x040005AB RID: 1451
		private static readonly int IsActive = Animator.StringToHash("IsActive");

		// Token: 0x040005AC RID: 1452
		private static readonly int IsCopy = Shader.PropertyToID("_IsCopy");

		// Token: 0x02000258 RID: 600
		public class UpdateView : IncrementalViewSystemBase<BlueprintStoreView.ViewData>
		{
			// Token: 0x06000671 RID: 1649 RVA: 0x0001AF04 File Offset: 0x00019104
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000674 RID: 1652 RVA: 0x0001B044 File Offset: 0x00019244
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = BlueprintStoreView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000675 RID: 1653 RVA: 0x0001B07C File Offset: 0x0001927C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CBlueprintStore>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040005AD RID: 1453
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040005AE RID: 1454
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000259 RID: 601
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000676 RID: 1654 RVA: 0x0001B112 File Offset: 0x00019312
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CBlueprintStore store, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in store, in linked_view);
				}

				// Token: 0x06000677 RID: 1655 RVA: 0x0001B130 File Offset: 0x00019330
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000678 RID: 1656 RVA: 0x0001B174 File Offset: 0x00019374
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_store.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x06000679 RID: 1657 RVA: 0x0001B1F6 File Offset: 0x000193F6
				public void ScheduleTimeInitialize(BlueprintStoreView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600067A RID: 1658 RVA: 0x0001B210 File Offset: 0x00019410
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040005AF RID: 1455
				public BlueprintStoreView.UpdateView hostInstance;

				// Token: 0x040005B0 RID: 1456
				private BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040005B1 RID: 1457
				[NativeDisableUnsafePtrRestriction]
				private unsafe BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040005B2 RID: 1458
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200025A RID: 602
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600067B RID: 1659 RVA: 0x0001B231 File Offset: 0x00019431
					public void ScheduleTimeInitialize(BlueprintStoreView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_store.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600067C RID: 1660 RVA: 0x0001B268 File Offset: 0x00019468
					public BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new BlueprintStoreView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_store = this.forParameter_store.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040005B3 RID: 1459
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040005B4 RID: 1460
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040005B5 RID: 1461
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CBlueprintStore> forParameter_store;

					// Token: 0x040005B6 RID: 1462
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0200025B RID: 603
					public struct Runtimes
					{
						// Token: 0x040005B7 RID: 1463
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040005B8 RID: 1464
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040005B9 RID: 1465
						public LambdaParameterValueProvider_IComponentData<CBlueprintStore>.Runtime runtime_store;

						// Token: 0x040005BA RID: 1466
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x0200025C RID: 604
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<BlueprintStoreView.ViewData>
		{
			// Token: 0x0600067D RID: 1661 RVA: 0x0001B2DC File Offset: 0x000194DC
			public bool IsChangedFrom(BlueprintStoreView.ViewData check)
			{
				return this.InUse != check.InUse || this.Appliance != check.Appliance || this.HasUpgradeEvent != check.HasUpgradeEvent || this.HasCopyEvent != check.HasCopyEvent || this.HasMakeFreeEvent != check.HasMakeFreeEvent || this.IsUpgrading != check.IsUpgrading || this.IsCopying != check.IsCopying || this.IsMakingFree != check.IsMakingFree || this.IsDoubleCopy != check.IsDoubleCopy;
			}

			// Token: 0x0600067E RID: 1662 RVA: 0x0001B36C File Offset: 0x0001956C
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<BlueprintStoreView>(false);
			}

			// Token: 0x040005BB RID: 1467
			[Key(0)]
			public bool InUse;

			// Token: 0x040005BC RID: 1468
			[Key(1)]
			public int Appliance;

			// Token: 0x040005BD RID: 1469
			[Key(2)]
			public bool HasUpgradeEvent;

			// Token: 0x040005BE RID: 1470
			[Key(3)]
			public bool HasCopyEvent;

			// Token: 0x040005BF RID: 1471
			[Key(4)]
			public bool IsUpgrading;

			// Token: 0x040005C0 RID: 1472
			[Key(5)]
			public bool IsCopying;

			// Token: 0x040005C1 RID: 1473
			[Key(6)]
			public bool HasMakeFreeEvent;

			// Token: 0x040005C2 RID: 1474
			[Key(7)]
			public bool IsMakingFree;

			// Token: 0x040005C3 RID: 1475
			[Key(8)]
			public bool IsDoubleCopy;
		}
	}
}
