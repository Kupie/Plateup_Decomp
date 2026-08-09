using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Controllers;
using Kitchen.Modules;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001D4 RID: 468
	public class GenericPopupView : BaseDismissableView<GenericPopupView.ViewData, GenericPopupView.ResponseData>
	{
		// Token: 0x0600060C RID: 1548 RVA: 0x000182AB File Offset: 0x000164AB
		private void Start()
		{
			ViewStateCommunicator.Main.AddPopup(this);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x000182B8 File Offset: 0x000164B8
		protected override void OnDestroy()
		{
			base.OnDestroy();
			ViewStateCommunicator.Main.RemovePopup(this);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00018CF8 File Offset: 0x00016EF8
		protected override void UpdateData(GenericPopupView.ViewData view_data)
		{
			if (this.DiscordLink && view_data.Input.State.SecondaryAction1 == ButtonState.Pressed)
			{
				Application.OpenURL("https://discord.plateupgame.com");
			}
			foreach (GenericPopupView.ButtonPrompts buttonPrompts in this.Prompts)
			{
				buttonPrompts.PromptElement.SetButtonForUser(buttonPrompts.Button, view_data.PlayerID);
			}
			if (this.Undismissable)
			{
				return;
			}
			if (view_data.Input.State.MenuSelect == ButtonState.Pressed || view_data.Input.State.MenuCancel == ButtonState.Pressed || view_data.Input.State.MenuTrigger == ButtonState.Pressed || view_data.Input.State.InteractAction == ButtonState.Pressed || view_data.Input.State.GrabAction == ButtonState.Pressed)
			{
				this.IsComplete = true;
			}
		}

		// Token: 0x04000515 RID: 1301
		[SerializeField]
		[Header("Configuration")]
		private bool Undismissable;

		// Token: 0x04000516 RID: 1302
		[SerializeField]
		private bool DiscordLink;

		// Token: 0x04000517 RID: 1303
		[Header("References")]
		[SerializeField]
		private List<GenericPopupView.ButtonPrompts> Prompts = new List<GenericPopupView.ButtonPrompts>();

		// Token: 0x020001D5 RID: 469
		public class UpdateView : ResponsiveViewSystemBase<GenericPopupView.ViewData, GenericPopupView.ResponseData>
		{
			// Token: 0x06000610 RID: 1552 RVA: 0x00018E04 File Offset: 0x00017004
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000613 RID: 1555 RVA: 0x00018F5C File Offset: 0x0001715C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = GenericPopupView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000614 RID: 1556 RVA: 0x00018F94 File Offset: 0x00017194
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<CPlayerGenericPopup>(),
					ComponentType.ReadWrite<CPopup>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000518 RID: 1304
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000519 RID: 1305
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020001D7 RID: 471
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000617 RID: 1559 RVA: 0x00019020 File Offset: 0x00017220
				public void OriginalLambdaBody(Entity entity, ref CPlayerGenericPopup info, ref CPopup dismiss, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, ref info, ref dismiss, in linked_view);
				}

				// Token: 0x06000618 RID: 1560 RVA: 0x00019040 File Offset: 0x00017240
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000619 RID: 1561 RVA: 0x00019084 File Offset: 0x00017284
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_info.For(i), runtimes.runtime_dismiss.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x0600061A RID: 1562 RVA: 0x00019106 File Offset: 0x00017306
				public void ScheduleTimeInitialize(GenericPopupView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600061B RID: 1563 RVA: 0x00019120 File Offset: 0x00017320
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400051B RID: 1307
				public GenericPopupView.UpdateView hostInstance;

				// Token: 0x0400051C RID: 1308
				private GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400051D RID: 1309
				[NativeDisableUnsafePtrRestriction]
				private unsafe GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400051E RID: 1310
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020001D8 RID: 472
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600061C RID: 1564 RVA: 0x00019141 File Offset: 0x00017341
					public void ScheduleTimeInitialize(GenericPopupView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_dismiss.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600061D RID: 1565 RVA: 0x00019178 File Offset: 0x00017378
					public GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new GenericPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_dismiss = this.forParameter_dismiss.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400051F RID: 1311
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000520 RID: 1312
					private LambdaParameterValueProvider_IComponentData<CPlayerGenericPopup> forParameter_info;

					// Token: 0x04000521 RID: 1313
					private LambdaParameterValueProvider_IComponentData<CPopup> forParameter_dismiss;

					// Token: 0x04000522 RID: 1314
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020001D9 RID: 473
					public struct Runtimes
					{
						// Token: 0x04000523 RID: 1315
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000524 RID: 1316
						public LambdaParameterValueProvider_IComponentData<CPlayerGenericPopup>.Runtime runtime_info;

						// Token: 0x04000525 RID: 1317
						public LambdaParameterValueProvider_IComponentData<CPopup>.Runtime runtime_dismiss;

						// Token: 0x04000526 RID: 1318
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x020001DA RID: 474
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<GenericPopupView.ViewData>
		{
			// Token: 0x0600061E RID: 1566 RVA: 0x000031ED File Offset: 0x000013ED
			public bool IsChangedFrom(GenericPopupView.ViewData check)
			{
				return true;
			}

			// Token: 0x04000527 RID: 1319
			[Key(0)]
			public int PlayerID;

			// Token: 0x04000528 RID: 1320
			[Key(1)]
			public CInputData Input;
		}

		// Token: 0x020001DB RID: 475
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData, IDismissableResponse
		{
			// Token: 0x1700004D RID: 77
			// (get) Token: 0x0600061F RID: 1567 RVA: 0x000191E7 File Offset: 0x000173E7
			// (set) Token: 0x06000620 RID: 1568 RVA: 0x000191EF File Offset: 0x000173EF
			[Key(0)]
			public bool IsComplete { readonly get; set; }
		}

		// Token: 0x020001DC RID: 476
		[Serializable]
		public struct ButtonPrompts
		{
			// Token: 0x0400052A RID: 1322
			public string Button;

			// Token: 0x0400052B RID: 1323
			public InputPromptElement PromptElement;
		}
	}
}
