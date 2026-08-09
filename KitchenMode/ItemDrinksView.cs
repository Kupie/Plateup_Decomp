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
	// Token: 0x0200066F RID: 1647
	[Serializable]
	public class ItemDrinksView : UpdatableObjectView<ItemDrinksView.ViewData>
	{
		// Token: 0x060012E9 RID: 4841 RVA: 0x000518B4 File Offset: 0x0004FAB4
		protected override void UpdateData(ItemDrinksView.ViewData view_data)
		{
			ItemDrinksView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.Data.Drink != data.Drink)
			{
				this.DrinkContainer.SetActive(true);
				this.DrinkComponent1.Color = DrinkData.GetColour(this.Data.Drink.Component1);
				this.DrinkComponent2.Color = DrinkData.GetColour(this.Data.Drink.Component2);
				this.DrinkComponent3.Color = DrinkData.GetColour(this.Data.Drink.Component3);
			}
		}

		// Token: 0x040012A0 RID: 4768
		[SerializeField]
		[Header("References")]
		private GameObject DrinkContainer;

		// Token: 0x040012A1 RID: 4769
		[SerializeField]
		private Disc DrinkComponent1;

		// Token: 0x040012A2 RID: 4770
		[SerializeField]
		private Disc DrinkComponent2;

		// Token: 0x040012A3 RID: 4771
		[SerializeField]
		private Disc DrinkComponent3;

		// Token: 0x040012A4 RID: 4772
		[Header("State")]
		private ItemDrinksView.ViewData Data;

		// Token: 0x02000670 RID: 1648
		public class UpdateView : IncrementalViewSystemBase<ItemDrinksView.ViewData>
		{
			// Token: 0x060012EB RID: 4843 RVA: 0x0005195C File Offset: 0x0004FB5C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060012EE RID: 4846 RVA: 0x00051A1C File Offset: 0x0004FC1C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ItemDrinksView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060012EF RID: 4847 RVA: 0x00051A54 File Offset: 0x0004FC54
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CDrink>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040012A5 RID: 4773
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040012A6 RID: 4774
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000671 RID: 1649
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060012F0 RID: 4848 RVA: 0x00051AC7 File Offset: 0x0004FCC7
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CDrink drink)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in drink);
				}

				// Token: 0x060012F1 RID: 4849 RVA: 0x00051AE4 File Offset: 0x0004FCE4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060012F2 RID: 4850 RVA: 0x00051B28 File Offset: 0x0004FD28
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_drink.For(i));
					}
				}

				// Token: 0x060012F3 RID: 4851 RVA: 0x00051BAA File Offset: 0x0004FDAA
				public void ScheduleTimeInitialize(ItemDrinksView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060012F4 RID: 4852 RVA: 0x00051BC4 File Offset: 0x0004FDC4
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040012A7 RID: 4775
				public ItemDrinksView.UpdateView hostInstance;

				// Token: 0x040012A8 RID: 4776
				private ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040012A9 RID: 4777
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040012AA RID: 4778
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000672 RID: 1650
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060012F5 RID: 4853 RVA: 0x00051BE5 File Offset: 0x0004FDE5
					public void ScheduleTimeInitialize(ItemDrinksView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_drink.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060012F6 RID: 4854 RVA: 0x00051C1C File Offset: 0x0004FE1C
					public ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemDrinksView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_drink = this.forParameter_drink.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040012AB RID: 4779
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040012AC RID: 4780
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040012AD RID: 4781
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040012AE RID: 4782
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CDrink> forParameter_drink;

					// Token: 0x02000673 RID: 1651
					public struct Runtimes
					{
						// Token: 0x040012AF RID: 4783
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040012B0 RID: 4784
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040012B1 RID: 4785
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040012B2 RID: 4786
						public LambdaParameterValueProvider_IComponentData<CDrink>.Runtime runtime_drink;
					}
				}
			}
		}

		// Token: 0x02000674 RID: 1652
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ItemDrinksView.ViewData>
		{
			// Token: 0x060012F7 RID: 4855 RVA: 0x00051C8D File Offset: 0x0004FE8D
			public bool IsChangedFrom(ItemDrinksView.ViewData check)
			{
				return this.Drink != check.Drink;
			}

			// Token: 0x060012F8 RID: 4856 RVA: 0x00051CA0 File Offset: 0x0004FEA0
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ItemDrinksView>(false);
			}

			// Token: 0x040012B3 RID: 4787
			[Key(0)]
			public DrinkData Drink;
		}
	}
}
