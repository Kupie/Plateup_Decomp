using System;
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
	// Token: 0x0200025D RID: 605
	[Serializable]
	public class DiscountDeskView : UpdatableObjectView<DiscountDeskView.ViewData>
	{
		// Token: 0x0600067F RID: 1663 RVA: 0x0001B378 File Offset: 0x00019578
		protected override void UpdateData(DiscountDeskView.ViewData view_data)
		{
			this.Animator.SetBool(DiscountDeskView.IsActive, view_data.Show && !view_data.IsLocked);
			if (this.Amount != null)
			{
				this.Amount.text = string.Format("{0}%", view_data.GrantsAmount * 100f);
			}
			if (this.LockedIndicator != null)
			{
				this.LockedIndicator.SetActive(view_data.IsLocked);
			}
		}

		// Token: 0x040005C4 RID: 1476
		[SerializeField]
		[Header("References")]
		private TextMeshPro Amount;

		// Token: 0x040005C5 RID: 1477
		[SerializeField]
		private GameObject LockedIndicator;

		// Token: 0x040005C6 RID: 1478
		[SerializeField]
		private Animator Animator;

		// Token: 0x040005C7 RID: 1479
		private static readonly int IsActive = Animator.StringToHash("IsActive");

		// Token: 0x0200025E RID: 606
		public class UpdateView : IncrementalViewSystemBase<DiscountDeskView.ViewData>
		{
			// Token: 0x06000682 RID: 1666 RVA: 0x0001B418 File Offset: 0x00019618
			protected override void OnUpdate()
			{
				DiscountDeskView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DiscountDeskView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.show = base.Has<SIsDayTime>();
				ForEachLambdaJobDescription entities = base.Entities;
				DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000684 RID: 1668 RVA: 0x0001B4D8 File Offset: 0x000196D8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = DiscountDeskView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000685 RID: 1669 RVA: 0x0001B510 File Offset: 0x00019710
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CGrantsShopDiscount>(),
					ComponentType.ReadOnly<CApplianceDeskIterate>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040005C8 RID: 1480
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040005C9 RID: 1481
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000260 RID: 608
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000688 RID: 1672 RVA: 0x0001B5CC File Offset: 0x000197CC
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CGrantsShopDiscount grants, in CApplianceDeskIterate iterate, in CLinkedView linked_view)
				{
					this.<>4__this.SendUpdate(linked_view, new DiscountDeskView.ViewData
					{
						GrantsAmount = grants.Amount,
						IsLocked = iterate.IsLocked,
						Show = this.show
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x06000689 RID: 1673 RVA: 0x0001B623 File Offset: 0x00019823
				public void ReadFromDisplayClass(ref DiscountDeskView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.show = displayClass.show;
				}

				// Token: 0x0600068A RID: 1674 RVA: 0x0001B63D File Offset: 0x0001983D
				public void WriteToDisplayClass(ref DiscountDeskView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.show = this.show;
				}

				// Token: 0x0600068B RID: 1675 RVA: 0x0001B658 File Offset: 0x00019858
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600068C RID: 1676 RVA: 0x0001B69C File Offset: 0x0001989C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_grants.For(i), runtimes.runtime_iterate.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x0600068D RID: 1677 RVA: 0x0001B72D File Offset: 0x0001992D
				public void ScheduleTimeInitialize(DiscountDeskView.UpdateView componentSystem, ref DiscountDeskView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600068E RID: 1678 RVA: 0x0001B748 File Offset: 0x00019948
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040005CC RID: 1484
				public DiscountDeskView.UpdateView <>4__this;

				// Token: 0x040005CD RID: 1485
				public bool show;

				// Token: 0x040005CE RID: 1486
				private DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040005CF RID: 1487
				[NativeDisableUnsafePtrRestriction]
				private unsafe DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040005D0 RID: 1488
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000261 RID: 609
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600068F RID: 1679 RVA: 0x0001B76C File Offset: 0x0001996C
					public void ScheduleTimeInitialize(DiscountDeskView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_grants.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_iterate.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000690 RID: 1680 RVA: 0x0001B7BC File Offset: 0x000199BC
					public DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new DiscountDeskView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_grants = this.forParameter_grants.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_iterate = this.forParameter_iterate.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040005D1 RID: 1489
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040005D2 RID: 1490
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040005D3 RID: 1491
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CGrantsShopDiscount> forParameter_grants;

					// Token: 0x040005D4 RID: 1492
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate> forParameter_iterate;

					// Token: 0x040005D5 RID: 1493
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x02000262 RID: 610
					public struct Runtimes
					{
						// Token: 0x040005D6 RID: 1494
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040005D7 RID: 1495
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040005D8 RID: 1496
						public LambdaParameterValueProvider_IComponentData<CGrantsShopDiscount>.Runtime runtime_grants;

						// Token: 0x040005D9 RID: 1497
						public LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate>.Runtime runtime_iterate;

						// Token: 0x040005DA RID: 1498
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x02000263 RID: 611
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<DiscountDeskView.ViewData>
		{
			// Token: 0x06000691 RID: 1681 RVA: 0x0001B842 File Offset: 0x00019A42
			public bool IsChangedFrom(DiscountDeskView.ViewData check)
			{
				return this.GrantsAmount != check.GrantsAmount || this.IsLocked != check.IsLocked || this.Show != check.Show;
			}

			// Token: 0x06000692 RID: 1682 RVA: 0x0001B873 File Offset: 0x00019A73
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<DiscountDeskView>(false);
			}

			// Token: 0x040005DB RID: 1499
			[Key(0)]
			public float GrantsAmount;

			// Token: 0x040005DC RID: 1500
			[Key(1)]
			public bool IsLocked;

			// Token: 0x040005DD RID: 1501
			[Key(2)]
			public bool Show;
		}
	}
}
