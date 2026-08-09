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
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class CardPedestalView : UpdatableObjectView<CardPedestalView.ViewData>
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000020CC File Offset: 0x000002CC
		protected override void UpdateData(CardPedestalView.ViewData data)
		{
			if (data.IsForcedCard)
			{
				this.Label.text = base.Localisation["BUILDER_MUST_SELECT"];
			}
			else if (data.IsSelected)
			{
				if (data.BlockedBy != 0)
				{
					Unlock unlock;
					if (GameData.Main.TryGet<Unlock>(data.BlockedBy, out unlock, true))
					{
						this.Label.text = base.Localisation["BUILDER_REQUIRED_FOR", new object[] { unlock.Name }];
					}
					else
					{
						this.Label.text = base.Localisation["BUILDER_REQUIRED_FOR", new object[] { data.BlockedBy }];
					}
				}
				else
				{
					this.Label.text = "";
				}
			}
			else if (data.BlockedBy != 0)
			{
				Unlock unlock2;
				if (GameData.Main.TryGet<Unlock>(data.BlockedBy, out unlock2, true))
				{
					this.Label.text = base.Localisation["BUILDER_REQUIRES", new object[] { unlock2.Name }];
				}
				else
				{
					this.Label.text = base.Localisation["BUILDER_REQUIRES", new object[] { data.BlockedBy }];
				}
			}
			else if (data.UnselectableTooManyCards)
			{
				this.Label.text = base.Localisation["BUILDER_CARD_LIMIT"];
			}
			else
			{
				this.Label.text = "";
			}
			this.Card.SetUnlock(data.CardID);
			this.Animator.SetBool(CardPedestalView.IsSelected, data.IsSelected);
		}

		// Token: 0x04000007 RID: 7
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000008 RID: 8
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x04000009 RID: 9
		[SerializeField]
		private UnlockCardElement Card;

		// Token: 0x0400000A RID: 10
		private static readonly int IsSelected = Animator.StringToHash("IsSelected");

		// Token: 0x02000005 RID: 5
		public class UpdateView : IncrementalViewSystemBase<CardPedestalView.ViewData>
		{
			// Token: 0x06000009 RID: 9 RVA: 0x00002290 File Offset: 0x00000490
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600000C RID: 12 RVA: 0x00002383 File Offset: 0x00000583
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CardPedestalView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600000D RID: 13 RVA: 0x000023B8 File Offset: 0x000005B8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCardPedestal>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400000B RID: 11
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400000C RID: 12
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000006 RID: 6
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600000E RID: 14 RVA: 0x0000242B File Offset: 0x0000062B
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CCardPedestal pedestal)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in pedestal);
				}

				// Token: 0x0600000F RID: 15 RVA: 0x00002448 File Offset: 0x00000648
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000010 RID: 16 RVA: 0x0000248C File Offset: 0x0000068C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_pedestal.For(i));
					}
				}

				// Token: 0x06000011 RID: 17 RVA: 0x0000250E File Offset: 0x0000070E
				public void ScheduleTimeInitialize(CardPedestalView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000012 RID: 18 RVA: 0x00002528 File Offset: 0x00000728
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400000D RID: 13
				public CardPedestalView.UpdateView hostInstance;

				// Token: 0x0400000E RID: 14
				private CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400000F RID: 15
				[NativeDisableUnsafePtrRestriction]
				private unsafe CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000010 RID: 16
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000007 RID: 7
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000013 RID: 19 RVA: 0x00002549 File Offset: 0x00000749
					public void ScheduleTimeInitialize(CardPedestalView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_pedestal.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000014 RID: 20 RVA: 0x00002580 File Offset: 0x00000780
					public CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_pedestal = this.forParameter_pedestal.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000011 RID: 17
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000012 RID: 18
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000013 RID: 19
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000014 RID: 20
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCardPedestal> forParameter_pedestal;

					// Token: 0x02000008 RID: 8
					public struct Runtimes
					{
						// Token: 0x04000015 RID: 21
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000016 RID: 22
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000017 RID: 23
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000018 RID: 24
						public LambdaParameterValueProvider_IComponentData<CCardPedestal>.Runtime runtime_pedestal;
					}
				}
			}
		}

		// Token: 0x02000009 RID: 9
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<CardPedestalView.ViewData>
		{
			// Token: 0x06000015 RID: 21 RVA: 0x000025F1 File Offset: 0x000007F1
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<CardPedestalView>(false);
			}

			// Token: 0x06000016 RID: 22 RVA: 0x000025FC File Offset: 0x000007FC
			public bool IsChangedFrom(CardPedestalView.ViewData check)
			{
				return this.IsSelected != check.IsSelected || this.BlockedBy != check.BlockedBy || this.UnselectableTooManyCards != check.UnselectableTooManyCards || this.CardID != check.CardID || this.IsForcedCard != check.IsForcedCard;
			}

			// Token: 0x04000019 RID: 25
			[Key(0)]
			public bool IsSelected;

			// Token: 0x0400001A RID: 26
			[Key(1)]
			public int BlockedBy;

			// Token: 0x0400001B RID: 27
			[Key(2)]
			public bool UnselectableTooManyCards;

			// Token: 0x0400001C RID: 28
			[Key(3)]
			public int CardID;

			// Token: 0x0400001D RID: 29
			[Key(4)]
			public bool IsForcedCard;
		}
	}
}
