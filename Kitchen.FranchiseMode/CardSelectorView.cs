using System;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using MessagePack;
using TMPro;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class CardSelectorView : UpdatableObjectView<CardSelectorView.ViewData>
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00002DA0 File Offset: 0x00000FA0
		protected override void UpdateData(CardSelectorView.ViewData data)
		{
			ICard card;
			if (data.CardID == 0 || !GameData.Main.TryGet<ICard>(data.CardID, out card, true))
			{
				this.Label.text = (data.HasFranchise ? base.Localisation["VIEW_CARDS"] : "");
				this.Container.SetActive(false);
				return;
			}
			this.Container.SetActive(true);
			this.Card.SetUnlock(card);
			this.Card.SetUIMode(false);
			if (this.Label != null)
			{
				this.Label.text = string.Format("{0}/{1}", data.CardIndex + 1, data.CardCount);
			}
			if (this.InputPrompt != null)
			{
				this.InputPrompt.SetButtonForAll(Controls.Interact1);
			}
		}

		// Token: 0x04000029 RID: 41
		[Header("References")]
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x0400002A RID: 42
		[SerializeField]
		private UnlockCardElement Card;

		// Token: 0x0400002B RID: 43
		[SerializeField]
		private GameObject Container;

		// Token: 0x0400002C RID: 44
		[SerializeField]
		private InputPromptElement InputPrompt;

		// Token: 0x02000011 RID: 17
		public class UpdateView : IncrementalViewSystemBase<CardSelectorView.ViewData>
		{
			// Token: 0x0600002C RID: 44 RVA: 0x00002E86 File Offset: 0x00001086
			protected override void Initialise()
			{
				base.Initialise();
				base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CFranchiseCardViewer) }));
			}

			// Token: 0x0600002D RID: 45 RVA: 0x00002EB8 File Offset: 0x000010B8
			protected override void OnUpdate()
			{
				CardSelectorView.UpdateView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(CardSelectorView.UpdateView.<>c__DisplayClass1_0);
				CS$<>8__locals1.<>4__this = this;
				if (!base.HasSingleton<SFranchiseSelector>())
				{
					return;
				}
				SFranchiseSelector orCreate = base.GetOrCreate<SFranchiseSelector>();
				CS$<>8__locals1.has_franchise_active = base.EntityManager.HasComponent<CFranchiseItem>(orCreate.SelectedFranchise);
				CS$<>8__locals1.cards = DataObjectList.Empty;
				CFranchiseItem cfranchiseItem;
				if (base.Require<CFranchiseItem>(orCreate.SelectedFranchise, out cfranchiseItem))
				{
					CS$<>8__locals1.cards = cfranchiseItem.Cards;
				}
				ForEachLambdaJobDescription entities = base.Entities;
				CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600002F RID: 47 RVA: 0x00002FE4 File Offset: 0x000011E4
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CardSelectorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000030 RID: 48 RVA: 0x0000301C File Offset: 0x0000121C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CFranchiseCardViewer>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400002D RID: 45
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400002E RID: 46
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000013 RID: 19
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000033 RID: 51 RVA: 0x000030A4 File Offset: 0x000012A4
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CFranchiseCardViewer pedestal)
				{
					bool flag = this._ComponentDataFromEntity_CBeingLookedAt_0.HasComponent(entity) || this._ComponentDataFromEntity_CBeingGrabbed_1.HasComponent(entity) || this._ComponentDataFromEntity_CBeingActedOn_2.HasComponent(entity);
					this.<>4__this.SendUpdate(linked_view, new CardSelectorView.ViewData
					{
						CardID = ((this.has_franchise_active && flag) ? this.cards[pedestal.Index] : 0),
						CardIndex = pedestal.Index,
						CardCount = ((this.has_franchise_active && flag) ? this.cards.Count : 0),
						HasFranchise = this.has_franchise_active
					}, MessageType.SpecificViewUpdate, 0);
				}

				// Token: 0x06000034 RID: 52 RVA: 0x00003161 File Offset: 0x00001361
				public void ReadFromDisplayClass(ref CardSelectorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.has_franchise_active = displayClass.has_franchise_active;
					this.cards = displayClass.cards;
				}

				// Token: 0x06000035 RID: 53 RVA: 0x00003187 File Offset: 0x00001387
				public void WriteToDisplayClass(ref CardSelectorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.has_franchise_active = this.has_franchise_active;
					displayClass.cards = this.cards;
				}

				// Token: 0x06000036 RID: 54 RVA: 0x000031B0 File Offset: 0x000013B0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000037 RID: 55 RVA: 0x000031F4 File Offset: 0x000013F4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_pedestal.For(i));
					}
				}

				// Token: 0x06000038 RID: 56 RVA: 0x00003276 File Offset: 0x00001476
				public void ScheduleTimeInitialize(CardSelectorView.UpdateView componentSystem, ref CardSelectorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CBeingLookedAt_0 = componentSystem.GetComponentDataFromEntity<CBeingLookedAt>(true);
					this._ComponentDataFromEntity_CBeingGrabbed_1 = componentSystem.GetComponentDataFromEntity<CBeingGrabbed>(true);
					this._ComponentDataFromEntity_CBeingActedOn_2 = componentSystem.GetComponentDataFromEntity<CBeingActedOn>(true);
				}

				// Token: 0x06000039 RID: 57 RVA: 0x000032B8 File Offset: 0x000014B8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000032 RID: 50
				public CardSelectorView.UpdateView <>4__this;

				// Token: 0x04000033 RID: 51
				public bool has_franchise_active;

				// Token: 0x04000034 RID: 52
				public DataObjectList cards;

				// Token: 0x04000035 RID: 53
				[NoAlias]
				[ReadOnly]
				private ComponentDataFromEntity<CBeingLookedAt> _ComponentDataFromEntity_CBeingLookedAt_0;

				// Token: 0x04000036 RID: 54
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CBeingGrabbed> _ComponentDataFromEntity_CBeingGrabbed_1;

				// Token: 0x04000037 RID: 55
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CBeingActedOn> _ComponentDataFromEntity_CBeingActedOn_2;

				// Token: 0x04000038 RID: 56
				private CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000039 RID: 57
				[NativeDisableUnsafePtrRestriction]
				private unsafe CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400003A RID: 58
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000014 RID: 20
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600003A RID: 58 RVA: 0x000032D9 File Offset: 0x000014D9
					public void ScheduleTimeInitialize(CardSelectorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_pedestal.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600003B RID: 59 RVA: 0x00003310 File Offset: 0x00001510
					public CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CardSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_pedestal = this.forParameter_pedestal.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400003B RID: 59
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400003C RID: 60
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400003D RID: 61
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400003E RID: 62
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CFranchiseCardViewer> forParameter_pedestal;

					// Token: 0x02000015 RID: 21
					public struct Runtimes
					{
						// Token: 0x0400003F RID: 63
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000040 RID: 64
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000041 RID: 65
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000042 RID: 66
						public LambdaParameterValueProvider_IComponentData<CFranchiseCardViewer>.Runtime runtime_pedestal;
					}
				}
			}
		}

		// Token: 0x02000016 RID: 22
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<CardSelectorView.ViewData>
		{
			// Token: 0x0600003C RID: 60 RVA: 0x00003381 File Offset: 0x00001581
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<CardSelectorView>(false);
			}

			// Token: 0x0600003D RID: 61 RVA: 0x0000338A File Offset: 0x0000158A
			public bool IsChangedFrom(CardSelectorView.ViewData check)
			{
				return this.CardID != check.CardID || this.CardIndex != check.CardIndex || this.CardCount != check.CardCount || this.HasFranchise != check.HasFranchise;
			}

			// Token: 0x04000043 RID: 67
			[Key(0)]
			public int CardID;

			// Token: 0x04000044 RID: 68
			[Key(1)]
			public int CardIndex;

			// Token: 0x04000045 RID: 69
			[Key(2)]
			public int CardCount;

			// Token: 0x04000046 RID: 70
			[Key(3)]
			public bool HasFranchise;
		}
	}
}
