using System;
using System.Collections.Generic;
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
	// Token: 0x020000C1 RID: 193
	[Serializable]
	public class HeatSelectorView : UpdatableObjectView<HeatSelectorView.ViewData>
	{
		// Token: 0x06000212 RID: 530 RVA: 0x0000D724 File Offset: 0x0000B924
		protected override void UpdateData(HeatSelectorView.ViewData data)
		{
			HeatSelectorView.ViewData data2 = this.Data;
			this.Data = data;
			if (data.MaxHeat == 0 && data.MinHeat == 0)
			{
				foreach (HeatSelectorView.Rule rule in this.Rules)
				{
					rule.Object.SetActive(false);
				}
				return;
			}
			foreach (HeatSelectorView.Rule rule2 in this.Rules)
			{
				bool flag = rule2.Min <= data.CurrentHeat && data.CurrentHeat <= rule2.Max;
				rule2.Object.SetActive(flag);
			}
			ICard card = null;
			Dish dish;
			if (GameData.Main.TryGet<Dish>(data.Dish, out dish, false))
			{
				card = GameData.Main.GetHeatCard(dish, data.CurrentHeat);
			}
			if (this.CardContainer != null)
			{
				this.CardContainer.SetActive(data.BeingLookedAt && card != null);
			}
			if (this.MiniCardContainer != null)
			{
				this.MiniCardContainer.SetActive(!data.BeingLookedAt && card != null);
			}
			if (card != null)
			{
				this.Card.SetUnlock(card);
				this.MiniCard.SetUnlock(card);
				this.MiniCard.SetText(Mathf.Abs(data.CurrentHeat).ToString());
			}
			if (data.CurrentHeat < 0)
			{
				this.HeatDisplay.SetChill(Mathf.Abs(data.CurrentHeat));
				return;
			}
			this.HeatDisplay.SetHeat(Mathf.Abs(data.CurrentHeat));
		}

		// Token: 0x040001DD RID: 477
		[Header("Configuration")]
		[SerializeField]
		private List<HeatSelectorView.Rule> Rules = new List<HeatSelectorView.Rule>();

		// Token: 0x040001DE RID: 478
		[SerializeField]
		[Header("References")]
		private UnlockCardElement Card;

		// Token: 0x040001DF RID: 479
		[SerializeField]
		private GameObject CardContainer;

		// Token: 0x040001E0 RID: 480
		[SerializeField]
		private GameObject MiniCardContainer;

		// Token: 0x040001E1 RID: 481
		[SerializeField]
		private MiniUnlockCardElement MiniCard;

		// Token: 0x040001E2 RID: 482
		[SerializeField]
		private HeatDisplay HeatDisplay;

		// Token: 0x040001E3 RID: 483
		[Header("State")]
		private GameObject SnowGlobe;

		// Token: 0x040001E4 RID: 484
		private HeatSelectorView.ViewData Data;

		// Token: 0x020000C2 RID: 194
		public class UpdateView : IncrementalViewSystemBase<HeatSelectorView.ViewData>
		{
			// Token: 0x06000214 RID: 532 RVA: 0x0000D904 File Offset: 0x0000BB04
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000217 RID: 535 RVA: 0x0000DA15 File Offset: 0x0000BC15
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = HeatSelectorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000218 RID: 536 RVA: 0x0000DA4C File Offset: 0x0000BC4C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<SHeatSelector>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040001E5 RID: 485
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040001E6 RID: 486
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020000C3 RID: 195
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000219 RID: 537 RVA: 0x0000DABF File Offset: 0x0000BCBF
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view, [In] ref SHeatSelector info)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view, in info);
				}

				// Token: 0x0600021A RID: 538 RVA: 0x0000DADC File Offset: 0x0000BCDC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600021B RID: 539 RVA: 0x0000DB20 File Offset: 0x0000BD20
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_info.For(i));
					}
				}

				// Token: 0x0600021C RID: 540 RVA: 0x0000DBA2 File Offset: 0x0000BDA2
				public void ScheduleTimeInitialize(HeatSelectorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600021D RID: 541 RVA: 0x0000DBBC File Offset: 0x0000BDBC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040001E7 RID: 487
				public HeatSelectorView.UpdateView hostInstance;

				// Token: 0x040001E8 RID: 488
				private HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040001E9 RID: 489
				[NativeDisableUnsafePtrRestriction]
				private unsafe HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040001EA RID: 490
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000C4 RID: 196
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600021E RID: 542 RVA: 0x0000DBDD File Offset: 0x0000BDDD
					public void ScheduleTimeInitialize(HeatSelectorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600021F RID: 543 RVA: 0x0000DC14 File Offset: 0x0000BE14
					public HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new HeatSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040001EB RID: 491
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040001EC RID: 492
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040001ED RID: 493
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x040001EE RID: 494
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<SHeatSelector> forParameter_info;

					// Token: 0x020000C5 RID: 197
					public struct Runtimes
					{
						// Token: 0x040001EF RID: 495
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040001F0 RID: 496
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040001F1 RID: 497
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x040001F2 RID: 498
						public LambdaParameterValueProvider_IComponentData<SHeatSelector>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x020000C6 RID: 198
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<HeatSelectorView.ViewData>
		{
			// Token: 0x06000220 RID: 544 RVA: 0x0000DC85 File Offset: 0x0000BE85
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<HeatSelectorView>(false);
			}

			// Token: 0x06000221 RID: 545 RVA: 0x0000DC90 File Offset: 0x0000BE90
			public bool IsChangedFrom(HeatSelectorView.ViewData check)
			{
				return this.Dish != check.Dish || this.CurrentHeat != check.CurrentHeat || this.MaxHeat != check.MaxHeat || this.MinHeat != check.MinHeat || this.BeingLookedAt != check.BeingLookedAt || this.HasAnyHeat != check.HasAnyHeat;
			}

			// Token: 0x040001F3 RID: 499
			[Key(0)]
			public int Dish;

			// Token: 0x040001F4 RID: 500
			[Key(1)]
			public int CurrentHeat;

			// Token: 0x040001F5 RID: 501
			[Key(2)]
			public int MaxHeat;

			// Token: 0x040001F6 RID: 502
			[Key(3)]
			public int MinHeat;

			// Token: 0x040001F7 RID: 503
			[Key(4)]
			public bool BeingLookedAt;

			// Token: 0x040001F8 RID: 504
			[Key(5)]
			public bool HasAnyHeat;
		}

		// Token: 0x020000C7 RID: 199
		[Serializable]
		private struct Rule
		{
			// Token: 0x040001F9 RID: 505
			public int Min;

			// Token: 0x040001FA RID: 506
			public int Max;

			// Token: 0x040001FB RID: 507
			public GameObject Object;
		}
	}
}
