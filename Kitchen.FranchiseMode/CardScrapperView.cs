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
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class CardScrapperView : UpdatableObjectView<CardScrapperView.ViewData>
	{
		// Token: 0x06000017 RID: 23 RVA: 0x0000283C File Offset: 0x00000A3C
		protected override void UpdateData(CardScrapperView.ViewData data)
		{
			if (!data.HasFranchise)
			{
				if (this.Label != null)
				{
					this.Label.text = "";
				}
				return;
			}
			if (this.Label != null)
			{
				this.Label.text = base.Localisation["SCRAP_FOR_XP", new object[] { data.FranchiseExpValue }];
			}
		}

		// Token: 0x04000013 RID: 19
		[SerializeField]
		[Header("References")]
		private TextMeshPro Label;

		// Token: 0x0200000A RID: 10
		public class UpdateView : IncrementalViewSystemBase<CardScrapperView.ViewData>
		{
			// Token: 0x06000019 RID: 25 RVA: 0x000028B8 File Offset: 0x00000AB8
			protected override void OnUpdate()
			{
				CardScrapperView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CardScrapperView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				if (!base.HasSingleton<SFranchiseSelector>())
				{
					return;
				}
				SFranchiseSelector orCreate = base.GetOrCreate<SFranchiseSelector>();
				CS$<>8__locals1.has_franchise_active = base.EntityManager.HasComponent<CFranchiseItem>(orCreate.SelectedFranchise);
				CS$<>8__locals1.value = 0;
				CFranchiseItem cfranchiseItem;
				if (base.Require<CFranchiseItem>(orCreate.SelectedFranchise, out cfranchiseItem))
				{
					foreach (int num in cfranchiseItem.Cards)
					{
						ICard card;
						CS$<>8__locals1.value = (int)(CS$<>8__locals1.value + (base.Data.TryGet<ICard>(num, out card, true) ? card.ExpReward : Unlock.RewardLevel.None));
					}
				}
				ForEachLambdaJobDescription entities = base.Entities;
				CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600001B RID: 27 RVA: 0x00002A68 File Offset: 0x00000C68
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CardScrapperView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600001C RID: 28 RVA: 0x00002AA0 File Offset: 0x00000CA0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CFranchiseScrapper>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000014 RID: 20
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000015 RID: 21
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200000C RID: 12
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600001F RID: 31 RVA: 0x00002B2C File Offset: 0x00000D2C
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CFranchiseScrapper scrap)
				{
					this.<>4__this.SendUpdate(linked_view, new CardScrapperView.ViewData
					{
						FranchiseExpValue = this.value,
						HasFranchise = this.has_franchise_active
					}, MessageType.SpecificViewUpdate, 0);
				}

				// Token: 0x06000020 RID: 32 RVA: 0x00002B74 File Offset: 0x00000D74
				public void ReadFromDisplayClass(ref CardScrapperView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.value = displayClass.value;
					this.has_franchise_active = displayClass.has_franchise_active;
				}

				// Token: 0x06000021 RID: 33 RVA: 0x00002B9A File Offset: 0x00000D9A
				public void WriteToDisplayClass(ref CardScrapperView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.value = this.value;
					displayClass.has_franchise_active = this.has_franchise_active;
				}

				// Token: 0x06000022 RID: 34 RVA: 0x00002BC0 File Offset: 0x00000DC0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000023 RID: 35 RVA: 0x00002C04 File Offset: 0x00000E04
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						CFranchiseScrapper cfranchiseScrapper = runtimes.runtime_scrap.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in cfranchiseScrapper);
					}
				}

				// Token: 0x06000024 RID: 36 RVA: 0x00002C8E File Offset: 0x00000E8E
				public void ScheduleTimeInitialize(CardScrapperView.UpdateView componentSystem, ref CardScrapperView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000025 RID: 37 RVA: 0x00002CA8 File Offset: 0x00000EA8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000019 RID: 25
				public CardScrapperView.UpdateView <>4__this;

				// Token: 0x0400001A RID: 26
				public int value;

				// Token: 0x0400001B RID: 27
				public bool has_franchise_active;

				// Token: 0x0400001C RID: 28
				private CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400001D RID: 29
				[NativeDisableUnsafePtrRestriction]
				private unsafe CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400001E RID: 30
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200000D RID: 13
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000026 RID: 38 RVA: 0x00002CC9 File Offset: 0x00000EC9
					public void ScheduleTimeInitialize(CardScrapperView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_scrap.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000027 RID: 39 RVA: 0x00002D00 File Offset: 0x00000F00
					public CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CardScrapperView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_scrap = this.forParameter_scrap.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400001F RID: 31
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000020 RID: 32
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000021 RID: 33
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000022 RID: 34
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CFranchiseScrapper> forParameter_scrap;

					// Token: 0x0200000E RID: 14
					public struct Runtimes
					{
						// Token: 0x04000023 RID: 35
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000024 RID: 36
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000025 RID: 37
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000026 RID: 38
						public LambdaParameterValueProvider_IComponentData_Tag<CFranchiseScrapper>.Runtime runtime_scrap;
					}
				}
			}
		}

		// Token: 0x0200000F RID: 15
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<CardScrapperView.ViewData>
		{
			// Token: 0x06000028 RID: 40 RVA: 0x00002D71 File Offset: 0x00000F71
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<CardScrapperView>(false);
			}

			// Token: 0x06000029 RID: 41 RVA: 0x00002D7A File Offset: 0x00000F7A
			public bool IsChangedFrom(CardScrapperView.ViewData check)
			{
				return this.FranchiseExpValue != check.FranchiseExpValue || this.HasFranchise != check.HasFranchise;
			}

			// Token: 0x04000027 RID: 39
			[Key(0)]
			public bool HasFranchise;

			// Token: 0x04000028 RID: 40
			[Key(1)]
			public int FranchiseExpValue;
		}
	}
}
