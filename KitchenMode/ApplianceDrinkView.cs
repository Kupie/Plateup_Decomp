using System;
using System.Runtime.InteropServices;
using MessagePack;
using Shapes;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000288 RID: 648
	[Serializable]
	public class ApplianceDrinkView : UpdatableObjectView<ApplianceDrinkView.ViewData>
	{
		// Token: 0x0600071A RID: 1818 RVA: 0x0001D558 File Offset: 0x0001B758
		protected override void UpdateData(ApplianceDrinkView.ViewData view_data)
		{
			ApplianceDrinkView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.Data.Drink != data.Drink)
			{
				this.DrinkContainer.SetActive(this.Data.Drink != default(DrinkData));
				this.DrinkComponent1.Color = DrinkData.GetColour(this.Data.Drink.Component1);
				this.DrinkComponent2.Color = DrinkData.GetColour(this.Data.Drink.Component2);
				this.DrinkComponent3.Color = DrinkData.GetColour(this.Data.Drink.Component3);
			}
		}

		// Token: 0x04000641 RID: 1601
		[Header("References")]
		[SerializeField]
		private GameObject DrinkContainer;

		// Token: 0x04000642 RID: 1602
		[SerializeField]
		private Disc DrinkComponent1;

		// Token: 0x04000643 RID: 1603
		[SerializeField]
		private Disc DrinkComponent2;

		// Token: 0x04000644 RID: 1604
		[SerializeField]
		private Disc DrinkComponent3;

		// Token: 0x04000645 RID: 1605
		[Header("State")]
		private ApplianceDrinkView.ViewData Data;

		// Token: 0x02000289 RID: 649
		public class UpdateView : IncrementalViewSystemBase<ApplianceDrinkView.ViewData>
		{
			// Token: 0x0600071C RID: 1820 RVA: 0x0001D61C File Offset: 0x0001B81C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600071F RID: 1823 RVA: 0x0001D6EC File Offset: 0x0001B8EC
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ApplianceDrinkView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000720 RID: 1824 RVA: 0x0001D724 File Offset: 0x0001B924
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CDrinkProvider>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000646 RID: 1606
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000647 RID: 1607
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200028A RID: 650
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000721 RID: 1825 RVA: 0x0001D7CA File Offset: 0x0001B9CA
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CAppliance appliance, [In] ref CLinkedView linked_view, [In] ref CDrinkProvider drink_provider)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in appliance, in linked_view, in drink_provider);
				}

				// Token: 0x06000722 RID: 1826 RVA: 0x0001D7EC File Offset: 0x0001B9EC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000723 RID: 1827 RVA: 0x0001D830 File Offset: 0x0001BA30
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_appliance.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_drink_provider.For(i));
					}
				}

				// Token: 0x06000724 RID: 1828 RVA: 0x0001D8C1 File Offset: 0x0001BAC1
				public void ScheduleTimeInitialize(ApplianceDrinkView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000725 RID: 1829 RVA: 0x0001D8DC File Offset: 0x0001BADC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000648 RID: 1608
				public ApplianceDrinkView.UpdateView hostInstance;

				// Token: 0x04000649 RID: 1609
				private ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400064A RID: 1610
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400064B RID: 1611
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200028B RID: 651
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000726 RID: 1830 RVA: 0x0001D900 File Offset: 0x0001BB00
					public void ScheduleTimeInitialize(ApplianceDrinkView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_drink_provider.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000727 RID: 1831 RVA: 0x0001D950 File Offset: 0x0001BB50
					public ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceDrinkView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_drink_provider = this.forParameter_drink_provider.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400064C RID: 1612
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400064D RID: 1613
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400064E RID: 1614
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

					// Token: 0x0400064F RID: 1615
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000650 RID: 1616
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CDrinkProvider> forParameter_drink_provider;

					// Token: 0x0200028C RID: 652
					public struct Runtimes
					{
						// Token: 0x04000651 RID: 1617
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000652 RID: 1618
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000653 RID: 1619
						public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;

						// Token: 0x04000654 RID: 1620
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000655 RID: 1621
						public LambdaParameterValueProvider_IComponentData<CDrinkProvider>.Runtime runtime_drink_provider;
					}
				}
			}
		}

		// Token: 0x0200028D RID: 653
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ApplianceDrinkView.ViewData>
		{
			// Token: 0x06000728 RID: 1832 RVA: 0x0001D9D6 File Offset: 0x0001BBD6
			public bool IsChangedFrom(ApplianceDrinkView.ViewData check)
			{
				return this.Drink != check.Drink;
			}

			// Token: 0x06000729 RID: 1833 RVA: 0x0001D9E9 File Offset: 0x0001BBE9
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ApplianceDrinkView>(false);
			}

			// Token: 0x04000656 RID: 1622
			[Key(0)]
			public DrinkData Drink;
		}
	}
}
