using System;
using System.Collections.Generic;
using System.Linq;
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
	// Token: 0x0200013C RID: 316
	[Serializable]
	public class UpgradesTrackView : UpdatableObjectView<UpgradesTrackView.ViewData>
	{
		// Token: 0x06000395 RID: 917 RVA: 0x0001570C File Offset: 0x0001390C
		protected void Setup(List<LevelUpgradeSet> level_sets)
		{
			this.DishTemplate.GameObject.SetActive(false);
			this.DishTemplateLocked.SetActive(false);
			int num = 0;
			foreach (LevelUpgradeSet levelUpgradeSet in level_sets)
			{
				foreach (LevelUpgrade levelUpgrade in levelUpgradeSet.Upgrades)
				{
					Dish dish = levelUpgrade.Upgrade as Dish;
					if (dish != null)
					{
						Vector3 vector = this.DishStart + this.DishOffsetRow * (float)(num % this.DishesPerRow) + this.DishOffsetColumn * (float)(num / this.DishesPerRow);
						DishChoiceView dishChoiceView = global::UnityEngine.Object.Instantiate<DishChoiceView>(this.DishTemplate);
						dishChoiceView.transform.parent = this.DishTemplate.transform.parent;
						dishChoiceView.transform.localPosition = vector;
						dishChoiceView.UpdateData(new DishChoiceView.ViewData
						{
							Dish = dish.ID
						});
						dishChoiceView.transform.localScale = Vector3.one;
						HeatDisplay componentInChildren = dishChoiceView.GetComponentInChildren<HeatDisplay>();
						GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.DishTemplateLocked);
						gameObject.transform.parent = this.DishTemplateLocked.transform.parent;
						gameObject.transform.localPosition = vector;
						gameObject.transform.localScale = Vector3.one;
						this.DishObjects.Add(new UpgradesTrackView.LevelObject
						{
							Level = levelUpgrade.Level,
							Dish = dish,
							Locked = gameObject,
							Unlocked = dishChoiceView.gameObject,
							HeatDisplay = componentInChildren
						});
						num++;
					}
				}
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001592C File Offset: 0x00013B2C
		protected override void UpdateData(UpgradesTrackView.ViewData data)
		{
			if (!this.IsInitialised)
			{
				this.IsInitialised = true;
				this.LevelSets = GameData.Main.Get<LevelUpgradeSet>().ToList<LevelUpgradeSet>();
				this.Setup(this.LevelSets);
			}
			ValueTuple<int, int> valueTuple = this.Count<Dish>(this.LevelSets, data.Level);
			foreach (UpgradesTrackView.LevelObject levelObject in this.DishObjects)
			{
				int num = -1;
				for (int i = 0; i < data.DishIDs.Count; i++)
				{
					if (data.DishIDs[i] == levelObject.Dish.ID)
					{
						num = i;
						break;
					}
				}
				bool flag = num == -1;
				levelObject.Locked.SetActive(flag);
				levelObject.Unlocked.SetActive(!flag);
				if (!flag && levelObject.HeatDisplay != null)
				{
					levelObject.HeatDisplay.SetHeat(data.DishHeats[num]);
				}
			}
			if (this.DishesLabel != null)
			{
				this.DishesLabel.text = string.Format("{0}/{1}", valueTuple.Item1, valueTuple.Item2);
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00015A84 File Offset: 0x00013C84
		public ValueTuple<int, int> Count<T>(List<LevelUpgradeSet> level_sets, int level)
		{
			int num = 0;
			int num2 = 0;
			foreach (LevelUpgradeSet levelUpgradeSet in level_sets)
			{
				foreach (LevelUpgrade levelUpgrade in levelUpgradeSet.Upgrades)
				{
					IUpgrade upgrade = levelUpgrade.Upgrade;
					if (upgrade is T)
					{
						T t = (T)((object)upgrade);
						num++;
						if (levelUpgrade.Level <= level)
						{
							num2++;
						}
					}
				}
			}
			return new ValueTuple<int, int>(num2, num);
		}

		// Token: 0x04000347 RID: 839
		[Header("References")]
		[SerializeField]
		private TextMeshPro DishesLabel;

		// Token: 0x04000348 RID: 840
		[SerializeField]
		private List<UpgradesTrackView.LevelObject> DishObjects = new List<UpgradesTrackView.LevelObject>();

		// Token: 0x04000349 RID: 841
		[SerializeField]
		private DishChoiceView DishTemplate;

		// Token: 0x0400034A RID: 842
		[SerializeField]
		private GameObject DishTemplateLocked;

		// Token: 0x0400034B RID: 843
		[SerializeField]
		private Vector3 DishStart;

		// Token: 0x0400034C RID: 844
		[SerializeField]
		private Vector3 DishOffsetRow;

		// Token: 0x0400034D RID: 845
		[SerializeField]
		private Vector3 DishOffsetColumn;

		// Token: 0x0400034E RID: 846
		[SerializeField]
		private int DishesPerRow;

		// Token: 0x0400034F RID: 847
		private bool IsInitialised;

		// Token: 0x04000350 RID: 848
		private List<LevelUpgradeSet> LevelSets;

		// Token: 0x0200013D RID: 317
		public class UpdateView : IncrementalViewSystemBase<UpgradesTrackView.ViewData>
		{
			// Token: 0x06000399 RID: 921 RVA: 0x00015B4F File Offset: 0x00013D4F
			protected override void Initialise()
			{
				this.Dishes = base.GetEntityQuery(new ComponentType[] { typeof(CDishUpgrade) });
			}

			// Token: 0x0600039A RID: 922 RVA: 0x00015B7C File Offset: 0x00013D7C
			protected override void OnUpdate()
			{
				UpgradesTrackView.UpdateView.<>c__DisplayClass2_0 CS$<>8__locals1 = new UpgradesTrackView.UpdateView.<>c__DisplayClass2_0();
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.current_level = base.GetOrDefault<SPlayerLevel>().Level;
				CS$<>8__locals1.dish_list = this.Dishes.AsDataObjectList((CDishUpgrade e) => e.DishID);
				CS$<>8__locals1.heat_list = default(DataObjectList);
				foreach (int num in CS$<>8__locals1.dish_list)
				{
					CS$<>8__locals1.heat_list.Add(Achievements.GetHeat(num));
				}
				ForEachLambdaJobDescription entities = base.Entities;
				UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(CS$<>8__locals1);
			}

			// Token: 0x0600039C RID: 924 RVA: 0x00015CF0 File Offset: 0x00013EF0
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = UpgradesTrackView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600039D RID: 925 RVA: 0x00015D28 File Offset: 0x00013F28
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CUpgradesTracker>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000351 RID: 849
			private EntityQuery Dishes;

			// Token: 0x04000352 RID: 850
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000353 RID: 851
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000140 RID: 320
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060003A3 RID: 931 RVA: 0x00015DC4 File Offset: 0x00013FC4
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView view, in CUpgradesTracker xp)
				{
					this.<>4__this.SendUpdate(view.Identifier, new UpgradesTrackView.ViewData
					{
						Level = this.current_level,
						DishIDs = this.dish_list,
						DishHeats = this.heat_list
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x060003A4 RID: 932 RVA: 0x00015E14 File Offset: 0x00014014
				public void ReadFromDisplayClass(UpgradesTrackView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.current_level = displayClass.current_level;
					this.dish_list = displayClass.dish_list;
					this.heat_list = displayClass.heat_list;
				}

				// Token: 0x060003A5 RID: 933 RVA: 0x00015E46 File Offset: 0x00014046
				public void WriteToDisplayClass(UpgradesTrackView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.current_level = this.current_level;
					displayClass.dish_list = this.dish_list;
					displayClass.heat_list = this.heat_list;
				}

				// Token: 0x060003A6 RID: 934 RVA: 0x00015E78 File Offset: 0x00014078
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060003A7 RID: 935 RVA: 0x00015EBC File Offset: 0x000140BC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_view.For(i);
						CUpgradesTracker cupgradesTracker = runtimes.runtime_xp.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in cupgradesTracker);
					}
				}

				// Token: 0x060003A8 RID: 936 RVA: 0x00015F46 File Offset: 0x00014146
				public void ScheduleTimeInitialize(UpgradesTrackView.UpdateView componentSystem, UpgradesTrackView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(displayClass);
				}

				// Token: 0x060003A9 RID: 937 RVA: 0x00015F60 File Offset: 0x00014160
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400035A RID: 858
				public UpgradesTrackView.UpdateView <>4__this;

				// Token: 0x0400035B RID: 859
				public int current_level;

				// Token: 0x0400035C RID: 860
				public DataObjectList dish_list;

				// Token: 0x0400035D RID: 861
				public DataObjectList heat_list;

				// Token: 0x0400035E RID: 862
				private UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400035F RID: 863
				[NativeDisableUnsafePtrRestriction]
				private unsafe UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000360 RID: 864
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000141 RID: 321
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060003AA RID: 938 RVA: 0x00015F81 File Offset: 0x00014181
					public void ScheduleTimeInitialize(UpgradesTrackView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_xp.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060003AB RID: 939 RVA: 0x00015FB8 File Offset: 0x000141B8
					public UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new UpgradesTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_xp = this.forParameter_xp.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000361 RID: 865
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000362 RID: 866
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000363 RID: 867
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x04000364 RID: 868
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CUpgradesTracker> forParameter_xp;

					// Token: 0x02000142 RID: 322
					public struct Runtimes
					{
						// Token: 0x04000365 RID: 869
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000366 RID: 870
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000367 RID: 871
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x04000368 RID: 872
						public LambdaParameterValueProvider_IComponentData_Tag<CUpgradesTracker>.Runtime runtime_xp;
					}
				}
			}
		}

		// Token: 0x02000143 RID: 323
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<UpgradesTrackView.ViewData>
		{
			// Token: 0x060003AC RID: 940 RVA: 0x00016029 File Offset: 0x00014229
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<UpgradesTrackView>(false);
			}

			// Token: 0x060003AD RID: 941 RVA: 0x00016032 File Offset: 0x00014232
			public bool IsChangedFrom(UpgradesTrackView.ViewData check)
			{
				return this.Level != check.Level || this.DishIDs.IsIdentical(check.DishIDs) || this.DishHeats.IsIdentical(check.DishHeats);
			}

			// Token: 0x04000369 RID: 873
			[Key(0)]
			public int Level;

			// Token: 0x0400036A RID: 874
			[Key(1)]
			public DataObjectList DishIDs;

			// Token: 0x0400036B RID: 875
			[Key(2)]
			public DataObjectList DishHeats;
		}

		// Token: 0x02000144 RID: 324
		public struct LevelObject
		{
			// Token: 0x0400036C RID: 876
			public int Level;

			// Token: 0x0400036D RID: 877
			public Dish Dish;

			// Token: 0x0400036E RID: 878
			public GameObject Locked;

			// Token: 0x0400036F RID: 879
			public GameObject Unlocked;

			// Token: 0x04000370 RID: 880
			public HeatDisplay HeatDisplay;
		}
	}
}
