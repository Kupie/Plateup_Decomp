using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.Modules;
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
	// Token: 0x0200010B RID: 267
	public class EndOfDayPopupView : InterfaceObjectView<EndOfDayPopupView.ViewData, EndOfDayPopupView.ResponseData>
	{
		// Token: 0x06000395 RID: 917 RVA: 0x0000F6A8 File Offset: 0x0000D8A8
		private void Start()
		{
			ViewStateCommunicator.Main.AddPopup(this);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000F6B5 File Offset: 0x0000D8B5
		protected override void OnDestroy()
		{
			base.OnDestroy();
			ViewStateCommunicator.Main.RemovePopup(this);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000F6C8 File Offset: 0x0000D8C8
		protected override void FirstUpdate(EndOfDayPopupView.ViewData view_data)
		{
			base.FirstUpdate(view_data);
			this.Data = view_data;
			this.ModuleList = new ModuleList();
			this.ModuleList.AddModule(this.Add<TextElement>(null).SetLabel(base.Localisation["DAY_END_DESCRIPTION"]).SetSize(this.DefaultElementSize.x, this.DefaultElementSize.y));
			this.ModuleList.AddModule(this.Add<SpacerElement>(null));
			this.ModuleList.AddModule(this.Add<LabelElement>(null).SetLabel(base.Localisation["MONEY_TITLE"]).SetSize(this.DefaultElementSize.x, this.DefaultElementSize.y));
			MoneyDisplayRow moneyDisplayRow = this.AddRow(base.Localisation["MONEY_TOTAL"], view_data.PopupData.Base + view_data.PopupData.PlayerBonus, true);
			int num = 0;
			for (int i = 0; i < view_data.Identifiers.Count; i++)
			{
				int num2 = view_data.Identifiers[i];
				int num3 = view_data.Amounts[i];
				GameDataObject gameDataObject;
				GameData.Main.TryGet<GameDataObject>(num2, out gameDataObject, false);
				Dish dish = gameDataObject as Dish;
				if (dish == null)
				{
					Appliance appliance = gameDataObject as Appliance;
					if (appliance == null)
					{
						MoneyTrackerText moneyTrackerText = gameDataObject as MoneyTrackerText;
						if (moneyTrackerText == null)
						{
							num += num3;
						}
						else
						{
							this.AddRow(moneyTrackerText.Name, num3, false);
						}
					}
					else
					{
						this.AddRow(appliance.Name, num3, false);
					}
				}
				else
				{
					this.AddRow(dish.Name, num3, false);
				}
			}
			if (num != 0)
			{
				this.AddRow(base.Localisation["MONEY_OTHER"], num, false);
			}
			this.ModuleList.AddModule(moneyDisplayRow);
			this.ModuleList.AddModule(this.Add<SpacerElement>(null));
			PanelElement panelElement = this.Add<PanelElement>(null);
			panelElement.SetTarget(this.ModuleList);
			this.PromptElement = panelElement.AddPrompt();
			(this.Consent = this.Add<ConsentElement>(null)).Attach(panelElement, 0.25f);
			this.Consent.Mode = ConsentElement.ConsentMode.AnyRequired;
			this.Consent.Setup(view_data.Inputs);
			Vector3 vector = -this.ModuleList.BoundingBox.center;
			Transform transform = this.Container.transform;
			vector.z = transform.localPosition.z;
			transform.localPosition = vector;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000F944 File Offset: 0x0000DB44
		private MoneyDisplayRow AddRow(string text, int value, bool is_sum_row = false)
		{
			MoneyDisplayRow moneyDisplayRow = this.Add<MoneyDisplayRow>(this.Container);
			moneyDisplayRow.SetValue(value).SetLabel(text);
			if (is_sum_row)
			{
				moneyDisplayRow.SetLine(true);
				this.SumRow = moneyDisplayRow;
			}
			else
			{
				this.ModuleList.AddModule(moneyDisplayRow);
				if (this.PreviousRow != null)
				{
					moneyDisplayRow.QueueAfter(this.PreviousRow);
				}
				else
				{
					moneyDisplayRow.StartLerp();
				}
				this.PreviousRow = moneyDisplayRow;
				if (this.SumRow != null)
				{
					this.SumRow.AddToSum(moneyDisplayRow);
				}
			}
			return moneyDisplayRow;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0000F9D2 File Offset: 0x0000DBD2
		private void FinishMoneyRows()
		{
			if (this.SumRow == null)
			{
				return;
			}
			this.SumRow.FinishNow();
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000F9F0 File Offset: 0x0000DBF0
		protected override void HandleUpdate(EndOfDayPopupView.ViewData view_data)
		{
			this.Consent.SetPlayers(view_data.Inputs);
			for (int i = 0; i < view_data.Inputs.Count; i++)
			{
				PlayerInputData playerInputData = view_data.Inputs[i];
				if (playerInputData.Input.State.MenuSelect == ButtonState.Pressed)
				{
					if (!this.SumRow.IsFinished())
					{
						this.SumRow.FinishNow();
						return;
					}
					this.Consent.SetConsent(playerInputData.PlayerID, !this.Consent.GetConsent(playerInputData.PlayerID));
				}
				if (playerInputData.Input.State.MenuCancel == ButtonState.Pressed)
				{
					this.Consent.SetConsent(playerInputData.PlayerID, false);
				}
			}
			this.PromptElement.SetButtonForAll(Controls.MenuSelect);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000FABD File Offset: 0x0000DCBD
		private void Update()
		{
			if (this.IsDismissed)
			{
				return;
			}
			if (this.Consent != null && this.Consent.IsCompleted)
			{
				this.IsDismissed = true;
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000FAEC File Offset: 0x0000DCEC
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.IsDismissed)
			{
				state = new EndOfDayPopupView.ResponseData
				{
					Dismiss = true
				};
			}
			return this.IsDismissed;
		}

		// Token: 0x0400025F RID: 607
		[Header("State")]
		private bool IsDismissed;

		// Token: 0x04000260 RID: 608
		private ConsentElement Consent;

		// Token: 0x04000261 RID: 609
		private InputPromptElement PromptElement;

		// Token: 0x04000262 RID: 610
		private EndOfDayPopupView.ViewData Data;

		// Token: 0x04000263 RID: 611
		private ModuleList ModuleList;

		// Token: 0x04000264 RID: 612
		protected Vector2 DefaultElementSize = new Vector2(4f, 0.6f);

		// Token: 0x04000265 RID: 613
		private MoneyDisplayRow PreviousRow;

		// Token: 0x04000266 RID: 614
		private MoneyDisplayRow SumRow;

		// Token: 0x0200010C RID: 268
		public class UpdateView : ResponsiveViewSystemBase<EndOfDayPopupView.ViewData, EndOfDayPopupView.ResponseData>
		{
			// Token: 0x0600039E RID: 926 RVA: 0x0000FB3F File Offset: 0x0000DD3F
			protected override void Initialise()
			{
				base.Initialise();
				base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CPopupEndDayData) }));
			}

			// Token: 0x0600039F RID: 927 RVA: 0x0000FB70 File Offset: 0x0000DD70
			protected override void OnUpdate()
			{
				EndOfDayPopupView.UpdateView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(EndOfDayPopupView.UpdateView.<>c__DisplayClass1_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.record = base.World.GetExistingSystem<MoneyTracker>().GetRecord();
				ForEachLambdaJobDescription entities = base.Entities;
				EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x060003A1 RID: 929 RVA: 0x0000FC38 File Offset: 0x0000DE38
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = EndOfDayPopupView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060003A2 RID: 930 RVA: 0x0000FC70 File Offset: 0x0000DE70
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<CPopup>(),
					ComponentType.ReadOnly<CPopupEndDayData>(),
					ComponentType.ReadOnly<CCapturedUserInput>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000267 RID: 615
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000268 RID: 616
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200010F RID: 271
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060003A7 RID: 935 RVA: 0x0000FD20 File Offset: 0x0000DF20
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CPopup popup_info, in CPopupEndDayData data, in CLinkedView linked_view, in DynamicBuffer<CCapturedUserInput> input_users)
				{
					EndOfDayPopupView.UpdateView.<>c__DisplayClass1_1 CS$<>8__locals1 = new EndOfDayPopupView.UpdateView.<>c__DisplayClass1_1();
					List<PlayerInputData> list = this.<>4__this.EntityManager.GatherInputs(input_users);
					this.<>4__this.SendUpdate(linked_view, new EndOfDayPopupView.ViewData
					{
						Inputs = list,
						PopupData = data,
						Identifiers = this.record.Identifiers,
						Amounts = this.record.Amounts
					}, MessageType.ViewUpdate, 0);
					CS$<>8__locals1.result = default(EndOfDayPopupView.ResponseData);
					if (this.<>4__this.ApplyUpdates(linked_view.Identifier, delegate(EndOfDayPopupView.ResponseData data)
					{
						CS$<>8__locals1.result = data;
					}, true) && CS$<>8__locals1.result.Dismiss)
					{
						popup_info.Dismiss = true;
					}
				}

				// Token: 0x060003A8 RID: 936 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
				public void ReadFromDisplayClass(ref EndOfDayPopupView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.record = displayClass.record;
				}

				// Token: 0x060003A9 RID: 937 RVA: 0x0000FE02 File Offset: 0x0000E002
				public void WriteToDisplayClass(ref EndOfDayPopupView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.record = this.record;
				}

				// Token: 0x060003AA RID: 938 RVA: 0x0000FE1C File Offset: 0x0000E01C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060003AB RID: 939 RVA: 0x0000FE60 File Offset: 0x0000E060
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CPopup ptr = ref runtimes.runtime_popup_info.For(i);
						ref CPopupEndDayData ptr2 = ref runtimes.runtime_data.For(i);
						ref CLinkedView ptr3 = ref runtimes.runtime_linked_view.For(i);
						DynamicBuffer<CCapturedUserInput> dynamicBuffer = runtimes.runtime_input_users.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, in ptr2, in ptr3, in dynamicBuffer);
					}
				}

				// Token: 0x060003AC RID: 940 RVA: 0x0000FF08 File Offset: 0x0000E108
				public void ScheduleTimeInitialize(EndOfDayPopupView.UpdateView componentSystem, ref EndOfDayPopupView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060003AD RID: 941 RVA: 0x0000FF20 File Offset: 0x0000E120
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400026C RID: 620
				public EndOfDayPopupView.UpdateView <>4__this;

				// Token: 0x0400026D RID: 621
				public CMoneyTrackRecord record;

				// Token: 0x0400026E RID: 622
				private EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400026F RID: 623
				[NativeDisableUnsafePtrRestriction]
				private unsafe EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000270 RID: 624
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000110 RID: 272
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060003AE RID: 942 RVA: 0x0000FF44 File Offset: 0x0000E144
					public void ScheduleTimeInitialize(EndOfDayPopupView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_popup_info.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_data.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_input_users.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060003AF RID: 943 RVA: 0x0000FFA0 File Offset: 0x0000E1A0
					public EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new EndOfDayPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_popup_info = this.forParameter_popup_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_data = this.forParameter_data.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_input_users = this.forParameter_input_users.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000271 RID: 625
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000272 RID: 626
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000273 RID: 627
					private LambdaParameterValueProvider_IComponentData<CPopup> forParameter_popup_info;

					// Token: 0x04000274 RID: 628
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CPopupEndDayData> forParameter_data;

					// Token: 0x04000275 RID: 629
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000276 RID: 630
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput> forParameter_input_users;

					// Token: 0x02000111 RID: 273
					public struct Runtimes
					{
						// Token: 0x04000277 RID: 631
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000278 RID: 632
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000279 RID: 633
						public LambdaParameterValueProvider_IComponentData<CPopup>.Runtime runtime_popup_info;

						// Token: 0x0400027A RID: 634
						public LambdaParameterValueProvider_IComponentData<CPopupEndDayData>.Runtime runtime_data;

						// Token: 0x0400027B RID: 635
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400027C RID: 636
						public LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput>.Runtime runtime_input_users;
					}
				}
			}
		}

		// Token: 0x02000112 RID: 274
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<EndOfDayPopupView.ViewData>
		{
			// Token: 0x060003B0 RID: 944 RVA: 0x0000F560 File Offset: 0x0000D760
			public bool IsChangedFrom(EndOfDayPopupView.ViewData check)
			{
				return true;
			}

			// Token: 0x0400027D RID: 637
			[Key(0)]
			public List<PlayerInputData> Inputs;

			// Token: 0x0400027E RID: 638
			[Key(1)]
			public CPopupEndDayData PopupData;

			// Token: 0x0400027F RID: 639
			[Key(2)]
			public DataObjectList Identifiers;

			// Token: 0x04000280 RID: 640
			[Key(3)]
			public DataObjectList Amounts;
		}

		// Token: 0x02000113 RID: 275
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData
		{
			// Token: 0x04000281 RID: 641
			[Key(0)]
			public bool Dismiss;
		}
	}
}
