using System;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using MessagePack;
using Platforms;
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
	// Token: 0x0200005E RID: 94
	[Serializable]
	public class SeededRunIndicatorView : ResponsiveObjectView<SeededRunIndicatorView.ViewData, SeededRunIndicatorView.ResponseData>
	{
		// Token: 0x0600011F RID: 287 RVA: 0x00006FF8 File Offset: 0x000051F8
		protected override void UpdateData(SeededRunIndicatorView.ViewData data)
		{
			if (Session.NetworkedPlayState == NetworkedPlayState.Client && !PlatformSettings.AllowUGC)
			{
				this.SeedInactive.SetActive(false);
				this.SeedActive.SetActive(false);
				this.SeedForced.SetActive(false);
				return;
			}
			this.SeedInactive.SetActive(!data.FixedSeed.IsSet);
			this.SeedActive.SetActive(data.FixedSeed.IsSet && !data.IsForcedSeed);
			this.SeedForced.SetActive(data.FixedSeed.IsSet && data.IsForcedSeed);
			this.SeedActiveSeedTextDisplay.SetActive(true);
			if (data.OpenPromptFor != 0 && Players.Main.Get(data.OpenPromptFor).IsLocalUser)
			{
				TextInputView.RequestSeedInput(GameData.Main.GlobalLocalisation["SET_SEED_TITLE"], "", delegate(TextInputView.TextInputState state, string s)
				{
					if (state == TextInputView.TextInputState.TextEntryComplete)
					{
						this.RequestSeed = s;
						return;
					}
					this.RequestSeed = null;
				});
			}
			if (data.FixedSeed.IsSet)
			{
				if (data.IsForcedSeed)
				{
					this.ForcedText.text = base.Localisation["SEED_FORCED_BY_MAP"];
					this.ForcedSeed.text = data.FixedSeed.StrValue;
				}
				else
				{
					this.ActiveText.text = base.Localisation["FIXED_SEED_SET"];
					this.ActivePrompt.SetButtonForAll(Controls.Interact2);
					this.ActiveSeed.text = data.FixedSeed.StrValue;
					this.LoadingSymbol.SetActive(false);
				}
			}
			else
			{
				this.InactiveText.text = base.Localisation["SET_SEED"];
				this.InactivePrompt.SetButtonForAll(Controls.Interact2);
			}
			if (this.Animator != null)
			{
				this.Animator.Update(0f);
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000071E0 File Offset: 0x000053E0
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.RequestSeed == null)
			{
				return false;
			}
			state = new SeededRunIndicatorView.ResponseData
			{
				RequestSeed = this.RequestSeed
			};
			this.RequestSeed = null;
			return true;
		}

		// Token: 0x040000E1 RID: 225
		[SerializeField]
		[Header("References")]
		private Animator Animator;

		// Token: 0x040000E2 RID: 226
		[SerializeField]
		private GameObject SeedActive;

		// Token: 0x040000E3 RID: 227
		[SerializeField]
		private GameObject SeedActiveSeedTextDisplay;

		// Token: 0x040000E4 RID: 228
		[SerializeField]
		private GameObject SeedInactive;

		// Token: 0x040000E5 RID: 229
		[SerializeField]
		private GameObject SeedForced;

		// Token: 0x040000E6 RID: 230
		[SerializeField]
		private TextMeshPro ActiveText;

		// Token: 0x040000E7 RID: 231
		[SerializeField]
		private TextMeshPro ActiveSeed;

		// Token: 0x040000E8 RID: 232
		[SerializeField]
		private InputPromptElement ActivePrompt;

		// Token: 0x040000E9 RID: 233
		[SerializeField]
		private GameObject LoadingSymbol;

		// Token: 0x040000EA RID: 234
		[SerializeField]
		private TextMeshPro InactiveText;

		// Token: 0x040000EB RID: 235
		[SerializeField]
		private InputPromptElement InactivePrompt;

		// Token: 0x040000EC RID: 236
		[SerializeField]
		private TextMeshPro ForcedText;

		// Token: 0x040000ED RID: 237
		[SerializeField]
		private TextMeshPro ForcedSeed;

		// Token: 0x040000EE RID: 238
		private string RequestSeed;

		// Token: 0x0200005F RID: 95
		public class UpdateView : ResponsiveViewSystemBase<SeededRunIndicatorView.ViewData, SeededRunIndicatorView.ResponseData>
		{
			// Token: 0x06000123 RID: 291 RVA: 0x0000723C File Offset: 0x0000543C
			protected override void Initialise()
			{
				base.Initialise();
				base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(ManageSeededRunInfoIndicators.CSeedInfoBubble) }));
			}

			// Token: 0x06000124 RID: 292 RVA: 0x0000726C File Offset: 0x0000546C
			protected override void OnUpdate()
			{
				SeededRunIndicatorView.UpdateView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(SeededRunIndicatorView.UpdateView.<>c__DisplayClass1_0);
				CS$<>8__locals1.<>4__this = this;
				Entity entity;
				if (!base.RequireEntity<SLayoutPedestal>(out entity))
				{
					return;
				}
				CS$<>8__locals1.seed = default(Seed);
				CS$<>8__locals1.is_forced = false;
				CSetting csetting;
				if (base.GetComponentOfHeld<CSetting>(entity, out csetting))
				{
					CS$<>8__locals1.seed = csetting.FixedSeed;
					CS$<>8__locals1.is_forced = base.HasComponentOfHeld<CShowSeed>(entity) && csetting.FixedSeed.IsSet;
				}
				ForEachLambdaJobDescription entities = base.Entities;
				SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000126 RID: 294 RVA: 0x000073A4 File Offset: 0x000055A4
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = SeededRunIndicatorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000127 RID: 295 RVA: 0x000073DC File Offset: 0x000055DC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<ManageSeededRunInfoIndicators.CSeedInfoBubble>(),
					ComponentType.ReadOnly<CIndicator>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040000EF RID: 239
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040000F0 RID: 240
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000062 RID: 98
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600012C RID: 300 RVA: 0x00007484 File Offset: 0x00005684
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in ManageSeededRunInfoIndicators.CSeedInfoBubble info, in CLinkedView view, in CIndicator indicator)
				{
					SeededRunIndicatorView.UpdateView.<>c__DisplayClass1_1 CS$<>8__locals1 = new SeededRunIndicatorView.UpdateView.<>c__DisplayClass1_1();
					int num = 0;
					CSeededRunInfo cseededRunInfo;
					if (!this.<>4__this.Require<CSeededRunInfo>(indicator.Source, out cseededRunInfo))
					{
						return;
					}
					DynamicBuffer<CBeingActedOnBy> dynamicBuffer;
					if (this.<>4__this.RequireBuffer<CBeingActedOnBy>(indicator.Source, out dynamicBuffer) && dynamicBuffer.Length > 0)
					{
						foreach (CBeingActedOnBy cbeingActedOnBy in dynamicBuffer)
						{
							CInputData cinputData;
							CPlayer cplayer;
							if (this.<>4__this.Require<CInputData>(cbeingActedOnBy.Interactor, out cinputData) && cinputData.State.InteractAction == ButtonState.Pressed && this.<>4__this.Require<CPlayer>(cbeingActedOnBy.Interactor, out cplayer))
							{
								if (!cseededRunInfo.IsSeedOverride)
								{
									num = cplayer.ID;
									break;
								}
								cseededRunInfo.IsSeedOverride = false;
								cseededRunInfo.FixedSeed = default(Seed);
								this._ComponentDataFromEntity_CSeededRunInfo_0[indicator.Source] = cseededRunInfo;
								break;
							}
						}
					}
					this.<>4__this.SendUpdate(view.Identifier, new SeededRunIndicatorView.ViewData
					{
						FixedSeed = (this.seed.IsSet ? this.seed : info.Seed),
						IsForcedSeed = this.is_forced,
						OpenPromptFor = num
					}, MessageType.ViewUpdate, 0);
					CS$<>8__locals1.result = default(SeededRunIndicatorView.ResponseData);
					if (this.<>4__this.ApplyUpdates(view.Identifier, delegate(SeededRunIndicatorView.ResponseData data)
					{
						CS$<>8__locals1.result = data;
					}, true) && !string.IsNullOrEmpty(CS$<>8__locals1.result.RequestSeed))
					{
						cseededRunInfo.FixedSeed = new Seed(CS$<>8__locals1.result.RequestSeed);
						cseededRunInfo.IsSeedOverride = true;
						this.<>4__this.EntityManager.SetComponentData<CSeededRunInfo>(indicator.Source, cseededRunInfo);
					}
				}

				// Token: 0x0600012D RID: 301 RVA: 0x00007660 File Offset: 0x00005860
				public void ReadFromDisplayClass(ref SeededRunIndicatorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.seed = displayClass.seed;
					this.is_forced = displayClass.is_forced;
				}

				// Token: 0x0600012E RID: 302 RVA: 0x00007686 File Offset: 0x00005886
				public void WriteToDisplayClass(ref SeededRunIndicatorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.seed = this.seed;
					displayClass.is_forced = this.is_forced;
				}

				// Token: 0x0600012F RID: 303 RVA: 0x000076AC File Offset: 0x000058AC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000130 RID: 304 RVA: 0x000076F0 File Offset: 0x000058F0
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_info.For(i), runtimes.runtime_view.For(i), runtimes.runtime_indicator.For(i));
					}
				}

				// Token: 0x06000131 RID: 305 RVA: 0x00007781 File Offset: 0x00005981
				public void ScheduleTimeInitialize(SeededRunIndicatorView.UpdateView componentSystem, ref SeededRunIndicatorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CSeededRunInfo_0 = componentSystem.GetComponentDataFromEntity<CSeededRunInfo>(false);
				}

				// Token: 0x06000132 RID: 306 RVA: 0x000077A8 File Offset: 0x000059A8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040000F5 RID: 245
				public SeededRunIndicatorView.UpdateView <>4__this;

				// Token: 0x040000F6 RID: 246
				public Seed seed;

				// Token: 0x040000F7 RID: 247
				public bool is_forced;

				// Token: 0x040000F8 RID: 248
				[NoAlias]
				private ComponentDataFromEntity<CSeededRunInfo> _ComponentDataFromEntity_CSeededRunInfo_0;

				// Token: 0x040000F9 RID: 249
				private SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040000FA RID: 250
				[NativeDisableUnsafePtrRestriction]
				private unsafe SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040000FB RID: 251
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000063 RID: 99
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000133 RID: 307 RVA: 0x000077CC File Offset: 0x000059CC
					public void ScheduleTimeInitialize(SeededRunIndicatorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000134 RID: 308 RVA: 0x0000781C File Offset: 0x00005A1C
					public SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SeededRunIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_indicator = this.forParameter_indicator.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040000FC RID: 252
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040000FD RID: 253
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040000FE RID: 254
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<ManageSeededRunInfoIndicators.CSeedInfoBubble> forParameter_info;

					// Token: 0x040000FF RID: 255
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x04000100 RID: 256
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CIndicator> forParameter_indicator;

					// Token: 0x02000064 RID: 100
					public struct Runtimes
					{
						// Token: 0x04000101 RID: 257
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000102 RID: 258
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000103 RID: 259
						public LambdaParameterValueProvider_IComponentData<ManageSeededRunInfoIndicators.CSeedInfoBubble>.Runtime runtime_info;

						// Token: 0x04000104 RID: 260
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x04000105 RID: 261
						public LambdaParameterValueProvider_IComponentData<CIndicator>.Runtime runtime_indicator;
					}
				}
			}
		}

		// Token: 0x02000065 RID: 101
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<SeededRunIndicatorView.ViewData>
		{
			// Token: 0x06000135 RID: 309 RVA: 0x000078A2 File Offset: 0x00005AA2
			public bool IsChangedFrom(SeededRunIndicatorView.ViewData check)
			{
				return this.FixedSeed.IntValue != check.FixedSeed.IntValue || this.IsForcedSeed != check.IsForcedSeed || this.OpenPromptFor != check.OpenPromptFor;
			}

			// Token: 0x04000106 RID: 262
			[Key(0)]
			public Seed FixedSeed;

			// Token: 0x04000107 RID: 263
			[Key(1)]
			public bool IsForcedSeed;

			// Token: 0x04000108 RID: 264
			[Key(2)]
			public int OpenPromptFor;
		}

		// Token: 0x02000066 RID: 102
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData
		{
			// Token: 0x04000109 RID: 265
			[Key(0)]
			public string RequestSeed;
		}
	}
}
