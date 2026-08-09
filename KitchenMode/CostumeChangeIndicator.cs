using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Controllers;
using Kitchen.Modules;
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
	// Token: 0x0200030F RID: 783
	public class CostumeChangeIndicator : ResponsiveObjectView<CostumeChangeIndicator.ViewData, CostumeChangeIndicator.ResponseData>, IInputConsumer
	{
		// Token: 0x060008E7 RID: 2279 RVA: 0x000246A8 File Offset: 0x000228A8
		private void CloseMenu()
		{
			if (this.MenuStack.Count > 1)
			{
				int index = this.MenuStack.Pop().Index;
				CostumeChangeIndicator.MenuStackElement menuStackElement = this.MenuStack.Pop();
				this.SetNewMenu(menuStackElement.Config, index, menuStackElement.Index);
				return;
			}
			this.Remove();
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x000246FC File Offset: 0x000228FC
		private void SetNewMenu(GridMenuConfig menu, int new_index, int previous_index)
		{
			GridMenu gridMenu = this.GridMenu;
			if (gridMenu != null)
			{
				gridMenu.Destroy();
			}
			this.GridMenu = menu.Instantiate(this.Container, this.PlayerID, this.MenuStack.Count > 0);
			this.GridMenu.OnRequestMenu += delegate(GridMenuConfig c)
			{
				int num = 0;
				GridMenu gridMenu2 = this.GridMenu;
				this.SetNewMenu(c, num, (gridMenu2 != null) ? gridMenu2.SelectedIndex() : 0);
			};
			this.GridMenu.OnGoBack += this.CloseMenu;
			this.GridMenu.SelectByIndex(new_index);
			this.MenuStack.Push(new CostumeChangeIndicator.MenuStackElement
			{
				Config = menu,
				Index = previous_index
			});
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x000247A0 File Offset: 0x000229A0
		protected override void UpdateData(CostumeChangeIndicator.ViewData data)
		{
			if (InputSourceIdentifier.DefaultInputSource == null)
			{
				return;
			}
			if (!Players.Main.Get(data.Player).IsLocalUser)
			{
				base.gameObject.SetActive(false);
				return;
			}
			base.gameObject.SetActive(true);
			this.InitialiseForPlayer(data.Player);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x000247F4 File Offset: 0x000229F4
		private void InitialiseForPlayer(int player)
		{
			LocalInputSourceConsumers.Register(this, false);
			if (this.Lock.Type != PlayerLockState.Unlocked)
			{
				InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.PlayerID, this.Lock);
			}
			this.PlayerID = player;
			this.SetNewMenu(this.RootMenuConfig, 0, 0);
			this.Lock = InputSourceIdentifier.DefaultInputSource.SetInputLock(this.PlayerID, PlayerLockState.NonPause);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00024857 File Offset: 0x00022A57
		public override void Remove()
		{
			this.IsComplete = true;
			InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.PlayerID, this.Lock);
			base.Remove();
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0002487C File Offset: 0x00022A7C
		protected override void OnDestroy()
		{
			ProfileStore.Main.Save();
			LocalInputSourceConsumers.Remove(this);
			base.OnDestroy();
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00024894 File Offset: 0x00022A94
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
			if (this.GridMenu != null && !this.GridMenu.HandleInteraction(state) && state.MenuCancel == ButtonState.Pressed)
			{
				this.CloseMenu();
			}
			if (!this.IsComplete)
			{
				return InputConsumerState.Consumed;
			}
			return InputConsumerState.Terminated;
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0002490C File Offset: 0x00022B0C
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.IsComplete)
			{
				state = new CostumeChangeIndicator.ResponseData
				{
					IsComplete = this.IsComplete
				};
			}
			return this.IsComplete;
		}

		// Token: 0x04000825 RID: 2085
		[SerializeField]
		[Header("References")]
		private TextMeshPro Title;

		// Token: 0x04000826 RID: 2086
		[SerializeField]
		private GridMenuConfig RootMenuConfig;

		// Token: 0x04000827 RID: 2087
		[SerializeField]
		private Transform Container;

		// Token: 0x04000828 RID: 2088
		[Header("State")]
		private GridMenu GridMenu;

		// Token: 0x04000829 RID: 2089
		private int PlayerID;

		// Token: 0x0400082A RID: 2090
		private InputLock.Lock Lock;

		// Token: 0x0400082B RID: 2091
		private bool IsComplete;

		// Token: 0x0400082C RID: 2092
		private bool IsInitialised;

		// Token: 0x0400082D RID: 2093
		private Stack<CostumeChangeIndicator.MenuStackElement> MenuStack = new Stack<CostumeChangeIndicator.MenuStackElement>();

		// Token: 0x02000310 RID: 784
		public class UpdateView : ResponsiveViewSystemBase<CostumeChangeIndicator.ViewData, CostumeChangeIndicator.ResponseData>
		{
			// Token: 0x060008F1 RID: 2289 RVA: 0x00024978 File Offset: 0x00022B78
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060008F4 RID: 2292 RVA: 0x00024A72 File Offset: 0x00022C72
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CostumeChangeIndicator.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060008F5 RID: 2293 RVA: 0x00024AA8 File Offset: 0x00022CA8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<CCostumeChangeInfo>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400082E RID: 2094
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400082F RID: 2095
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000312 RID: 786
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060008F8 RID: 2296 RVA: 0x00024B24 File Offset: 0x00022D24
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CCostumeChangeInfo info, [In] ref CLinkedView view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, ref info, in view);
				}

				// Token: 0x060008F9 RID: 2297 RVA: 0x00024B44 File Offset: 0x00022D44
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060008FA RID: 2298 RVA: 0x00024B88 File Offset: 0x00022D88
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_info.For(i), runtimes.runtime_view.For(i));
					}
				}

				// Token: 0x060008FB RID: 2299 RVA: 0x00024C0A File Offset: 0x00022E0A
				public void ScheduleTimeInitialize(CostumeChangeIndicator.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060008FC RID: 2300 RVA: 0x00024C24 File Offset: 0x00022E24
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000831 RID: 2097
				public CostumeChangeIndicator.UpdateView hostInstance;

				// Token: 0x04000832 RID: 2098
				private CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000833 RID: 2099
				[NativeDisableUnsafePtrRestriction]
				private unsafe CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000834 RID: 2100
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000313 RID: 787
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060008FD RID: 2301 RVA: 0x00024C45 File Offset: 0x00022E45
					public void ScheduleTimeInitialize(CostumeChangeIndicator.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060008FE RID: 2302 RVA: 0x00024C7C File Offset: 0x00022E7C
					public CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CostumeChangeIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000835 RID: 2101
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000836 RID: 2102
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000837 RID: 2103
					private LambdaParameterValueProvider_IComponentData<CCostumeChangeInfo> forParameter_info;

					// Token: 0x04000838 RID: 2104
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x02000314 RID: 788
					public struct Runtimes
					{
						// Token: 0x04000839 RID: 2105
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400083A RID: 2106
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400083B RID: 2107
						public LambdaParameterValueProvider_IComponentData<CCostumeChangeInfo>.Runtime runtime_info;

						// Token: 0x0400083C RID: 2108
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;
					}
				}
			}
		}

		// Token: 0x02000315 RID: 789
		[MessagePackObject(false)]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<CostumeChangeIndicator.ViewData>
		{
			// Token: 0x060008FF RID: 2303 RVA: 0x00024CED File Offset: 0x00022EED
			public bool IsChangedFrom(CostumeChangeIndicator.ViewData check)
			{
				return this.Player != check.Player;
			}

			// Token: 0x0400083D RID: 2109
			[Key(1)]
			public int Player;
		}

		// Token: 0x02000316 RID: 790
		[MessagePackObject(false)]
		public struct ResponseData : IResponseData, IViewResponseData
		{
			// Token: 0x0400083E RID: 2110
			[Key(0)]
			public bool IsComplete;
		}

		// Token: 0x02000317 RID: 791
		private struct MenuStackElement
		{
			// Token: 0x0400083F RID: 2111
			public GridMenuConfig Config;

			// Token: 0x04000840 RID: 2112
			public int Index;
		}
	}
}
