using System;
using System.Collections.Generic;
using KitchenEditor;
using Platforms;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200002F RID: 47
	[CreateAssetMenu(fileName = "GameData", menuName = "Kitchen/GameData Helper", order = 2)]
	public class GameDataConstructor : KitchenObject, IGameDataObjectMap
	{
		// Token: 0x06000072 RID: 114 RVA: 0x000045D2 File Offset: 0x000027D2
		public T Get<T>(int id) where T : GameDataObject
		{
			return (T)((object)this.All[id]);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000045E5 File Offset: 0x000027E5
		public T Get<T>(T obj) where T : GameDataObject
		{
			return (T)((object)this.All[obj.ID]);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004602 File Offset: 0x00002802
		public void Populate()
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004604 File Offset: 0x00002804
		public GameData BuildGameData()
		{
			GameData gameData = new GameData(1000);
			gameData.AchievementConfiguration = this.AchievementConfiguration;
			gameData.ReferableObjects = this.ReferableObjects;
			foreach (GameDataObject gameDataObject in this.GameDataObjects)
			{
				try
				{
					gameDataObject.SetupForGame();
					Locale currentLocale = Localisation.CurrentLocale;
					gameDataObject.Localise(currentLocale, this.StringSubstitutions);
					GlobalLocalisation globalLocalisation = gameDataObject as GlobalLocalisation;
					if (globalLocalisation != null)
					{
						gameData.GlobalLocalisation = globalLocalisation;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("Failed to initialise GDO " + gameDataObject.name);
					Debug.LogError(ex);
				}
			}
			if (!Application.isEditor || Application.isPlaying)
			{
				foreach (FontLookup fontLookup in this.Fonts)
				{
					try
					{
						Locale currentLocale2 = Localisation.CurrentLocale;
						fontLookup.SetLocale(currentLocale2);
					}
					catch (Exception ex2)
					{
						Debug.LogError("Failed to initialise Font " + fontLookup.name);
						Debug.LogError(ex2);
					}
				}
			}
			foreach (ProcessGraph processGraph in this.ProcessGraphs)
			{
				try
				{
					processGraph.AddData(this);
				}
				catch (Exception ex3)
				{
					Debug.LogError("Failed to initialise graph " + processGraph.name);
					Debug.LogError(ex3);
				}
			}
			foreach (UnlockGraph unlockGraph in this.UnlockGraphs)
			{
				try
				{
					unlockGraph.AddData(this);
				}
				catch (Exception ex4)
				{
					Debug.LogError("Failed to initialise graph " + unlockGraph.name);
					Debug.LogError(ex4);
				}
			}
			foreach (ResearchGraph researchGraph in this.ResearchGraphs)
			{
				try
				{
					researchGraph.AddData(this);
				}
				catch (Exception ex5)
				{
					Debug.LogError("Failed to initialise graph " + researchGraph.name);
					Debug.LogError(ex5);
				}
			}
			gameData.Substitutions = this.StringSubstitutions;
			gameData.Difficulty = this.Difficulty;
			gameData.Fonts = this.Fonts;
			foreach (GameDataObject gameDataObject2 in this.GameDataObjects)
			{
				if (gameData.Objects.ContainsKey(gameDataObject2.ID))
				{
					Debug.LogWarning(string.Format("Duplicate key found for object with ID {0}! This duplicate will not be added...", gameDataObject2.ID));
				}
				else
				{
					gameData.Objects.Add(gameDataObject2.ID, gameDataObject2);
					IHasPrefab hasPrefab = gameDataObject2 as IHasPrefab;
					if (hasPrefab != null)
					{
						gameData.Prefabs.Add(gameDataObject2.ID, hasPrefab.Prefab);
					}
				}
			}
			if (gameData.DefaultHeatLevels == null)
			{
				foreach (HeatLevels heatLevels in gameData.Get<HeatLevels>())
				{
					if (heatLevels.IsDefaultLevels)
					{
						gameData.DefaultHeatLevels = heatLevels;
						heatLevels.SetCardLevels();
						break;
					}
				}
			}
			foreach (GameDataObject gameDataObject3 in this.GameDataObjects)
			{
				gameDataObject3.SetupFinal();
			}
			gameData.InitialiseViews();
			if (Platform.Current != null)
			{
				Platform.Current.LoadAchievements(this.AchievementConfiguration);
			}
			return gameData;
		}

		// Token: 0x04000120 RID: 288
		public Dictionary<int, GameDataObject> All;

		// Token: 0x04000121 RID: 289
		public List<GameDataObject> GameDataObjects;

		// Token: 0x04000122 RID: 290
		public List<ProcessGraph> ProcessGraphs;

		// Token: 0x04000123 RID: 291
		public List<UnlockGraph> UnlockGraphs;

		// Token: 0x04000124 RID: 292
		public List<ResearchGraph> ResearchGraphs;

		// Token: 0x04000125 RID: 293
		public GameDifficultySettings Difficulty;

		// Token: 0x04000126 RID: 294
		public StringSubstitutor StringSubstitutions;

		// Token: 0x04000127 RID: 295
		public ReferableObjects ReferableObjects;

		// Token: 0x04000128 RID: 296
		public List<FontLookup> Fonts;

		// Token: 0x04000129 RID: 297
		public AchievementConfiguration AchievementConfiguration;
	}
}
