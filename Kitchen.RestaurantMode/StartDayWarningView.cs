using System;
using System.Collections.Generic;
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
using UnityEngine.Serialization;

namespace Kitchen
{
	// Token: 0x02000114 RID: 276
	[Serializable]
	public class StartDayWarningView : BaseDismissableView<StartDayWarningView.ViewData, StartDayWarningView.ResponseData>
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0001003B File Offset: 0x0000E23B
		public override bool IsComplete
		{
			get
			{
				return this.Data.Inputs != null && this.Data.Inputs.Count > 0 && this.ConsentElement.IsCompleted;
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001006C File Offset: 0x0000E26C
		[UsedImplicitly]
		private void SetNextWarning()
		{
			this.Animator.SetBool(StartDayWarningView.Transition, false);
			this.Animator.SetBool(StartDayWarningView.Hide, false);
			this.SetWarningColour(this.Data.WarningLevel);
			if (this.Data.Warning == StartDayWarning.Ready || this.Data.Warning == StartDayWarning.PlayersNotReady)
			{
				this.Animator.SetBool(StartDayWarningView.Ready, true);
				return;
			}
			GenericLocalisationStruct genericLocalisationStruct;
			if (base.Localisation.StartDayWarningLocalisation.Text.TryGetValue(this.Data.Warning, out genericLocalisationStruct))
			{
				this.Animator.SetBool(StartDayWarningView.Ready, false);
				this.SetLocalisation(genericLocalisationStruct);
				return;
			}
			this.Animator.SetBool(StartDayWarningView.Hide, true);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00010128 File Offset: 0x0000E328
		private void SetWarningColour(WarningLevel level)
		{
			foreach (StartDayWarningView.WarningPairs warningPairs in this.WarningColours)
			{
				if (level == warningPairs.Level)
				{
					this.NameLocalisation.SetColour(warningPairs.Colour);
				}
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00010190 File Offset: 0x0000E390
		private void SetLocalisation(GenericLocalisationStruct text)
		{
			this.NameLocalisation.Set(text);
			this.DescriptionLocalisation.Set(text);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x000101AC File Offset: 0x0000E3AC
		protected override void UpdateData(StartDayWarningView.ViewData view_data)
		{
			if (this.Data.Warning != view_data.Warning)
			{
				this.Animator.SetBool(StartDayWarningView.Transition, true);
			}
			this.ConsentElement.SetPlayers(view_data.Inputs);
			this.Data = view_data;
			base.gameObject.SetActive(view_data.IsNight);
			bool flag = false;
			if ((view_data.Warning != StartDayWarning.PlayersNotReady && view_data.Warning != StartDayWarning.Ready) || !this.IsUpdated)
			{
				this.ConsentElement.ClearConsents();
				flag = true;
				this.IsUpdated = true;
			}
			if (!view_data.Paused && !flag)
			{
				for (int i = 0; i < view_data.Inputs.Count; i++)
				{
					PlayerInputData playerInputData = view_data.Inputs[i];
					if (playerInputData.Input.State.SecondaryAction1 == ButtonState.Pressed)
					{
						this.ConsentElement.SetConsent(playerInputData.PlayerID, !this.ConsentElement.GetConsent(playerInputData.PlayerID));
					}
					else if (playerInputData.Input.State.IsUnconsenting || playerInputData.Input.IsCaptured || playerInputData.Input.State.Request == GameStateRequest.InLocalMenu)
					{
						this.ConsentElement.SetConsent(playerInputData.PlayerID, false);
					}
				}
			}
			foreach (int num in view_data.ClearReadyState)
			{
				this.ConsentElement.SetConsent(num, false);
			}
			this.PromptElement.SetButtonForAll(Controls.Interact3);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0001034C File Offset: 0x0000E54C
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.IsComplete || this.IsComplete != this.ReportedState)
			{
				this.ReportedState = this.IsComplete;
				state = new StartDayWarningView.ResponseData
				{
					IsComplete = this.IsComplete
				};
				return true;
			}
			return false;
		}

		// Token: 0x04000282 RID: 642
		[Header("Configuration")]
		[SerializeField]
		private List<StartDayWarningView.WarningPairs> WarningColours = new List<StartDayWarningView.WarningPairs>();

		// Token: 0x04000283 RID: 643
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000284 RID: 644
		[SerializeField]
		private InputPromptElement PromptElement;

		// Token: 0x04000285 RID: 645
		[FormerlySerializedAs("ConsentModule")]
		[SerializeField]
		private ConsentElement ConsentElement;

		// Token: 0x04000286 RID: 646
		[SerializeField]
		private AutoLocal NameLocalisation;

		// Token: 0x04000287 RID: 647
		[SerializeField]
		private AutoLocal DescriptionLocalisation;

		// Token: 0x04000288 RID: 648
		[Header("State")]
		private StartDayWarningView.ViewData Data;

		// Token: 0x04000289 RID: 649
		private bool IsUpdated;

		// Token: 0x0400028A RID: 650
		private bool ReportedState;

		// Token: 0x0400028B RID: 651
		private static readonly int Transition = Animator.StringToHash("Transition");

		// Token: 0x0400028C RID: 652
		private static readonly int Ready = Animator.StringToHash("Ready");

		// Token: 0x0400028D RID: 653
		private static readonly int Hide = Animator.StringToHash("Hide");

		// Token: 0x02000115 RID: 277
		public class UpdateView : ResponsiveViewSystemBase<StartDayWarningView.ViewData, StartDayWarningView.ResponseData>
		{
			// Token: 0x060003B9 RID: 953 RVA: 0x000103E0 File Offset: 0x0000E5E0
			protected override void Initialise()
			{
				base.Initialise();
				this.HoldingSomething = base.GetEntityQuery(new ComponentType[]
				{
					typeof(CHeldAppliance),
					typeof(CHeldBy)
				});
			}

			// Token: 0x060003BA RID: 954 RVA: 0x00010434 File Offset: 0x0000E634
			protected override void OnUpdate()
			{
				StartDayWarningView.UpdateView.<>c__DisplayClass3_0 CS$<>8__locals1 = default(StartDayWarningView.UpdateView.<>c__DisplayClass3_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.is_paused = base.Time.IsPaused;
				this.ClearPlayerReady.Clear();
				using (NativeArray<CHeldBy> nativeArray = this.HoldingSomething.ToComponentDataArray<CHeldBy>(Allocator.Temp))
				{
					foreach (CHeldBy cheldBy in nativeArray)
					{
						CPlayer cplayer;
						if (base.Require<CPlayer>(cheldBy.Holder, out cplayer))
						{
							this.ClearPlayerReady.Add(cplayer.ID);
						}
					}
					ForEachLambdaJobDescription entities = base.Entities;
					StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
					<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
					base.CompleteDependency();
					EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
					InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
					this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
					try
					{
						InternalCompilerInterface.RunJobChunk<StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
					}
					finally
					{
						this.<>OnUpdate_LambdaJob0_profilerMarker.End();
					}
					<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				}
			}

			// Token: 0x060003BC RID: 956 RVA: 0x000105C7 File Offset: 0x0000E7C7
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = StartDayWarningView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060003BD RID: 957 RVA: 0x000105FC File Offset: 0x0000E7FC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<CPlayersReadyToStart>(),
					ComponentType.ReadOnly<SStartDayWarnings>(),
					ComponentType.ReadOnly<CCapturedUserInput>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400028E RID: 654
			private EntityQuery HoldingSomething;

			// Token: 0x0400028F RID: 655
			private HashSet<int> ClearPlayerReady = new HashSet<int>();

			// Token: 0x04000290 RID: 656
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000291 RID: 657
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000118 RID: 280
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060003C2 RID: 962 RVA: 0x000106AC File Offset: 0x0000E8AC
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CPlayersReadyToStart ready, in CLinkedView linked_view, in SStartDayWarnings warning, in DynamicBuffer<CCapturedUserInput> input_users)
				{
					StartDayWarningView.UpdateView.<>c__DisplayClass3_1 CS$<>8__locals1 = new StartDayWarningView.UpdateView.<>c__DisplayClass3_1();
					List<PlayerInputData> list = this.<>4__this.EntityManager.GatherInputs(input_users);
					SStartDayWarnings sstartDayWarnings = warning;
					ValueTuple<StartDayWarning, WarningLevel> primary = sstartDayWarnings.Primary;
					this.<>4__this.SendUpdate(linked_view, new StartDayWarningView.ViewData
					{
						Warning = primary.Item1,
						WarningLevel = primary.Item2,
						Inputs = list,
						Paused = this.is_paused,
						IsNight = this.<>4__this.HasSingleton<SIsNightTime>(),
						ClearReadyState = this.<>4__this.ClearPlayerReady
					}, MessageType.ViewUpdate, 0);
					CS$<>8__locals1.result = default(StartDayWarningView.ResponseData);
					if (this.<>4__this.ApplyUpdates(linked_view.Identifier, delegate(StartDayWarningView.ResponseData data)
					{
						CS$<>8__locals1.result = data;
					}, true))
					{
						ready.Ready = CS$<>8__locals1.result.IsComplete;
					}
				}

				// Token: 0x060003C3 RID: 963 RVA: 0x0001079B File Offset: 0x0000E99B
				public void ReadFromDisplayClass(ref StartDayWarningView.UpdateView.<>c__DisplayClass3_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.is_paused = displayClass.is_paused;
				}

				// Token: 0x060003C4 RID: 964 RVA: 0x000107B5 File Offset: 0x0000E9B5
				public void WriteToDisplayClass(ref StartDayWarningView.UpdateView.<>c__DisplayClass3_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.is_paused = this.is_paused;
				}

				// Token: 0x060003C5 RID: 965 RVA: 0x000107D0 File Offset: 0x0000E9D0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060003C6 RID: 966 RVA: 0x00010814 File Offset: 0x0000EA14
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CPlayersReadyToStart ptr = ref runtimes.runtime_ready.For(i);
						ref CLinkedView ptr2 = ref runtimes.runtime_linked_view.For(i);
						ref SStartDayWarnings ptr3 = ref runtimes.runtime_warning.For(i);
						DynamicBuffer<CCapturedUserInput> dynamicBuffer = runtimes.runtime_input_users.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, in ptr2, in ptr3, in dynamicBuffer);
					}
				}

				// Token: 0x060003C7 RID: 967 RVA: 0x000108BC File Offset: 0x0000EABC
				public void ScheduleTimeInitialize(StartDayWarningView.UpdateView componentSystem, ref StartDayWarningView.UpdateView.<>c__DisplayClass3_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060003C8 RID: 968 RVA: 0x000108D4 File Offset: 0x0000EAD4
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000295 RID: 661
				public StartDayWarningView.UpdateView <>4__this;

				// Token: 0x04000296 RID: 662
				public bool is_paused;

				// Token: 0x04000297 RID: 663
				private StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000298 RID: 664
				[NativeDisableUnsafePtrRestriction]
				private unsafe StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000299 RID: 665
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000119 RID: 281
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060003C9 RID: 969 RVA: 0x000108F8 File Offset: 0x0000EAF8
					public void ScheduleTimeInitialize(StartDayWarningView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_ready.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_warning.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_input_users.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060003CA RID: 970 RVA: 0x00010954 File Offset: 0x0000EB54
					public StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new StartDayWarningView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_ready = this.forParameter_ready.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_warning = this.forParameter_warning.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_input_users = this.forParameter_input_users.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400029A RID: 666
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400029B RID: 667
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400029C RID: 668
					private LambdaParameterValueProvider_IComponentData<CPlayersReadyToStart> forParameter_ready;

					// Token: 0x0400029D RID: 669
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400029E RID: 670
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<SStartDayWarnings> forParameter_warning;

					// Token: 0x0400029F RID: 671
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput> forParameter_input_users;

					// Token: 0x0200011A RID: 282
					public struct Runtimes
					{
						// Token: 0x040002A0 RID: 672
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040002A1 RID: 673
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040002A2 RID: 674
						public LambdaParameterValueProvider_IComponentData<CPlayersReadyToStart>.Runtime runtime_ready;

						// Token: 0x040002A3 RID: 675
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040002A4 RID: 676
						public LambdaParameterValueProvider_IComponentData<SStartDayWarnings>.Runtime runtime_warning;

						// Token: 0x040002A5 RID: 677
						public LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput>.Runtime runtime_input_users;
					}
				}
			}
		}

		// Token: 0x0200011B RID: 283
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<StartDayWarningView.ViewData>
		{
			// Token: 0x060003CB RID: 971 RVA: 0x000109F0 File Offset: 0x0000EBF0
			public bool IsChangedFrom(StartDayWarningView.ViewData check)
			{
				if (this.Paused != check.Paused || this.Warning != check.Warning || this.WarningLevel != check.WarningLevel || this.IsNight != check.IsNight)
				{
					return true;
				}
				if (!this.ClearReadyState.SetEquals(check.ClearReadyState))
				{
					return true;
				}
				if (this.Inputs.Count != check.Inputs.Count)
				{
					return true;
				}
				int num = 0;
				foreach (PlayerInputData playerInputData in this.Inputs)
				{
					foreach (PlayerInputData playerInputData2 in check.Inputs)
					{
						if (playerInputData2.PlayerID == playerInputData.PlayerID)
						{
							CInputData input = playerInputData2.Input;
							if (input.IsChangedFrom(playerInputData.Input))
							{
								return true;
							}
							num++;
						}
					}
				}
				return num != this.Inputs.Count;
			}

			// Token: 0x040002A6 RID: 678
			[Key(0)]
			public StartDayWarning Warning;

			// Token: 0x040002A7 RID: 679
			[Key(1)]
			public WarningLevel WarningLevel;

			// Token: 0x040002A8 RID: 680
			[Key(2)]
			public List<PlayerInputData> Inputs;

			// Token: 0x040002A9 RID: 681
			[Key(3)]
			public HashSet<int> ClearReadyState;

			// Token: 0x040002AA RID: 682
			[Key(4)]
			public bool Paused;

			// Token: 0x040002AB RID: 683
			[Key(5)]
			public bool IsNight;
		}

		// Token: 0x0200011C RID: 284
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData, IDismissableResponse
		{
			// Token: 0x1700000D RID: 13
			// (get) Token: 0x060003CC RID: 972 RVA: 0x00010B28 File Offset: 0x0000ED28
			// (set) Token: 0x060003CD RID: 973 RVA: 0x00010B30 File Offset: 0x0000ED30
			[Key(0)]
			public bool IsComplete { readonly get; set; }
		}

		// Token: 0x0200011D RID: 285
		[Serializable]
		private struct WarningPairs
		{
			// Token: 0x040002AD RID: 685
			public WarningLevel Level;

			// Token: 0x040002AE RID: 686
			public Color Colour;
		}
	}
}
