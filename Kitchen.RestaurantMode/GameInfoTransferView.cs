using System;
using System.Collections.Generic;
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
	// Token: 0x020001E1 RID: 481
	[Serializable]
	public class GameInfoTransferView : UpdatableObjectView<GameInfoTransferView.ViewData>
	{
		// Token: 0x060005C5 RID: 1477 RVA: 0x0001CDE4 File Offset: 0x0001AFE4
		protected override void UpdateData(GameInfoTransferView.ViewData view_data)
		{
			GameInfo.CurrentlyAvailableDishes.Clear();
			GameInfo.AllCurrentCards.Clear();
			GameInfo.DishUpgrades.Clear();
			GameInfo.CurrentGameplayBounds = view_data.CurrentGameplayBounds;
			GameInfo.CurrentScene = view_data.CurrentScene;
			foreach (int num in view_data.Unlocks)
			{
				Dish dish;
				if (GameData.Main.TryGet<Dish>(num, out dish, false))
				{
					GameInfo.CurrentlyAvailableDishes.Add(dish);
				}
				ICard card;
				if (GameData.Main.TryGet<ICard>(num, out card, false))
				{
					GameInfo.AllCurrentCards.Add(card);
				}
			}
			foreach (int num2 in view_data.Upgrades)
			{
				Dish dish2;
				if (GameData.Main.TryGet<Dish>(num2, out dish2, false))
				{
					GameInfo.DishUpgrades.Add(dish2);
				}
			}
		}

		// Token: 0x020001E2 RID: 482
		public class UpdateView : IncrementalViewSystemBase<GameInfoTransferView.ViewData>
		{
			// Token: 0x060005C7 RID: 1479 RVA: 0x0001CF00 File Offset: 0x0001B100
			protected override void Initialise()
			{
				base.Initialise();
				this.Unlocks = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionUnlock) });
				this.Upgrades = base.GetEntityQuery(new ComponentType[] { typeof(CDishUpgrade) });
			}

			// Token: 0x060005C8 RID: 1480 RVA: 0x0001CF64 File Offset: 0x0001B164
			protected override void OnUpdate()
			{
				GameInfoTransferView.UpdateView.<>c__DisplayClass5_0 CS$<>8__locals1 = default(GameInfoTransferView.UpdateView.<>c__DisplayClass5_0);
				CS$<>8__locals1.<>4__this = this;
				if (!base.HasSingleton<SGameInfoTransferView>())
				{
					Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
					{
						typeof(SGameInfoTransferView),
						typeof(CRequiresView)
					});
					base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
					{
						Type = ViewType.RecipeInfo
					});
				}
				CS$<>8__locals1.dish_ids = default(DataObjectList);
				NativeArray<CProgressionUnlock> nativeArray = this.Unlocks.ToComponentDataArray<CProgressionUnlock>(Allocator.TempJob);
				for (int i = 0; i < nativeArray.Length; i++)
				{
					if (nativeArray[i].IsActive)
					{
						CS$<>8__locals1.dish_ids.Add(nativeArray[i].ID);
					}
				}
				CS$<>8__locals1.upgrade_ids = default(DataObjectList);
				foreach (CDishUpgrade cdishUpgrade in this.Upgrades.ToComponentDataArray<CDishUpgrade>(Allocator.Temp))
				{
					CS$<>8__locals1.upgrade_ids.Add(cdishUpgrade.DishID);
				}
				CS$<>8__locals1.scene_type = (base.HasSingleton<SCurrentScene>() ? this._SingletonEntityQuery_SCurrentScene_51.GetSingleton<SCurrentScene>().Type : SceneType.Franchise);
				CS$<>8__locals1.bounds = base.Bounds;
				ForEachLambdaJobDescription entities = base.Entities;
				GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				nativeArray.Dispose();
			}

			// Token: 0x060005CA RID: 1482 RVA: 0x0001D240 File Offset: 0x0001B440
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = GameInfoTransferView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this._SingletonEntityQuery_SCurrentScene_51 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SCurrentScene>() });
			}

			// Token: 0x060005CB RID: 1483 RVA: 0x0001D2A8 File Offset: 0x0001B4A8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<SGameInfoTransferView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000477 RID: 1143
			private EntityQuery Unlocks;

			// Token: 0x04000478 RID: 1144
			private EntityQuery Upgrades;

			// Token: 0x04000479 RID: 1145
			private List<int> UnlockList = new List<int>();

			// Token: 0x0400047A RID: 1146
			private List<int> UpgradeList = new List<int>();

			// Token: 0x0400047B RID: 1147
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400047C RID: 1148
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0400047D RID: 1149
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SCurrentScene_51;

			// Token: 0x020001E4 RID: 484
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060005CE RID: 1486 RVA: 0x0001D330 File Offset: 0x0001B530
				internal void OriginalLambdaBody(Entity entity, in SGameInfoTransferView recipe, in CLinkedView linked_view)
				{
					this.<>4__this.SendUpdate(linked_view, new GameInfoTransferView.ViewData
					{
						Unlocks = this.dish_ids,
						Upgrades = this.upgrade_ids,
						CurrentScene = this.scene_type,
						CurrentGameplayBounds = this.bounds
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x060005CF RID: 1487 RVA: 0x0001D392 File Offset: 0x0001B592
				public void ReadFromDisplayClass(ref GameInfoTransferView.UpdateView.<>c__DisplayClass5_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.dish_ids = displayClass.dish_ids;
					this.upgrade_ids = displayClass.upgrade_ids;
					this.scene_type = displayClass.scene_type;
					this.bounds = displayClass.bounds;
				}

				// Token: 0x060005D0 RID: 1488 RVA: 0x0001D3D0 File Offset: 0x0001B5D0
				public void WriteToDisplayClass(ref GameInfoTransferView.UpdateView.<>c__DisplayClass5_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.dish_ids = this.dish_ids;
					displayClass.upgrade_ids = this.upgrade_ids;
					displayClass.scene_type = this.scene_type;
					displayClass.bounds = this.bounds;
				}

				// Token: 0x060005D1 RID: 1489 RVA: 0x0001D410 File Offset: 0x0001B610
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060005D2 RID: 1490 RVA: 0x0001D454 File Offset: 0x0001B654
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						SGameInfoTransferView sgameInfoTransferView = runtimes.runtime_recipe.For(i);
						this.OriginalLambdaBody(entity, in sgameInfoTransferView, runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060005D3 RID: 1491 RVA: 0x0001D4CF File Offset: 0x0001B6CF
				public void ScheduleTimeInitialize(GameInfoTransferView.UpdateView componentSystem, ref GameInfoTransferView.UpdateView.<>c__DisplayClass5_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060005D4 RID: 1492 RVA: 0x0001D4E8 File Offset: 0x0001B6E8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000483 RID: 1155
				public GameInfoTransferView.UpdateView <>4__this;

				// Token: 0x04000484 RID: 1156
				public DataObjectList dish_ids;

				// Token: 0x04000485 RID: 1157
				public DataObjectList upgrade_ids;

				// Token: 0x04000486 RID: 1158
				public SceneType scene_type;

				// Token: 0x04000487 RID: 1159
				public Bounds bounds;

				// Token: 0x04000488 RID: 1160
				private GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000489 RID: 1161
				[NativeDisableUnsafePtrRestriction]
				private unsafe GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400048A RID: 1162
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020001E5 RID: 485
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060005D5 RID: 1493 RVA: 0x0001D509 File Offset: 0x0001B709
					public void ScheduleTimeInitialize(GameInfoTransferView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_recipe.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060005D6 RID: 1494 RVA: 0x0001D534 File Offset: 0x0001B734
					public GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new GameInfoTransferView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_recipe = this.forParameter_recipe.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400048B RID: 1163
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400048C RID: 1164
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<SGameInfoTransferView> forParameter_recipe;

					// Token: 0x0400048D RID: 1165
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020001E6 RID: 486
					public struct Runtimes
					{
						// Token: 0x0400048E RID: 1166
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400048F RID: 1167
						public LambdaParameterValueProvider_IComponentData_Tag<SGameInfoTransferView>.Runtime runtime_recipe;

						// Token: 0x04000490 RID: 1168
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x020001E7 RID: 487
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<GameInfoTransferView.ViewData>
		{
			// Token: 0x060005D7 RID: 1495 RVA: 0x0001D590 File Offset: 0x0001B790
			public bool IsChangedFrom(GameInfoTransferView.ViewData check)
			{
				if (this.CurrentScene != check.CurrentScene)
				{
					return true;
				}
				if (this.CurrentGameplayBounds != check.CurrentGameplayBounds)
				{
					return true;
				}
				if (check.Unlocks.Count != this.Unlocks.Count)
				{
					return true;
				}
				if (check.Upgrades.Count != this.Upgrades.Count)
				{
					return true;
				}
				for (int i = 0; i < check.Unlocks.Count; i++)
				{
					if (check.Unlocks[i] != this.Unlocks[i])
					{
						return true;
					}
				}
				for (int j = 0; j < check.Upgrades.Count; j++)
				{
					if (check.Upgrades[j] != this.Upgrades[j])
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x04000491 RID: 1169
			[Key(0)]
			public DataObjectList Unlocks;

			// Token: 0x04000492 RID: 1170
			[Key(1)]
			public DataObjectList Upgrades;

			// Token: 0x04000493 RID: 1171
			[Key(2)]
			public SceneType CurrentScene;

			// Token: 0x04000494 RID: 1172
			[Key(3)]
			public Bounds CurrentGameplayBounds;
		}
	}
}
