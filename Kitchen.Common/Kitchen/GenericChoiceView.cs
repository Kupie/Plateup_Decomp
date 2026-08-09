using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Controllers;
using JetBrains.Annotations;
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
	// Token: 0x020001CC RID: 460
	[Serializable]
	public class GenericChoiceView : InterfaceObjectView<GenericChoiceView.ViewData, GenericChoiceView.ResponseData>
	{
		// Token: 0x060005F6 RID: 1526 RVA: 0x000182AB File Offset: 0x000164AB
		private void Start()
		{
			ViewStateCommunicator.Main.AddPopup(this);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000182B8 File Offset: 0x000164B8
		protected override void OnDestroy()
		{
			base.OnDestroy();
			ViewStateCommunicator.Main.RemovePopup(this);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x000182CC File Offset: 0x000164CC
		protected override void FirstUpdate(GenericChoiceView.ViewData view_data)
		{
			base.FirstUpdate(view_data);
			this.Data = view_data;
			TextPanelElement.Style style = TextPanelElement.Style.Default;
			PopupDetails popupDetails = default(PopupDetails);
			IManagedPopupData managedPopupData = view_data.PopupData;
			if (managedPopupData is CPopupRecipe)
			{
				CPopupRecipe cpopupRecipe = (CPopupRecipe)managedPopupData;
				style = TextPanelElement.Style.Recipe;
				Dish dish;
				if (GameData.Main.TryGet<Dish>(cpopupRecipe.ID, out dish, true))
				{
					popupDetails.Title = dish.Name;
					popupDetails.Description = base.Localisation[cpopupRecipe.ID] + "\n\n" + base.Localisation["TIP_RECIPE_MENU"];
				}
			}
			else
			{
				managedPopupData = view_data.PopupData;
				if (managedPopupData is CPopupSpeedrunCompleted)
				{
					CPopupSpeedrunCompleted cpopupSpeedrunCompleted = (CPopupSpeedrunCompleted)managedPopupData;
					popupDetails.Title = base.Localisation["STATS_COMPLETED_POPUP"];
					if (cpopupSpeedrunCompleted.PreviousBestMilliseconds == 0 || cpopupSpeedrunCompleted.ThisRunMilliseconds < cpopupSpeedrunCompleted.PreviousBestMilliseconds)
					{
						popupDetails.Description = "<align=\"center\">" + base.Localisation["STATS_PERSONAL_BEST"] + "</align><br>";
					}
					string text = SpeedrunScore.FromMilliseconds(cpopupSpeedrunCompleted.ThisRunMilliseconds).ToString();
					ref string ptr = ref popupDetails.Description;
					ptr = string.Concat(new string[]
					{
						ptr,
						"<align=\"center\">",
						base.Localisation["STATS_TIME"],
						":   ",
						text,
						"</align>"
					});
					if (cpopupSpeedrunCompleted.PreviousBestMilliseconds != 0)
					{
						string text2 = SpeedrunScore.FromMilliseconds(cpopupSpeedrunCompleted.PreviousBestMilliseconds).ToString();
						ptr = ref popupDetails.Description;
						ptr = string.Concat(new string[]
						{
							ptr,
							"<br><align=\"center\">",
							base.Localisation["STATS_PREV_BEST"],
							":   ",
							text2
						});
					}
				}
				else
				{
					managedPopupData = view_data.PopupData;
					PopupDetails popupDetails2;
					if (managedPopupData is CPopupFloat)
					{
						CPopupFloat cpopupFloat = (CPopupFloat)managedPopupData;
						popupDetails2 = base.Localisation[view_data.TextSet, (float)cpopupFloat.Value];
					}
					else
					{
						popupDetails2 = base.Localisation[view_data.TextSet];
					}
					popupDetails = popupDetails2;
				}
			}
			TextPanelElement textPanelElement = this.Add<TextPanelElement>(this.Container).SetStyle(style, Element.ThemeColour.Default).SetText(popupDetails.Title, popupDetails.Description);
			this.PromptElement = textPanelElement.AddPrompt();
			(this.Consent = this.Add<ConsentElement>(this.Container)).Attach(textPanelElement, 0.25f);
			if (view_data.Type == GenericChoiceType.OnlyAccept)
			{
				this.Consent.Mode = ConsentElement.ConsentMode.AnyRequired;
			}
			this.Consent.Setup(view_data.Inputs);
			if (view_data.Type != GenericChoiceType.OnlyAccept)
			{
				TextPanelElement textPanelElement2 = this.Add<TextPanelElement>(this.Container).SetStyle(TextPanelElement.Style.Button, Element.ThemeColour.Cancel).SetText(popupDetails.Title, popupDetails.Description);
				textPanelElement2.Position = new Vector2(0f, textPanelElement.BoundingBox.min.y - 1f);
				this.CancelPromptElement = textPanelElement2.AddPrompt();
				(this.CancelConsent = this.Add<ConsentElement>(this.Container)).Attach(textPanelElement2, 0.25f);
				textPanelElement2.SetText("", base.Localisation["POPUP_CANCEL"]);
				this.CancelConsent.Setup(view_data.Inputs);
			}
			this.IsUpdated = true;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001863C File Offset: 0x0001683C
		protected override void HandleUpdate(GenericChoiceView.ViewData view_data)
		{
			this.Consent.SetPlayers(view_data.Inputs);
			if (this.CancelConsent != null)
			{
				this.CancelConsent.SetPlayers(view_data.Inputs);
			}
			for (int i = 0; i < view_data.Inputs.Count; i++)
			{
				PlayerInputData playerInputData = view_data.Inputs[i];
				if (playerInputData.Input.State.MenuSelect == ButtonState.Pressed)
				{
					this.Consent.SetConsent(playerInputData.PlayerID, !this.Consent.GetConsent(playerInputData.PlayerID));
					if (view_data.Type == GenericChoiceType.AcceptOrConsentCancel && this.CancelConsent != null)
					{
						this.CancelConsent.SetConsent(playerInputData.PlayerID, false);
					}
				}
				if (view_data.Type == GenericChoiceType.AcceptOrCancel && playerInputData.Input.State.MenuCancel == ButtonState.Pressed)
				{
					this.Choice = GenericChoiceDecision.Cancel;
					return;
				}
				if (view_data.Type == GenericChoiceType.AcceptOrConsentCancel && playerInputData.Input.State.MenuCancel == ButtonState.Pressed)
				{
					this.Consent.SetConsent(playerInputData.PlayerID, false);
					if (this.CancelConsent != null)
					{
						this.CancelConsent.SetConsent(playerInputData.PlayerID, !this.CancelConsent.GetConsent(playerInputData.PlayerID));
					}
					return;
				}
			}
			this.PromptElement.SetButtonForAll(Controls.MenuSelect);
			if (this.CancelPromptElement != null)
			{
				this.CancelPromptElement.SetButtonForAll(Controls.MenuCancel);
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000187B8 File Offset: 0x000169B8
		private void Update()
		{
			if (this.Choice != GenericChoiceDecision.None)
			{
				return;
			}
			if (this.Consent != null && this.Consent.IsCompleted)
			{
				this.Choice = GenericChoiceDecision.Accept;
			}
			if (this.CancelConsent != null && this.CancelConsent.IsCompleted)
			{
				this.Choice = GenericChoiceDecision.Cancel;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00018814 File Offset: 0x00016A14
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.Choice != GenericChoiceDecision.None)
			{
				state = new GenericChoiceView.ResponseData
				{
					Choice = this.Choice
				};
			}
			return this.Choice > GenericChoiceDecision.None;
		}

		// Token: 0x040004F5 RID: 1269
		[Header("State")]
		private GenericChoiceDecision Choice;

		// Token: 0x040004F6 RID: 1270
		[UsedImplicitly]
		private bool IsUpdated;

		// Token: 0x040004F7 RID: 1271
		private ConsentElement Consent;

		// Token: 0x040004F8 RID: 1272
		private ConsentElement CancelConsent;

		// Token: 0x040004F9 RID: 1273
		private InputPromptElement PromptElement;

		// Token: 0x040004FA RID: 1274
		private InputPromptElement CancelPromptElement;

		// Token: 0x040004FB RID: 1275
		private GenericChoiceView.ViewData Data;

		// Token: 0x020001CD RID: 461
		public class UpdateView : ResponsiveViewSystemBase<GenericChoiceView.ViewData, GenericChoiceView.ResponseData>
		{
			// Token: 0x060005FD RID: 1533 RVA: 0x0001885C File Offset: 0x00016A5C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000600 RID: 1536 RVA: 0x000189DF File Offset: 0x00016BDF
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = GenericChoiceView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000601 RID: 1537 RVA: 0x00018A14 File Offset: 0x00016C14
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<CGenericChoicePopup>(),
					ComponentType.ReadWrite<CPopup>(),
					ComponentType.ReadOnly<CCapturedUserInput>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040004FC RID: 1276
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040004FD RID: 1277
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020001CF RID: 463
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000604 RID: 1540 RVA: 0x00018AB0 File Offset: 0x00016CB0
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CPopup popup_info, ref CGenericChoicePopup details, [In] ref CLinkedView linked_view, [In] ref DynamicBuffer<CCapturedUserInput> input_users)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, ref popup_info, ref details, in linked_view, in input_users);
				}

				// Token: 0x06000605 RID: 1541 RVA: 0x00018AD8 File Offset: 0x00016CD8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000606 RID: 1542 RVA: 0x00018B1C File Offset: 0x00016D1C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CPopup ptr = ref runtimes.runtime_popup_info.For(i);
						ref CGenericChoicePopup ptr2 = ref runtimes.runtime_details.For(i);
						ref CLinkedView ptr3 = ref runtimes.runtime_linked_view.For(i);
						DynamicBuffer<CCapturedUserInput> dynamicBuffer = runtimes.runtime_input_users.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, ref ptr2, ref ptr3, ref dynamicBuffer);
					}
				}

				// Token: 0x06000607 RID: 1543 RVA: 0x00018BC4 File Offset: 0x00016DC4
				public void ScheduleTimeInitialize(GenericChoiceView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000608 RID: 1544 RVA: 0x00018BDC File Offset: 0x00016DDC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040004FF RID: 1279
				public GenericChoiceView.UpdateView hostInstance;

				// Token: 0x04000500 RID: 1280
				private GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000501 RID: 1281
				[NativeDisableUnsafePtrRestriction]
				private unsafe GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000502 RID: 1282
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020001D0 RID: 464
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000609 RID: 1545 RVA: 0x00018C00 File Offset: 0x00016E00
					public void ScheduleTimeInitialize(GenericChoiceView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_popup_info.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_details.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_input_users.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600060A RID: 1546 RVA: 0x00018C5C File Offset: 0x00016E5C
					public GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new GenericChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_popup_info = this.forParameter_popup_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_details = this.forParameter_details.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_input_users = this.forParameter_input_users.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000503 RID: 1283
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000504 RID: 1284
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000505 RID: 1285
					private LambdaParameterValueProvider_IComponentData<CPopup> forParameter_popup_info;

					// Token: 0x04000506 RID: 1286
					private LambdaParameterValueProvider_IComponentData<CGenericChoicePopup> forParameter_details;

					// Token: 0x04000507 RID: 1287
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000508 RID: 1288
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput> forParameter_input_users;

					// Token: 0x020001D1 RID: 465
					public struct Runtimes
					{
						// Token: 0x04000509 RID: 1289
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400050A RID: 1290
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400050B RID: 1291
						public LambdaParameterValueProvider_IComponentData<CPopup>.Runtime runtime_popup_info;

						// Token: 0x0400050C RID: 1292
						public LambdaParameterValueProvider_IComponentData<CGenericChoicePopup>.Runtime runtime_details;

						// Token: 0x0400050D RID: 1293
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400050E RID: 1294
						public LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput>.Runtime runtime_input_users;
					}
				}
			}
		}

		// Token: 0x020001D2 RID: 466
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<GenericChoiceView.ViewData>
		{
			// Token: 0x0600060B RID: 1547 RVA: 0x000031ED File Offset: 0x000013ED
			public bool IsChangedFrom(GenericChoiceView.ViewData check)
			{
				return true;
			}

			// Token: 0x0400050F RID: 1295
			[Key(0)]
			public List<PlayerInputData> Inputs;

			// Token: 0x04000510 RID: 1296
			[Key(1)]
			public GenericChoiceType Type;

			// Token: 0x04000511 RID: 1297
			[Key(2)]
			public PopupType TextSet;

			// Token: 0x04000512 RID: 1298
			[Key(3)]
			public bool IsPaused;

			// Token: 0x04000513 RID: 1299
			[Key(4)]
			public IManagedPopupData PopupData;
		}

		// Token: 0x020001D3 RID: 467
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData
		{
			// Token: 0x04000514 RID: 1300
			[Key(0)]
			public GenericChoiceDecision Choice;
		}
	}
}
