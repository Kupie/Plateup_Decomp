using System;
using System.Collections.Generic;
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
	// Token: 0x02000318 RID: 792
	public class DishSelectionIndicator : ResponsiveObjectView<DishSelectionIndicator.ViewData, DishSelectionIndicator.ResponseData>, IInputConsumer
	{
		// Token: 0x06000900 RID: 2304 RVA: 0x00024D00 File Offset: 0x00022F00
		private void CloseMenu()
		{
			if (this.MenuStack.Count > 1)
			{
				int index = this.MenuStack.Pop().Index;
				DishSelectionIndicator.MenuStackElement menuStackElement = this.MenuStack.Pop();
				this.SetNewMenu(menuStackElement.Config, index, menuStackElement.Index);
				return;
			}
			this.Remove();
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00024D54 File Offset: 0x00022F54
		private void SetNewMenu(GridMenuConfig menu, int new_index, int previous_index)
		{
			GridMenu gridMenu = this.GridMenu;
			if (gridMenu != null)
			{
				gridMenu.Destroy();
			}
			this.GridMenu = menu.Instantiate(this.Container, this.PlayerID, this.MenuStack.Count > 0);
			this.GridMenu.OnGoBack += this.CloseMenu;
			this.GridMenu.OnRequest += this.HandleRequest;
			this.GridMenu.SelectByIndex(new_index);
			this.MenuStack.Push(new DishSelectionIndicator.MenuStackElement
			{
				Config = menu,
				Index = previous_index
			});
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00024DF8 File Offset: 0x00022FF8
		private void HandleRequest(object obj)
		{
			Dish dish = obj as Dish;
			if (dish == null)
			{
				return;
			}
			this.ChosenDish = dish.ID;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00024E1C File Offset: 0x0002301C
		protected override void UpdateData(DishSelectionIndicator.ViewData data)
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

		// Token: 0x06000904 RID: 2308 RVA: 0x00024E70 File Offset: 0x00023070
		private void InitialiseForPlayer(int player)
		{
			LocalInputSourceConsumers.Register(this, false);
			if (this.Lock.Type != PlayerLockState.Unlocked)
			{
				InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.PlayerID, this.Lock);
			}
			this.PlayerID = player;
			this.RootMenuConfig.Items = new List<IGridItem>();
			foreach (Dish dish in GameInfo.DishUpgrades)
			{
				this.RootMenuConfig.Items.Add(new GridItemDish
				{
					Dish = dish
				});
			}
			this.SetNewMenu(this.RootMenuConfig, 1, 0);
			this.Lock = InputSourceIdentifier.DefaultInputSource.SetInputLock(this.PlayerID, PlayerLockState.NonPause);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00024F48 File Offset: 0x00023148
		public override void Remove()
		{
			this.IsComplete = true;
			InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.PlayerID, this.Lock);
			base.Remove();
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00024F6D File Offset: 0x0002316D
		protected override void OnDestroy()
		{
			LocalInputSourceConsumers.Remove(this);
			base.OnDestroy();
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00024F7C File Offset: 0x0002317C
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
			if (!this.IsComplete && this.ChosenDish == 0)
			{
				return InputConsumerState.Consumed;
			}
			return InputConsumerState.Terminated;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00024FFC File Offset: 0x000231FC
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = new DishSelectionIndicator.ResponseData
			{
				IsComplete = this.IsComplete,
				Dish = this.ChosenDish
			};
			return this.IsComplete || this.ChosenDish != 0;
		}

		// Token: 0x04000841 RID: 2113
		[SerializeField]
		[Header("References")]
		private TextMeshPro Title;

		// Token: 0x04000842 RID: 2114
		[SerializeField]
		private GridMenuPaginatedGenericConfig RootMenuConfig;

		// Token: 0x04000843 RID: 2115
		[SerializeField]
		private Transform Container;

		// Token: 0x04000844 RID: 2116
		[Header("State")]
		private GridMenu GridMenu;

		// Token: 0x04000845 RID: 2117
		private int PlayerID;

		// Token: 0x04000846 RID: 2118
		private InputLock.Lock Lock;

		// Token: 0x04000847 RID: 2119
		private bool IsComplete;

		// Token: 0x04000848 RID: 2120
		private int ChosenDish;

		// Token: 0x04000849 RID: 2121
		private bool IsInitialised;

		// Token: 0x0400084A RID: 2122
		private Stack<DishSelectionIndicator.MenuStackElement> MenuStack = new Stack<DishSelectionIndicator.MenuStackElement>();

		// Token: 0x02000319 RID: 793
		public class UpdateView : ResponsiveViewSystemBase<DishSelectionIndicator.ViewData, DishSelectionIndicator.ResponseData>
		{
			// Token: 0x0600090A RID: 2314 RVA: 0x0002505C File Offset: 0x0002325C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600090D RID: 2317 RVA: 0x0002516B File Offset: 0x0002336B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = DishSelectionIndicator.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600090E RID: 2318 RVA: 0x000251A0 File Offset: 0x000233A0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<CDishSelectionInfo>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400084B RID: 2123
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400084C RID: 2124
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200031B RID: 795
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000911 RID: 2321 RVA: 0x0002521C File Offset: 0x0002341C
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CDishSelectionInfo info, [In] ref CLinkedView view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, ref info, in view);
				}

				// Token: 0x06000912 RID: 2322 RVA: 0x0002523C File Offset: 0x0002343C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000913 RID: 2323 RVA: 0x00025280 File Offset: 0x00023480
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_info.For(i), runtimes.runtime_view.For(i));
					}
				}

				// Token: 0x06000914 RID: 2324 RVA: 0x00025302 File Offset: 0x00023502
				public void ScheduleTimeInitialize(DishSelectionIndicator.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000915 RID: 2325 RVA: 0x0002531C File Offset: 0x0002351C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400084E RID: 2126
				public DishSelectionIndicator.UpdateView hostInstance;

				// Token: 0x0400084F RID: 2127
				private DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000850 RID: 2128
				[NativeDisableUnsafePtrRestriction]
				private unsafe DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000851 RID: 2129
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200031C RID: 796
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000916 RID: 2326 RVA: 0x0002533D File Offset: 0x0002353D
					public void ScheduleTimeInitialize(DishSelectionIndicator.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000917 RID: 2327 RVA: 0x00025374 File Offset: 0x00023574
					public DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new DishSelectionIndicator.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000852 RID: 2130
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000853 RID: 2131
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000854 RID: 2132
					private LambdaParameterValueProvider_IComponentData<CDishSelectionInfo> forParameter_info;

					// Token: 0x04000855 RID: 2133
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x0200031D RID: 797
					public struct Runtimes
					{
						// Token: 0x04000856 RID: 2134
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000857 RID: 2135
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000858 RID: 2136
						public LambdaParameterValueProvider_IComponentData<CDishSelectionInfo>.Runtime runtime_info;

						// Token: 0x04000859 RID: 2137
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;
					}
				}
			}
		}

		// Token: 0x0200031E RID: 798
		[MessagePackObject(false)]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<DishSelectionIndicator.ViewData>
		{
			// Token: 0x06000918 RID: 2328 RVA: 0x000253E5 File Offset: 0x000235E5
			public bool IsChangedFrom(DishSelectionIndicator.ViewData check)
			{
				return this.Player != check.Player;
			}

			// Token: 0x0400085A RID: 2138
			[Key(1)]
			public int Player;
		}

		// Token: 0x0200031F RID: 799
		[MessagePackObject(false)]
		public struct ResponseData : IResponseData, IViewResponseData
		{
			// Token: 0x0400085B RID: 2139
			[Key(0)]
			public bool IsComplete;

			// Token: 0x0400085C RID: 2140
			[Key(1)]
			public int Dish;
		}

		// Token: 0x02000320 RID: 800
		private struct MenuStackElement
		{
			// Token: 0x0400085D RID: 2141
			public GridMenuConfig Config;

			// Token: 0x0400085E RID: 2142
			public int Index;
		}
	}
}
