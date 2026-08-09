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

namespace Kitchen
{
	// Token: 0x020002A8 RID: 680
	[Serializable]
	public class CustomerNameSubview : UpdatableObjectView<CustomerNameSubview.ViewData>
	{
		// Token: 0x0600082B RID: 2091 RVA: 0x00028238 File Offset: 0x00026438
		protected override void UpdateData(CustomerNameSubview.ViewData data)
		{
			if (data.Name == "" && data.CustomOrder <= 0 && !data.HasTwitchTip && !data.IsHalloween)
			{
				this.Name.gameObject.SetActive(false);
				return;
			}
			this.Name.gameObject.SetActive(true);
			if (data.HasTwitchTip)
			{
				this.Name.text = data.Name + " <size=125><voffset=20>" + GameData.Main.Parse("$star$") + "</voffset></size>";
				return;
			}
			if (data.IsHalloween)
			{
				this.Name.text = data.Name + " <size=125><voffset=20>" + GameData.Main.Parse("$halloween$") + "</voffset></size>";
				return;
			}
			if (data.CustomOrder > 0)
			{
				this.Name.text = data.Name + " <size=125><voffset=20>" + GameData.Main.Parse("$service$") + "</voffset></size>";
				return;
			}
			this.Name.text = data.Name;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0002834D File Offset: 0x0002654D
		private void Update()
		{
			this.Timer -= Time.unscaledDeltaTime;
			base.transform.rotation = Quaternion.identity;
		}

		// Token: 0x040006C6 RID: 1734
		[Header("Configuration")]
		[SerializeField]
		private float Timer = 2f;

		// Token: 0x040006C7 RID: 1735
		[SerializeField]
		[Header("References")]
		private TextMeshPro Name;

		// Token: 0x020002A9 RID: 681
		public class UpdateView : IncrementalViewSystemBase<CustomerNameSubview.ViewData>
		{
			// Token: 0x0600082E RID: 2094 RVA: 0x00028384 File Offset: 0x00026584
			protected override void OnUpdate()
			{
				if (this.TwitchNameList == null)
				{
					this.TwitchNameList = base.World.GetExistingSystem<TwitchNameList>();
				}
				if (this.TwitchNameList == null)
				{
					return;
				}
				ForEachLambdaJobDescription entities = base.Entities;
				CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000831 RID: 2097 RVA: 0x000284B3 File Offset: 0x000266B3
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CustomerNameSubview.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000832 RID: 2098 RVA: 0x000284E8 File Offset: 0x000266E8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCustomer>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040006C8 RID: 1736
			private TwitchNameList TwitchNameList;

			// Token: 0x040006C9 RID: 1737
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040006CA RID: 1738
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020002AA RID: 682
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000833 RID: 2099 RVA: 0x0002855B File Offset: 0x0002675B
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CCustomer customer)
				{
					this.hostInstance.<OnUpdate>b__1_0(entity, entityInQueryIndex, in linked_view, in customer);
				}

				// Token: 0x06000834 RID: 2100 RVA: 0x00028578 File Offset: 0x00026778
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000835 RID: 2101 RVA: 0x000285BC File Offset: 0x000267BC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_customer.For(i));
					}
				}

				// Token: 0x06000836 RID: 2102 RVA: 0x0002863E File Offset: 0x0002683E
				public void ScheduleTimeInitialize(CustomerNameSubview.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000837 RID: 2103 RVA: 0x00028658 File Offset: 0x00026858
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040006CB RID: 1739
				public CustomerNameSubview.UpdateView hostInstance;

				// Token: 0x040006CC RID: 1740
				private CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040006CD RID: 1741
				[NativeDisableUnsafePtrRestriction]
				private unsafe CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040006CE RID: 1742
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020002AB RID: 683
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000838 RID: 2104 RVA: 0x00028679 File Offset: 0x00026879
					public void ScheduleTimeInitialize(CustomerNameSubview.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_customer.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000839 RID: 2105 RVA: 0x000286B0 File Offset: 0x000268B0
					public CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CustomerNameSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_customer = this.forParameter_customer.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040006CF RID: 1743
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040006D0 RID: 1744
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040006D1 RID: 1745
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040006D2 RID: 1746
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCustomer> forParameter_customer;

					// Token: 0x020002AC RID: 684
					public struct Runtimes
					{
						// Token: 0x040006D3 RID: 1747
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040006D4 RID: 1748
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040006D5 RID: 1749
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040006D6 RID: 1750
						public LambdaParameterValueProvider_IComponentData<CCustomer>.Runtime runtime_customer;
					}
				}
			}
		}

		// Token: 0x020002AD RID: 685
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<CustomerNameSubview.ViewData>
		{
			// Token: 0x0600083A RID: 2106 RVA: 0x00028724 File Offset: 0x00026924
			public bool IsChangedFrom(CustomerNameSubview.ViewData check)
			{
				return this.Name != check.Name || this.CustomOrder != check.CustomOrder || this.HasTwitchTip != check.HasTwitchTip || this.IsHalloween != check.IsHalloween;
			}

			// Token: 0x0600083B RID: 2107 RVA: 0x00028773 File Offset: 0x00026973
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<CustomerNameSubview>(false);
			}

			// Token: 0x040006D7 RID: 1751
			[Key(0)]
			public string Name;

			// Token: 0x040006D8 RID: 1752
			[Key(1)]
			public int CustomOrder;

			// Token: 0x040006D9 RID: 1753
			[Key(2)]
			public bool HasTwitchTip;

			// Token: 0x040006DA RID: 1754
			[Key(3)]
			public bool IsHalloween;
		}
	}
}
