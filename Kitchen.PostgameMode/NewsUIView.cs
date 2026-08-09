using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.Modules;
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
	// Token: 0x02000032 RID: 50
	public class NewsUIView : ResponsiveObjectView<NewsUIView.ViewData, NewsUIView.ResponseData>
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00005508 File Offset: 0x00003708
		public override bool HasStateUpdate(out IResponseData state)
		{
			if (this.RequestNextItem)
			{
				state = new NewsUIView.ResponseData
				{
					RequestNextItem = true
				};
				this.RequestNextItem = false;
				return true;
			}
			if (this.RequestPrevItem)
			{
				state = new NewsUIView.ResponseData
				{
					RequestPrevItem = true
				};
				this.RequestPrevItem = false;
				return true;
			}
			state = null;
			return false;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000556C File Offset: 0x0000376C
		protected override void UpdateData(NewsUIView.ViewData view_data)
		{
			if (this.DisplayedRewardID != view_data.RewardID || this.DisplayedRewardType != view_data.Type)
			{
				this.GracePeriodTimeout = Time.unscaledTime + 1f;
				this.DisplayedRewardID = view_data.RewardID;
				this.DisplayedRewardType = view_data.Type;
				bool flag = false;
				GenericLocalisationStruct genericLocalisationStruct;
				if (this.DisplayedRewardID != 0)
				{
					GameDataObject gameDataObject;
					if (GameData.Main.TryGet<GameDataObject>(this.DisplayedRewardID, out gameDataObject, false))
					{
						Plant plant = gameDataObject as Plant;
						if (plant != null)
						{
							this.Title.text = plant.Name;
							this.Description.text = plant.GetShortDescription(view_data.PlantStrength);
							flag = true;
						}
						else
						{
							IUpgrade upgrade = gameDataObject as IUpgrade;
							if (upgrade != null)
							{
								this.Title.text = upgrade.UpgradeName;
								this.Description.text = upgrade.UpgradeDescription;
								flag = true;
							}
						}
					}
				}
				else if (base.Localisation.NewsItemFallbackLocalisation.Text.TryGetValue(this.DisplayedRewardType, out genericLocalisationStruct))
				{
					this.Title.text = genericLocalisationStruct.Name;
					this.Description.text = genericLocalisationStruct.Description;
					flag = true;
				}
				if (!flag)
				{
					this.Title.text = "";
					this.Description.text = "";
				}
			}
			if (this.GracePeriodTimeout < Time.unscaledTime)
			{
				foreach (PlayerInputData playerInputData in view_data.Inputs)
				{
					if (Players.Main.Has(playerInputData.PlayerID) && Players.Main.Get(playerInputData.PlayerID).IsLocalUser)
					{
						if (playerInputData.Input.State.MenuCancel == ButtonState.Pressed)
						{
							this.RequestPrevItem = true;
						}
						if (playerInputData.Input.State.MenuSelect == ButtonState.Pressed)
						{
							this.RequestNextItem = true;
						}
					}
				}
			}
			this.PrevPromptElement.transform.parent.gameObject.SetActive(view_data.Type != NewsItemType.Newspaper);
			this.NextPromptElement.SetButtonForAll(Controls.MenuSelect);
			this.PrevPromptElement.SetButtonForAll(Controls.MenuCancel);
		}

		// Token: 0x0400006D RID: 109
		[Header("References")]
		[SerializeField]
		private TextMeshPro Title;

		// Token: 0x0400006E RID: 110
		[SerializeField]
		private TextMeshPro Description;

		// Token: 0x0400006F RID: 111
		[SerializeField]
		private InputPromptElement NextPromptElement;

		// Token: 0x04000070 RID: 112
		[SerializeField]
		private InputPromptElement PrevPromptElement;

		// Token: 0x04000071 RID: 113
		[Header("State")]
		private bool RequestNextItem;

		// Token: 0x04000072 RID: 114
		private bool RequestPrevItem;

		// Token: 0x04000073 RID: 115
		private int DisplayedRewardID = -1;

		// Token: 0x04000074 RID: 116
		private NewsItemType DisplayedRewardType;

		// Token: 0x04000075 RID: 117
		private float GracePeriodTimeout;

		// Token: 0x02000033 RID: 51
		public class UpdateView : ResponsiveViewSystemBase<NewsUIView.ViewData, NewsUIView.ResponseData>
		{
			// Token: 0x06000074 RID: 116 RVA: 0x000057C0 File Offset: 0x000039C0
			protected override void OnUpdate()
			{
				NewsUIView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(NewsUIView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.reward = 0;
				CS$<>8__locals1.type = NewsItemType.Generic;
				CS$<>8__locals1.strength = default(PlantStrength);
				Entity entity;
				if (base.TryGetSingletonEntity<CNewsItemActive>(out entity))
				{
					CNewsItem component = base.GetComponent<CNewsItem>(entity);
					CS$<>8__locals1.reward = component.Reward;
					CS$<>8__locals1.type = component.Type;
					CS$<>8__locals1.strength = base.GetOrDefault<CPlant>(entity).Strength;
				}
				CS$<>8__locals1.move_to_next_item = false;
				CS$<>8__locals1.move_to_prev_item = false;
				ForEachLambdaJobDescription entities = base.Entities;
				NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				if (CS$<>8__locals1.move_to_prev_item)
				{
					Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CRequestMoveNewsItem) });
					base.EntityManager.SetComponentData<CRequestMoveNewsItem>(entity2, new CRequestMoveNewsItem
					{
						IsRewind = true
					});
					return;
				}
				if (CS$<>8__locals1.move_to_next_item)
				{
					base.EntityManager.CreateEntity(new ComponentType[] { typeof(CRequestMoveNewsItem) });
				}
			}

			// Token: 0x06000076 RID: 118 RVA: 0x000059E0 File Offset: 0x00003BE0
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = NewsUIView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000077 RID: 119 RVA: 0x00005A18 File Offset: 0x00003C18
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CNewsUIView>(),
					ComponentType.ReadOnly<CCapturedUserInput>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000076 RID: 118
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000077 RID: 119
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000036 RID: 54
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600007C RID: 124 RVA: 0x00005AB8 File Offset: 0x00003CB8
				internal void OriginalLambdaBody(Entity entity, in CNewsUIView info, in CLinkedView linked_view, in DynamicBuffer<CCapturedUserInput> input_users)
				{
					NewsUIView.UpdateView.<>c__DisplayClass0_1 CS$<>8__locals1 = new NewsUIView.UpdateView.<>c__DisplayClass0_1();
					List<PlayerInputData> list = this.<>4__this.EntityManager.GatherInputs(input_users);
					this.<>4__this.Router.BroadcastUpdate<NewsUIView.ViewData>(linked_view, new NewsUIView.ViewData
					{
						Inputs = list,
						RewardID = this.reward,
						Type = this.type,
						PlantStrength = this.strength
					}, MessageType.ViewUpdate);
					CS$<>8__locals1.result = default(NewsUIView.ResponseData);
					if (this.<>4__this.ApplyUpdates(linked_view.Identifier, delegate(NewsUIView.ResponseData data)
					{
						CS$<>8__locals1.result = data;
					}, true))
					{
						this.move_to_next_item |= CS$<>8__locals1.result.RequestNextItem;
						this.move_to_prev_item |= CS$<>8__locals1.result.RequestPrevItem;
					}
				}

				// Token: 0x0600007D RID: 125 RVA: 0x00005B94 File Offset: 0x00003D94
				public void ReadFromDisplayClass(ref NewsUIView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.reward = displayClass.reward;
					this.type = displayClass.type;
					this.strength = displayClass.strength;
					this.move_to_next_item = displayClass.move_to_next_item;
					this.move_to_prev_item = displayClass.move_to_prev_item;
				}

				// Token: 0x0600007E RID: 126 RVA: 0x00005BEC File Offset: 0x00003DEC
				public void WriteToDisplayClass(ref NewsUIView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.reward = this.reward;
					displayClass.type = this.type;
					displayClass.strength = this.strength;
					displayClass.move_to_next_item = this.move_to_next_item;
					displayClass.move_to_prev_item = this.move_to_prev_item;
				}

				// Token: 0x0600007F RID: 127 RVA: 0x00005C44 File Offset: 0x00003E44
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000080 RID: 128 RVA: 0x00005C88 File Offset: 0x00003E88
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						CNewsUIView cnewsUIView = runtimes.runtime_info.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						DynamicBuffer<CCapturedUserInput> dynamicBuffer = runtimes.runtime_input_users.For(i);
						this.OriginalLambdaBody(entity, in cnewsUIView, in ptr, in dynamicBuffer);
					}
				}

				// Token: 0x06000081 RID: 129 RVA: 0x00005D1A File Offset: 0x00003F1A
				public void ScheduleTimeInitialize(NewsUIView.UpdateView componentSystem, ref NewsUIView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000082 RID: 130 RVA: 0x00005D34 File Offset: 0x00003F34
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400007F RID: 127
				public NewsUIView.UpdateView <>4__this;

				// Token: 0x04000080 RID: 128
				public int reward;

				// Token: 0x04000081 RID: 129
				public NewsItemType type;

				// Token: 0x04000082 RID: 130
				public PlantStrength strength;

				// Token: 0x04000083 RID: 131
				public bool move_to_next_item;

				// Token: 0x04000084 RID: 132
				public bool move_to_prev_item;

				// Token: 0x04000085 RID: 133
				private NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000086 RID: 134
				[NativeDisableUnsafePtrRestriction]
				private unsafe NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000087 RID: 135
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000037 RID: 55
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000083 RID: 131 RVA: 0x00005D55 File Offset: 0x00003F55
					public void ScheduleTimeInitialize(NewsUIView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_input_users.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000084 RID: 132 RVA: 0x00005D8C File Offset: 0x00003F8C
					public NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_input_users = this.forParameter_input_users.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000088 RID: 136
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000089 RID: 137
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CNewsUIView> forParameter_info;

					// Token: 0x0400008A RID: 138
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400008B RID: 139
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput> forParameter_input_users;

					// Token: 0x02000038 RID: 56
					public struct Runtimes
					{
						// Token: 0x0400008C RID: 140
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400008D RID: 141
						public LambdaParameterValueProvider_IComponentData_Tag<CNewsUIView>.Runtime runtime_info;

						// Token: 0x0400008E RID: 142
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400008F RID: 143
						public LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput>.Runtime runtime_input_users;
					}
				}
			}
		}

		// Token: 0x02000039 RID: 57
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<NewsUIView.ViewData>
		{
			// Token: 0x06000085 RID: 133 RVA: 0x00005DFB File Offset: 0x00003FFB
			public bool IsChangedFrom(NewsUIView.ViewData check)
			{
				return true;
			}

			// Token: 0x04000090 RID: 144
			[Key(0)]
			public List<PlayerInputData> Inputs;

			// Token: 0x04000091 RID: 145
			[Key(1)]
			public int RewardID;

			// Token: 0x04000092 RID: 146
			[Key(2)]
			public NewsItemType Type;

			// Token: 0x04000093 RID: 147
			[Key(3)]
			public PlantStrength PlantStrength;
		}

		// Token: 0x0200003A RID: 58
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData
		{
			// Token: 0x04000094 RID: 148
			[Key(0)]
			public bool RequestNextItem;

			// Token: 0x04000095 RID: 149
			[Key(1)]
			public bool RequestPrevItem;
		}
	}
}
