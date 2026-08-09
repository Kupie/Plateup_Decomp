using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
	// Token: 0x020005FA RID: 1530
	[Serializable]
	public class UnlockSelectPopupView : ResponsiveObjectView<UnlockSelectPopupView.ViewData, UnlockSelectPopupView.ResponseData>
	{
		// Token: 0x0600117B RID: 4475 RVA: 0x0004B359 File Offset: 0x00049559
		private void Start()
		{
			ViewStateCommunicator.Main.AddPopup(this);
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x0004B366 File Offset: 0x00049566
		protected override void OnDestroy()
		{
			base.OnDestroy();
			ViewStateCommunicator.Main.RemovePopup(this);
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x0004B37C File Offset: 0x0004957C
		public override void Initialise()
		{
			base.Initialise();
			this.Card1 = ModuleDirectory.Add<UnlockCardElement>(base.transform, default(Vector2));
			this.Card1.transform.localPosition = new Vector3(-2.2f, -1.65f, 0f);
			this.BonusSetModule1.transform.localPosition = new Vector3(-5f, 1.7f, 0f);
			this.Recipe1 = ModuleDirectory.Add<TextPanelElement>(base.transform, new Vector2(-5.7f, -0.25f));
			this.Recipe1.SetVisible(false);
			this.Consent1 = ModuleDirectory.Add<ConsentElement>(base.transform, default(Vector2));
			this.Consent1.Attach(this.Card1, 0.5f);
			this.Card2 = ModuleDirectory.Add<UnlockCardElement>(base.transform, default(Vector2));
			this.Card2.transform.localPosition = new Vector3(2.2f, -1.65f, 0f);
			this.BonusSetModule2.transform.localPosition = new Vector3(5f, 1.7f, 0f);
			this.Recipe2 = ModuleDirectory.Add<TextPanelElement>(base.transform, new Vector2(5.7f, -0.25f));
			this.Recipe2.SetVisible(false);
			this.Consent2 = ModuleDirectory.Add<ConsentElement>(base.transform, default(Vector2));
			this.Consent2.Attach(this.Card2, 0.5f);
			this.Skip = ModuleDirectory.Add<PromptedButtonModule>(base.transform, default(Vector2));
			this.Skip.transform.localPosition = new Vector3(5.3f, -3.4f, 0f);
			this.Skip.AddConsent();
			this.Skip.SetButtonForAll(Controls.MenuDown);
			this.Skip.SetLabel(GameData.Main.GlobalLocalisation["BUTTON_SKIP_CARD"]);
			this.Reroll = ModuleDirectory.Add<PromptedButtonModule>(base.transform, default(Vector2));
			this.Reroll.transform.localPosition = new Vector3(5.3f, -2.4f, 0f);
			this.Reroll.AddConsent();
			this.Reroll.SetButtonForAll(Controls.MenuUp);
			this.Reroll.SetLabel(GameData.Main.GlobalLocalisation["BUTTON_REROLL_CARD"]);
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x0004B5FC File Offset: 0x000497FC
		private void SetupDecorationPanel(DecorationBonusSetElement element, Unlock unlock)
		{
			UnlockCard unlockCard = unlock as UnlockCard;
			if (unlockCard != null)
			{
				foreach (UnlockEffect unlockEffect in unlockCard.Effects)
				{
					ThemeAddEffect themeAddEffect = unlockEffect as ThemeAddEffect;
					if (themeAddEffect != null)
					{
						element.Set(themeAddEffect.AddsTheme);
						break;
					}
				}
			}
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x0004B668 File Offset: 0x00049868
		private void SetupRecipeInfo(TextPanelElement text, Unlock unlock)
		{
			if (text == null)
			{
				return;
			}
			text.SetVisible(false);
			Dish dish = unlock as Dish;
			if (dish != null && this.Recipes.Has(dish))
			{
				text.SetVisible(true);
				text.SetRecipe(dish);
				text.SetStyle(TextPanelElement.Style.Default, Element.ThemeColour.Default);
			}
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x0004B6B8 File Offset: 0x000498B8
		protected override void UpdateData(UnlockSelectPopupView.ViewData view_data)
		{
			bool flag = false;
			bool flag2 = false;
			if (!this.IsUpdated)
			{
				Unlock unlock;
				if (view_data.Unlocks.Length != 0 && GameData.Main.TryGet<Unlock>(view_data.Unlocks[0], out unlock, true))
				{
					this.Card1.SetUnlock(unlock);
					this.Bar.SetColour1(unlock.Colour);
					flag |= unlock.CardType == CardType.FranchiseTier;
					flag2 |= unlock.CardType == CardType.ThemeUnlock;
					this.SetupDecorationPanel(this.BonusSetModule1, unlock);
					this.SetupRecipeInfo(this.Recipe1, unlock);
				}
				else
				{
					this.Card1.SetUnlock(null);
				}
				if (view_data.Unlocks.Length > 1 && GameData.Main.TryGet<Unlock>(view_data.Unlocks[1], out unlock, true))
				{
					flag |= unlock.CardType == CardType.FranchiseTier;
					flag2 |= unlock.CardType == CardType.ThemeUnlock;
					this.Card2.SetUnlock(unlock);
					this.Bar.SetColour2(unlock.Colour);
					this.SetupDecorationPanel(this.BonusSetModule2, unlock);
					this.SetupRecipeInfo(this.Recipe2, unlock);
					this.IsSingleCardMode = false;
				}
				else
				{
					this.Card2.SetUnlock(null);
					this.IsSingleCardMode = true;
					this.Card2.gameObject.SetActive(false);
					this.Card1.Position = new Vector2(0f, this.Card1.Position.y);
					this.Consent1.Position = new Vector2(0f, this.Consent1.Position.y);
				}
				this.Consent1.Setup(view_data.Inputs);
				this.Consent2.Setup(view_data.Inputs);
				this.Skip.Consent.Setup(view_data.Inputs);
				this.Reroll.Consent.Setup(view_data.Inputs);
				if ((view_data.Actions & UnlockSelectPopupView.Actions.Skip) == UnlockSelectPopupView.Actions.None)
				{
					this.Skip.Hide();
				}
				if ((view_data.Actions & UnlockSelectPopupView.Actions.Reroll) == UnlockSelectPopupView.Actions.None)
				{
					this.Reroll.Hide();
				}
				this.IsUpdated = true;
				if (this.Description != null)
				{
					if (this.IsSingleCardMode)
					{
						this.Description.text = GameData.Main.GlobalLocalisation["TIP_CARD_MENU"];
					}
					else
					{
						if (view_data.Type == UnlockRewardType.Standard)
						{
							this.Description.text = GameData.Main.GlobalLocalisation.Text[flag2 ? "THEME_UNLOCKED" : (flag ? "FRANCHISE_CARD_UNLOCKED" : "CARD_UNLOCKED")];
						}
						else
						{
							this.Description.text = "";
						}
						this.Description.text = this.Description.text + "\n\n" + GameData.Main.GlobalLocalisation["TIP_CARD_MENU"];
					}
				}
			}
			else
			{
				this.Consent1.SetPlayers(view_data.Inputs);
				this.Consent2.SetPlayers(view_data.Inputs);
				this.Skip.Consent.SetPlayers(view_data.Inputs);
				this.Reroll.Consent.SetPlayers(view_data.Inputs);
			}
			UnlockSelectPopupView.Choice choice = UnlockSelectPopupView.Choice.None;
			for (int i = 0; i < view_data.Inputs.Count; i++)
			{
				PlayerInputData playerInputData = view_data.Inputs[i];
				int playerID = playerInputData.PlayerID;
				UnlockSelectPopupView.<>c__DisplayClass26_0 CS$<>8__locals1;
				CS$<>8__locals1.choice = (this.Consent1.GetConsent(playerID) ? UnlockSelectPopupView.Choice.LeftCard : (this.Consent2.GetConsent(playerID) ? UnlockSelectPopupView.Choice.RightCard : (this.Reroll.Consent.GetConsent(playerID) ? UnlockSelectPopupView.Choice.Reroll : (this.Skip.Consent.GetConsent(playerID) ? UnlockSelectPopupView.Choice.Skip : UnlockSelectPopupView.Choice.None))));
				if (this.IsSingleCardMode)
				{
					if (playerInputData.Input.State.MenuSelect == ButtonState.Pressed || playerInputData.Input.State.MenuLeft == ButtonState.Pressed || playerInputData.Input.State.MenuRight == ButtonState.Pressed)
					{
						CS$<>8__locals1.choice = UnlockSelectPopupView.Choice.LeftCard;
					}
				}
				else
				{
					UnlockSelectPopupView.<UpdateData>g__check|26_0(playerInputData.Input.State.MenuLeft, UnlockSelectPopupView.Choice.LeftCard, ref CS$<>8__locals1);
					UnlockSelectPopupView.<UpdateData>g__check|26_0(playerInputData.Input.State.MenuRight, UnlockSelectPopupView.Choice.RightCard, ref CS$<>8__locals1);
				}
				if ((view_data.Actions & UnlockSelectPopupView.Actions.Reroll) != UnlockSelectPopupView.Actions.None)
				{
					UnlockSelectPopupView.<UpdateData>g__check|26_0(playerInputData.Input.State.MenuUp, UnlockSelectPopupView.Choice.Reroll, ref CS$<>8__locals1);
				}
				if ((view_data.Actions & UnlockSelectPopupView.Actions.Skip) != UnlockSelectPopupView.Actions.None)
				{
					UnlockSelectPopupView.<UpdateData>g__check|26_0(playerInputData.Input.State.MenuDown, UnlockSelectPopupView.Choice.Skip, ref CS$<>8__locals1);
				}
				if (playerInputData.Input.State.MenuCancel == ButtonState.Pressed)
				{
					CS$<>8__locals1.choice = UnlockSelectPopupView.Choice.None;
				}
				this.Consent1.SetConsent(playerID, CS$<>8__locals1.choice == UnlockSelectPopupView.Choice.LeftCard);
				this.Consent2.SetConsent(playerID, CS$<>8__locals1.choice == UnlockSelectPopupView.Choice.RightCard);
				this.Reroll.Consent.SetConsent(playerID, CS$<>8__locals1.choice == UnlockSelectPopupView.Choice.Reroll);
				this.Skip.Consent.SetConsent(playerID, CS$<>8__locals1.choice == UnlockSelectPopupView.Choice.Skip);
				if (choice == UnlockSelectPopupView.Choice.None)
				{
					choice = CS$<>8__locals1.choice;
				}
				if (choice != CS$<>8__locals1.choice)
				{
					choice = UnlockSelectPopupView.Choice.NoConsensus;
				}
			}
			if (view_data.TwitchVotes != null && view_data.TwitchVotes.Length == 2 && (view_data.TwitchVotes[0] > 0 || view_data.TwitchVotes[1] > 0))
			{
				this.Bar.gameObject.SetActive(true);
				this.Bar.SetValues(view_data.TwitchVotes[0], view_data.TwitchVotes[1], view_data.PollProgress);
				if (view_data.VoteComplete)
				{
					int num = view_data.TwitchVotes[0] - view_data.TwitchVotes[1];
					if (num != 0)
					{
						if (view_data.VoteIsForced)
						{
							this.Consent1.FillSpeed = 0.25f;
							this.Consent2.FillSpeed = 0.25f;
							this.Consent1.SetAllConsents(num > 0);
							this.Consent2.SetAllConsents(num < 0);
						}
						this.Bar.SetColour1((num > 0) ? new Color(0.5f, 0.87f, 0.25f) : new Color(0.75f, 0.29f, 0.53f));
						this.Bar.SetColour2((num > 0) ? new Color(0.75f, 0.29f, 0.53f) : new Color(0.5f, 0.87f, 0.25f));
						return;
					}
					this.Bar.SetColour1(new Color(0.93f, 0.8f, 0.16f));
					this.Bar.SetColour2(new Color(0.93f, 0.8f, 0.16f));
					return;
				}
			}
			else
			{
				this.Bar.gameObject.SetActive(false);
			}
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x0004BD54 File Offset: 0x00049F54
		private void Update()
		{
			if (this.Consensus > UnlockSelectPopupView.Choice.None)
			{
				return;
			}
			if (this.Consent1.IsCompleted)
			{
				this.Consensus = UnlockSelectPopupView.Choice.LeftCard;
			}
			if (this.Consent2.IsCompleted)
			{
				this.Consensus = UnlockSelectPopupView.Choice.RightCard;
			}
			if (this.Reroll.Consent.IsCompleted)
			{
				this.Consensus = UnlockSelectPopupView.Choice.Reroll;
			}
			if (this.Skip.Consent.IsCompleted)
			{
				this.Consensus = UnlockSelectPopupView.Choice.Skip;
			}
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x0004BDC8 File Offset: 0x00049FC8
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.Consensus == UnlockSelectPopupView.Choice.None || this.Consensus == UnlockSelectPopupView.Choice.NoConsensus)
			{
				return false;
			}
			state = new UnlockSelectPopupView.ResponseData
			{
				Consensus = this.Consensus
			};
			return true;
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x0004BE11 File Offset: 0x0004A011
		[CompilerGenerated]
		internal static void <UpdateData>g__check|26_0(ButtonState button, UnlockSelectPopupView.Choice intended_choice, ref UnlockSelectPopupView.<>c__DisplayClass26_0 A_2)
		{
			if (button != ButtonState.Pressed)
			{
				return;
			}
			A_2.choice = ((A_2.choice != intended_choice) ? intended_choice : UnlockSelectPopupView.Choice.None);
		}

		// Token: 0x04001129 RID: 4393
		[Header("References")]
		[SerializeField]
		private TextMeshPro Description;

		// Token: 0x0400112A RID: 4394
		[SerializeField]
		private VoteBar Bar;

		// Token: 0x0400112B RID: 4395
		[SerializeField]
		private DecorationBonusSetElement BonusSetModule1;

		// Token: 0x0400112C RID: 4396
		[SerializeField]
		private DecorationBonusSetElement BonusSetModule2;

		// Token: 0x0400112D RID: 4397
		[SerializeField]
		private TextPanelElement Recipe1;

		// Token: 0x0400112E RID: 4398
		[SerializeField]
		private TextPanelElement Recipe2;

		// Token: 0x0400112F RID: 4399
		[SerializeField]
		private RecipeLocalisation Recipes;

		// Token: 0x04001130 RID: 4400
		[Header("State")]
		private bool IsUpdated;

		// Token: 0x04001131 RID: 4401
		private UnlockSelectPopupView.Choice Consensus;

		// Token: 0x04001132 RID: 4402
		private UnlockCardElement Card1;

		// Token: 0x04001133 RID: 4403
		private UnlockCardElement Card2;

		// Token: 0x04001134 RID: 4404
		private PromptedButtonModule Reroll;

		// Token: 0x04001135 RID: 4405
		private PromptedButtonModule Skip;

		// Token: 0x04001136 RID: 4406
		private ConsentElement Consent1;

		// Token: 0x04001137 RID: 4407
		private ConsentElement Consent2;

		// Token: 0x04001138 RID: 4408
		private bool IsSingleCardMode;

		// Token: 0x020005FB RID: 1531
		public class UpdateView : ResponsiveViewSystemBase<UnlockSelectPopupView.ViewData, UnlockSelectPopupView.ResponseData>
		{
			// Token: 0x06001185 RID: 4485 RVA: 0x0004BE2C File Offset: 0x0004A02C
			protected override void OnUpdate()
			{
				UnlockSelectPopupView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UnlockSelectPopupView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
				CS$<>8__locals1.available_actions = base.GetOrDefault<SCardActionDetails>();
				ForEachLambdaJobDescription entities = base.Entities;
				UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06001187 RID: 4487 RVA: 0x0004BF00 File Offset: 0x0004A100
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = UnlockSelectPopupView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06001188 RID: 4488 RVA: 0x0004BF38 File Offset: 0x0004A138
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CUnlockSelectPopup>(),
					ComponentType.ReadWrite<CPopup>(),
					ComponentType.ReadOnly<CUnlockSelectPopupOption>(),
					ComponentType.ReadOnly<CCapturedUserInput>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04001139 RID: 4409
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400113A RID: 4410
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020005FE RID: 1534
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600118D RID: 4493 RVA: 0x0004BFF8 File Offset: 0x0004A1F8
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CPopup popup_info, in CLinkedView linked_view, in DynamicBuffer<CUnlockSelectPopupOption> unlocks, in DynamicBuffer<CCapturedUserInput> input_users)
				{
					UnlockSelectPopupView.UpdateView.<>c__DisplayClass0_1 CS$<>8__locals1 = new UnlockSelectPopupView.UpdateView.<>c__DisplayClass0_1();
					List<PlayerInputData> list = this.<>4__this.EntityManager.GatherInputs(input_users);
					DynamicBuffer<CUnlockSelectPopupOption> dynamicBuffer = unlocks;
					int length = dynamicBuffer.Length;
					int[] array = new int[length];
					for (int i = 0; i < length; i++)
					{
						int[] array2 = array;
						int num = i;
						dynamicBuffer = unlocks;
						array2[num] = dynamicBuffer[i].ID;
					}
					int[] array3 = new int[length];
					bool flag = false;
					bool flag2 = false;
					float num2 = 1f;
					int num3 = 0;
					for (;;)
					{
						int num4 = num3;
						dynamicBuffer = unlocks;
						if (num4 >= dynamicBuffer.Length)
						{
							break;
						}
						dynamicBuffer = unlocks;
						CUnlockSelectPopupOption cunlockSelectPopupOption = dynamicBuffer[num3];
						CPollRequested cpollRequested;
						if (this.<>4__this.Require<CPollRequested>(cunlockSelectPopupOption.Entity, out cpollRequested))
						{
							array3[num3] = cpollRequested.Votes;
							flag |= cpollRequested.IsComplete;
							flag2 |= cpollRequested.IsForced;
							num2 = cpollRequested.PollProgress;
						}
						num3++;
					}
					CUnlockSelectPopupType cunlockSelectPopupType;
					this.<>4__this.Require<CUnlockSelectPopupType>(entity, out cunlockSelectPopupType);
					UnlockSelectPopupView.Actions actions = UnlockSelectPopupView.Actions.None;
					if (array.Length > 1)
					{
						if (this.available_actions.CanReroll)
						{
							actions |= UnlockSelectPopupView.Actions.Reroll;
						}
						if (this.available_actions.CanSkip)
						{
							actions |= UnlockSelectPopupView.Actions.Skip;
						}
					}
					this.<>4__this.Router.BroadcastUpdate<UnlockSelectPopupView.ViewData>(linked_view, new UnlockSelectPopupView.ViewData
					{
						Inputs = list,
						Unlocks = array,
						TwitchVotes = array3,
						VoteComplete = flag,
						VoteIsForced = flag2,
						PollProgress = num2,
						Type = cunlockSelectPopupType.RewardType,
						Actions = actions
					}, MessageType.ViewUpdate);
					CS$<>8__locals1.result = default(UnlockSelectPopupView.ResponseData);
					if (this.<>4__this.ApplyUpdates(linked_view.Identifier, delegate(UnlockSelectPopupView.ResponseData data)
					{
						CS$<>8__locals1.result = data;
					}, true))
					{
						switch (CS$<>8__locals1.result.Consensus)
						{
						case UnlockSelectPopupView.Choice.LeftCard:
						{
							CUnlockSelectPopupResult cunlockSelectPopupResult = default(CUnlockSelectPopupResult);
							dynamicBuffer = unlocks;
							cunlockSelectPopupResult.Selection = dynamicBuffer[0].Entity;
							this.ecb.AddComponent<CUnlockSelectPopupResult>(entity, cunlockSelectPopupResult);
							return;
						}
						case UnlockSelectPopupView.Choice.RightCard:
						{
							CUnlockSelectPopupResult cunlockSelectPopupResult = default(CUnlockSelectPopupResult);
							dynamicBuffer = unlocks;
							cunlockSelectPopupResult.Selection = dynamicBuffer[1].Entity;
							this.ecb.AddComponent<CUnlockSelectPopupResult>(entity, cunlockSelectPopupResult);
							return;
						}
						case UnlockSelectPopupView.Choice.Reroll:
						case UnlockSelectPopupView.Choice.Skip:
							this.ecb.AddComponent<CUnlockSelectAction>(entity, new CUnlockSelectAction
							{
								RequestReroll = (CS$<>8__locals1.result.Consensus == UnlockSelectPopupView.Choice.Reroll),
								RequestSkip = (CS$<>8__locals1.result.Consensus == UnlockSelectPopupView.Choice.Skip)
							});
							break;
						default:
							return;
						}
					}
				}

				// Token: 0x0600118E RID: 4494 RVA: 0x0004C2A0 File Offset: 0x0004A4A0
				public void ReadFromDisplayClass(ref UnlockSelectPopupView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.available_actions = displayClass.available_actions;
					this.ecb = displayClass.ecb;
				}

				// Token: 0x0600118F RID: 4495 RVA: 0x0004C2C6 File Offset: 0x0004A4C6
				public void WriteToDisplayClass(ref UnlockSelectPopupView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.available_actions = this.available_actions;
					displayClass.ecb = this.ecb;
				}

				// Token: 0x06001190 RID: 4496 RVA: 0x0004C2EC File Offset: 0x0004A4EC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06001191 RID: 4497 RVA: 0x0004C330 File Offset: 0x0004A530
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CPopup ptr = ref runtimes.runtime_popup_info.For(i);
						ref CLinkedView ptr2 = ref runtimes.runtime_linked_view.For(i);
						DynamicBuffer<CUnlockSelectPopupOption> dynamicBuffer = runtimes.runtime_unlocks.For(i);
						DynamicBuffer<CCapturedUserInput> dynamicBuffer2 = runtimes.runtime_input_users.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, in ptr2, in dynamicBuffer, in dynamicBuffer2);
					}
				}

				// Token: 0x06001192 RID: 4498 RVA: 0x0004C3E0 File Offset: 0x0004A5E0
				public void ScheduleTimeInitialize(UnlockSelectPopupView.UpdateView componentSystem, ref UnlockSelectPopupView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06001193 RID: 4499 RVA: 0x0004C3F8 File Offset: 0x0004A5F8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400113F RID: 4415
				public UnlockSelectPopupView.UpdateView <>4__this;

				// Token: 0x04001140 RID: 4416
				public SCardActionDetails available_actions;

				// Token: 0x04001141 RID: 4417
				public EntityCommandBuffer ecb;

				// Token: 0x04001142 RID: 4418
				private UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04001143 RID: 4419
				[NativeDisableUnsafePtrRestriction]
				private unsafe UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04001144 RID: 4420
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020005FF RID: 1535
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06001194 RID: 4500 RVA: 0x0004C41C File Offset: 0x0004A61C
					public void ScheduleTimeInitialize(UnlockSelectPopupView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_popup_info.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_unlocks.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_input_users.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06001195 RID: 4501 RVA: 0x0004C478 File Offset: 0x0004A678
					public UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new UnlockSelectPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_popup_info = this.forParameter_popup_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_unlocks = this.forParameter_unlocks.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_input_users = this.forParameter_input_users.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04001145 RID: 4421
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04001146 RID: 4422
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04001147 RID: 4423
					private LambdaParameterValueProvider_IComponentData<CPopup> forParameter_popup_info;

					// Token: 0x04001148 RID: 4424
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04001149 RID: 4425
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CUnlockSelectPopupOption> forParameter_unlocks;

					// Token: 0x0400114A RID: 4426
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput> forParameter_input_users;

					// Token: 0x02000600 RID: 1536
					public struct Runtimes
					{
						// Token: 0x0400114B RID: 4427
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400114C RID: 4428
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400114D RID: 4429
						public LambdaParameterValueProvider_IComponentData<CPopup>.Runtime runtime_popup_info;

						// Token: 0x0400114E RID: 4430
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400114F RID: 4431
						public LambdaParameterValueProvider_DynamicBuffer<CUnlockSelectPopupOption>.Runtime runtime_unlocks;

						// Token: 0x04001150 RID: 4432
						public LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput>.Runtime runtime_input_users;
					}
				}
			}
		}

		// Token: 0x02000601 RID: 1537
		[Flags]
		public enum Actions
		{
			// Token: 0x04001152 RID: 4434
			None = 0,
			// Token: 0x04001153 RID: 4435
			Reroll = 1,
			// Token: 0x04001154 RID: 4436
			Skip = 2
		}

		// Token: 0x02000602 RID: 1538
		public enum Choice
		{
			// Token: 0x04001156 RID: 4438
			None,
			// Token: 0x04001157 RID: 4439
			LeftCard,
			// Token: 0x04001158 RID: 4440
			RightCard,
			// Token: 0x04001159 RID: 4441
			Reroll,
			// Token: 0x0400115A RID: 4442
			Skip,
			// Token: 0x0400115B RID: 4443
			NoConsensus
		}

		// Token: 0x02000603 RID: 1539
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<UnlockSelectPopupView.ViewData>
		{
			// Token: 0x06001196 RID: 4502 RVA: 0x00003F02 File Offset: 0x00002102
			public bool IsChangedFrom(UnlockSelectPopupView.ViewData check)
			{
				return true;
			}

			// Token: 0x0400115C RID: 4444
			[Key(0)]
			public List<PlayerInputData> Inputs;

			// Token: 0x0400115D RID: 4445
			[Key(1)]
			public int[] Unlocks;

			// Token: 0x0400115E RID: 4446
			[Key(2)]
			public int[] TwitchVotes;

			// Token: 0x0400115F RID: 4447
			[Key(3)]
			public bool VoteComplete;

			// Token: 0x04001160 RID: 4448
			[Key(4)]
			public bool VoteIsForced;

			// Token: 0x04001161 RID: 4449
			[Key(5)]
			public float PollProgress;

			// Token: 0x04001162 RID: 4450
			[Key(6)]
			public UnlockRewardType Type;

			// Token: 0x04001163 RID: 4451
			[Key(7)]
			public UnlockSelectPopupView.Actions Actions;
		}

		// Token: 0x02000604 RID: 1540
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData
		{
			// Token: 0x04001164 RID: 4452
			[Key(0)]
			public UnlockSelectPopupView.Choice Consensus;
		}
	}
}
