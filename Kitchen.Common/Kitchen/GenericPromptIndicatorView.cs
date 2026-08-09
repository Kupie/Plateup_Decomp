using System;
using System.Runtime.InteropServices;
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
	// Token: 0x020001DD RID: 477
	[Serializable]
	public class GenericPromptIndicatorView : UpdatableObjectView<GenericPromptIndicatorView.ViewData>
	{
		// Token: 0x06000621 RID: 1569 RVA: 0x000191F8 File Offset: 0x000173F8
		protected override void UpdateData(GenericPromptIndicatorView.ViewData data)
		{
			if (data.Message == InputIndicatorMessage.None)
			{
				return;
			}
			if (data.OpenPromptFor == 0)
			{
				return;
			}
			TextMeshPro activeText = this.ActiveText;
			GlobalLocalisation localisation = base.Localisation;
			string text;
			switch (data.Message)
			{
			case InputIndicatorMessage.None:
				text = "";
				break;
			case InputIndicatorMessage.Tutorial:
				text = "LABEL_TUTORIAL";
				break;
			case InputIndicatorMessage.Reroll:
				text = "LABEL_REROLL";
				break;
			case InputIndicatorMessage.ExpGrant:
				text = "LABEL_EXP_GRANT";
				break;
			case InputIndicatorMessage.PracticeMode:
				text = "LABEL_PRACTICE";
				break;
			case InputIndicatorMessage.RenameRestaurant:
				text = "INPUT_TITLE_RENAME_RESTAURANT";
				break;
			case InputIndicatorMessage.ReloadSave:
				text = "LABEL_RECOVER_SAVE";
				break;
			case InputIndicatorMessage.AbandonSave:
				text = "MAP_ABANDON";
				break;
			case InputIndicatorMessage.HowToActivateAdvancedBuildMode:
				text = "TIP_ADVANCED_BUILD";
				break;
			case InputIndicatorMessage.HowToActivateAdvancedBuildModeIngame:
				text = "TIP_ADVANCED_BUILD_INGAME";
				break;
			default:
				text = "";
				break;
			}
			activeText.text = localisation[text];
			Behaviour additionalText = this.AdditionalText;
			FixedString32 fixedString = "";
			additionalText.enabled = (in data.AdditionalInfo) != (in fixedString);
			this.AdditionalText.text = data.AdditionalInfo.ToString();
			InputIndicatorMessage message = data.Message;
			if (message != InputIndicatorMessage.HowToActivateAdvancedBuildMode)
			{
				if (message == InputIndicatorMessage.HowToActivateAdvancedBuildModeIngame)
				{
					text = Controls.Interact4;
				}
				else
				{
					text = Controls.Interact2;
				}
			}
			else
			{
				text = Controls.Interact4;
			}
			string text2 = text;
			if (data.Message == InputIndicatorMessage.HowToActivateAdvancedBuildMode)
			{
				this.ActivePrompt.Hide();
			}
			else if (Players.Main.Get(data.OpenPromptFor).IsLocalUser)
			{
				this.ActivePrompt.Show();
				this.ActivePrompt.SetButtonForUser(text2, data.OpenPromptFor);
			}
			else
			{
				this.ActivePrompt.Hide();
			}
			if (this.Animator != null)
			{
				this.Animator.Update(0f);
			}
		}

		// Token: 0x0400052C RID: 1324
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x0400052D RID: 1325
		[SerializeField]
		private TextMeshPro ActiveText;

		// Token: 0x0400052E RID: 1326
		[SerializeField]
		private TextMeshPro AdditionalText;

		// Token: 0x0400052F RID: 1327
		[SerializeField]
		private InputPromptElement ActivePrompt;

		// Token: 0x020001DE RID: 478
		public class UpdateView : IncrementalViewSystemBase<GenericPromptIndicatorView.ViewData>
		{
			// Token: 0x06000623 RID: 1571 RVA: 0x000193B0 File Offset: 0x000175B0
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000626 RID: 1574 RVA: 0x000194BC File Offset: 0x000176BC
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = GenericPromptIndicatorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000627 RID: 1575 RVA: 0x000194F4 File Offset: 0x000176F4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CGenericInputIndicator>(),
					ComponentType.ReadOnly<CIndicator>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000530 RID: 1328
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000531 RID: 1329
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020001DF RID: 479
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000628 RID: 1576 RVA: 0x00019577 File Offset: 0x00017777
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CGenericInputIndicator info, [In] ref CLinkedView view, [In] ref CIndicator indicator)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in info, in view, in indicator);
				}

				// Token: 0x06000629 RID: 1577 RVA: 0x00019598 File Offset: 0x00017798
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600062A RID: 1578 RVA: 0x000195DC File Offset: 0x000177DC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_info.For(i), runtimes.runtime_view.For(i), runtimes.runtime_indicator.For(i));
					}
				}

				// Token: 0x0600062B RID: 1579 RVA: 0x0001966D File Offset: 0x0001786D
				public void ScheduleTimeInitialize(GenericPromptIndicatorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600062C RID: 1580 RVA: 0x00019688 File Offset: 0x00017888
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000532 RID: 1330
				public GenericPromptIndicatorView.UpdateView hostInstance;

				// Token: 0x04000533 RID: 1331
				private GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000534 RID: 1332
				[NativeDisableUnsafePtrRestriction]
				private unsafe GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000535 RID: 1333
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020001E0 RID: 480
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600062D RID: 1581 RVA: 0x000196AC File Offset: 0x000178AC
					public void ScheduleTimeInitialize(GenericPromptIndicatorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600062E RID: 1582 RVA: 0x000196FC File Offset: 0x000178FC
					public GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new GenericPromptIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_indicator = this.forParameter_indicator.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000536 RID: 1334
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000537 RID: 1335
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000538 RID: 1336
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CGenericInputIndicator> forParameter_info;

					// Token: 0x04000539 RID: 1337
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x0400053A RID: 1338
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CIndicator> forParameter_indicator;

					// Token: 0x020001E1 RID: 481
					public struct Runtimes
					{
						// Token: 0x0400053B RID: 1339
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400053C RID: 1340
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400053D RID: 1341
						public LambdaParameterValueProvider_IComponentData<CGenericInputIndicator>.Runtime runtime_info;

						// Token: 0x0400053E RID: 1342
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x0400053F RID: 1343
						public LambdaParameterValueProvider_IComponentData<CIndicator>.Runtime runtime_indicator;
					}
				}
			}
		}

		// Token: 0x020001E2 RID: 482
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<GenericPromptIndicatorView.ViewData>
		{
			// Token: 0x0600062F RID: 1583 RVA: 0x00019782 File Offset: 0x00017982
			public bool IsChangedFrom(GenericPromptIndicatorView.ViewData check)
			{
				return this.Message != check.Message || this.OpenPromptFor != check.OpenPromptFor || (in this.AdditionalInfo) != (in check.AdditionalInfo);
			}

			// Token: 0x04000540 RID: 1344
			[Key(0)]
			public InputIndicatorMessage Message;

			// Token: 0x04000541 RID: 1345
			[Key(1)]
			public int OpenPromptFor;

			// Token: 0x04000542 RID: 1346
			[Key(2)]
			public FixedString64 AdditionalInfo;
		}
	}
}
