using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Controllers;
using Kitchen.Modules;
using MessagePack;
using Platforms;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001E5 RID: 485
	[Serializable]
	public class ProfileEditorView : ResponsiveObjectView<ProfileEditorView.ViewData, ProfileEditorView.ResponseData>, IInputConsumer
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x000197F3 File Offset: 0x000179F3
		private bool ShouldAppear
		{
			get
			{
				return PlatformSettings.UseAdvancedProfilesMode;
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000197FC File Offset: 0x000179FC
		public override void Initialise()
		{
			base.Initialise();
			if (!this.ShouldAppear)
			{
				return;
			}
			if (this.Animator)
			{
				this.Animator.Update(0f);
			}
			this.Panel = this.Add<PanelElement>(null);
			this.ModuleList = new ModuleList();
			this.Menus = new Dictionary<Type, ProfileEditorSubmenu>();
			this.Menus.Add(typeof(ManageProfileMenu), new ManageProfileMenu(base.transform, this.ModuleList));
			this.Menus.Add(typeof(SelectProfileMenu), new SelectProfileMenu(base.transform, this.ModuleList));
			this.Menus.Add(typeof(ControlsMenu), new ControlsMenu(base.transform, this.ModuleList));
			this.Menus.Add(typeof(LoadProfileMenu), new LoadProfileMenu(base.transform, this.ModuleList));
			this.Menus.Add(typeof(DeleteProfileMenu), new DeleteProfileMenu(base.transform, this.ModuleList));
			foreach (KeyValuePair<Type, ProfileEditorSubmenu> keyValuePair in this.Menus)
			{
				keyValuePair.Value.OnRequestMenu += delegate(object _, ValueTuple<Type, bool> t)
				{
					this.SetActiveMenu(t.Item1);
				};
				keyValuePair.Value.OnRequestSkipStackMenu += delegate(object _, ValueTuple<Type, bool> t)
				{
					this.SetActiveMenu(t.Item1);
				};
				keyValuePair.Value.OnRequestAction += this.OnRequestAction;
				keyValuePair.Value.OnPreviousMenu += delegate(object _, Type action)
				{
					this.OnRequestAction(null, ProfileMenuAction.Back);
				};
			}
			ProfileStore.Main.Load();
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000199C0 File Offset: 0x00017BC0
		private void OnRequestAction(object _, ProfileMenuAction e)
		{
			if (e == ProfileMenuAction.Back)
			{
				this.LeaveCurrentMenu(false);
				return;
			}
			if (e != ProfileMenuAction.Close)
			{
				return;
			}
			this.CloseEditor();
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x000199D8 File Offset: 0x00017BD8
		protected override void UpdateData(ProfileEditorView.ViewData view_data)
		{
			if (!this.ShouldAppear)
			{
				base.gameObject.SetActive(false);
				return;
			}
			if (InputSourceIdentifier.DefaultInputSource == null)
			{
				return;
			}
			if (!Players.Main.Get(view_data.PlayerID).IsLocalUser)
			{
				base.gameObject.SetActive(false);
				return;
			}
			base.gameObject.SetActive(true);
			this.InitialiseForPlayer(view_data.PlayerID);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00019A44 File Offset: 0x00017C44
		private void InitialiseForPlayer(int player)
		{
			LocalInputSourceConsumers.Register(this, false);
			if (this.Lock.Type != PlayerLockState.Unlocked)
			{
				InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.PlayerID, this.Lock);
			}
			this.PlayerID = player;
			this.Lock = InputSourceIdentifier.DefaultInputSource.SetInputLock(this.PlayerID, PlayerLockState.NonPause);
			this.LeaveCurrentMenu(true);
			this.Panel.SetColour(this.PlayerID);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00019AB4 File Offset: 0x00017CB4
		private void SetActiveMenu(Type menu_type)
		{
			this.ModuleList.Clear();
			ProfileEditorSubmenu profileEditorSubmenu;
			if (!this.Menus.TryGetValue(menu_type, out profileEditorSubmenu))
			{
				this.CloseEditor();
				return;
			}
			this.ActiveMenu = menu_type;
			profileEditorSubmenu.SetupWithPlayer(this.PlayerID);
			this.Panel.SetColour(this.PlayerID);
			this.Panel.SetTarget(this.ModuleList);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00019B18 File Offset: 0x00017D18
		private void LeaveCurrentMenu(bool do_not_close = false)
		{
			if (!do_not_close && (this.ActiveMenu == typeof(SelectProfileMenu) || this.ActiveMenu == typeof(ManageProfileMenu)))
			{
				this.CloseEditor();
				return;
			}
			this.SetActiveMenu(Players.Main.Get(this.PlayerID).HasProfile ? typeof(ManageProfileMenu) : typeof(SelectProfileMenu));
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00019B93 File Offset: 0x00017D93
		private void CloseEditor()
		{
			this.IsComplete = true;
			InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.PlayerID, this.Lock);
			LocalInputSourceConsumers.Remove(this);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00019BB8 File Offset: 0x00017DB8
		protected override void OnDestroy()
		{
			base.OnDestroy();
			LocalInputSourceConsumers.Remove(this);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00019BC8 File Offset: 0x00017DC8
		public InputConsumerState TakeInput(int player_id, InputState state)
		{
			if (this.PlayerID == 0 || player_id != this.PlayerID)
			{
				return InputConsumerState.NotConsumed;
			}
			if (state.MenuTrigger == ButtonState.Pressed)
			{
				this.IsComplete = true;
				InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.PlayerID, this.Lock);
				return InputConsumerState.Terminated;
			}
			if (!this.ModuleList.HandleInteraction(state) && state.MenuCancel == ButtonState.Pressed)
			{
				this.LeaveCurrentMenu(false);
			}
			if (!this.IsComplete)
			{
				return InputConsumerState.Consumed;
			}
			return InputConsumerState.Terminated;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00019C39 File Offset: 0x00017E39
		public override void Remove()
		{
			this.IsComplete = true;
			InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.PlayerID, this.Lock);
			base.Remove();
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00019C60 File Offset: 0x00017E60
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.IsComplete)
			{
				state = new ProfileEditorView.ResponseData
				{
					IsComplete = this.IsComplete
				};
			}
			return this.IsComplete;
		}

		// Token: 0x04000547 RID: 1351
		[SerializeField]
		[Header("References")]
		private Animator Animator;

		// Token: 0x04000548 RID: 1352
		[Header("State")]
		private bool IsComplete;

		// Token: 0x04000549 RID: 1353
		private int PlayerID;

		// Token: 0x0400054A RID: 1354
		private InputLock.Lock Lock;

		// Token: 0x0400054B RID: 1355
		private Dictionary<Type, ProfileEditorSubmenu> Menus;

		// Token: 0x0400054C RID: 1356
		private Type ActiveMenu;

		// Token: 0x0400054D RID: 1357
		private ModuleList ModuleList;

		// Token: 0x0400054E RID: 1358
		private PanelElement Panel;

		// Token: 0x020001E6 RID: 486
		public class UpdateView : ResponsiveViewSystemBase<ProfileEditorView.ViewData, ProfileEditorView.ResponseData>
		{
			// Token: 0x06000642 RID: 1602 RVA: 0x00019CBC File Offset: 0x00017EBC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000645 RID: 1605 RVA: 0x00019DB6 File Offset: 0x00017FB6
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ProfileEditorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000646 RID: 1606 RVA: 0x00019DEC File Offset: 0x00017FEC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<ManageProfileEditors.CProfileEditor>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400054F RID: 1359
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000550 RID: 1360
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020001E8 RID: 488
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000649 RID: 1609 RVA: 0x00019E68 File Offset: 0x00018068
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref ManageProfileEditors.CProfileEditor editor, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, ref editor, in linked_view);
				}

				// Token: 0x0600064A RID: 1610 RVA: 0x00019E88 File Offset: 0x00018088
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600064B RID: 1611 RVA: 0x00019ECC File Offset: 0x000180CC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_editor.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x0600064C RID: 1612 RVA: 0x00019F4E File Offset: 0x0001814E
				public void ScheduleTimeInitialize(ProfileEditorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600064D RID: 1613 RVA: 0x00019F68 File Offset: 0x00018168
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000552 RID: 1362
				public ProfileEditorView.UpdateView hostInstance;

				// Token: 0x04000553 RID: 1363
				private ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000554 RID: 1364
				[NativeDisableUnsafePtrRestriction]
				private unsafe ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000555 RID: 1365
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020001E9 RID: 489
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600064E RID: 1614 RVA: 0x00019F89 File Offset: 0x00018189
					public void ScheduleTimeInitialize(ProfileEditorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_editor.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600064F RID: 1615 RVA: 0x00019FC0 File Offset: 0x000181C0
					public ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ProfileEditorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_editor = this.forParameter_editor.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000556 RID: 1366
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000557 RID: 1367
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000558 RID: 1368
					private LambdaParameterValueProvider_IComponentData<ManageProfileEditors.CProfileEditor> forParameter_editor;

					// Token: 0x04000559 RID: 1369
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020001EA RID: 490
					public struct Runtimes
					{
						// Token: 0x0400055A RID: 1370
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400055B RID: 1371
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400055C RID: 1372
						public LambdaParameterValueProvider_IComponentData<ManageProfileEditors.CProfileEditor>.Runtime runtime_editor;

						// Token: 0x0400055D RID: 1373
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x020001EB RID: 491
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ProfileEditorView.ViewData>
		{
			// Token: 0x06000650 RID: 1616 RVA: 0x0001A031 File Offset: 0x00018231
			public bool IsChangedFrom(ProfileEditorView.ViewData check)
			{
				return this.PlayerID != check.PlayerID;
			}

			// Token: 0x0400055E RID: 1374
			[Key(0)]
			public int PlayerID;
		}

		// Token: 0x020001EC RID: 492
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData
		{
			// Token: 0x0400055F RID: 1375
			[Key(0)]
			public bool IsComplete;
		}

		// Token: 0x020001ED RID: 493
		private enum Menu
		{
			// Token: 0x04000561 RID: 1377
			None,
			// Token: 0x04000562 RID: 1378
			MainChoice,
			// Token: 0x04000563 RID: 1379
			ProfileList
		}
	}
}
