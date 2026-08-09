using System;
using System.Collections.Generic;
using System.Linq;
using Platforms;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200002D RID: 45
	public class GameData : IEquatable<GameData>, IDisposable
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00004160 File Offset: 0x00002360
		public string Parse(string str)
		{
			return this.Substitutions.Parse(str);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000416E File Offset: 0x0000236E
		public GameData(int size)
		{
			this.Prefabs = new Dictionary<int, GameObject>();
			this.ReferableObjects = default(ReferableObjects);
			this.Objects = new Dictionary<int, GameDataObject>();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000041A4 File Offset: 0x000023A4
		public void InitialiseViews()
		{
			this.ProcessesView = new ProcessesView();
			this.ProcessesView.Initialise(this);
			this.ItemSetView = new ItemSetView();
			this.ItemSetView.Initialise(this);
			this.DecoratorPrefabView = new DecoratorPrefabView();
			this.DecoratorPrefabView.Initialise(this);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000041F6 File Offset: 0x000023F6
		public void Dispose()
		{
			this.ProcessesView.Dispose();
			this.ItemSetView.Dispose();
			this.DecoratorPrefabView.Dispose();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000421C File Offset: 0x0000241C
		public void ReLocalise(Locale l)
		{
			if (this.GlobalLocalisation)
			{
				this.GlobalLocalisation.Localise(l, this.Substitutions);
			}
			if (this.Objects != null)
			{
				foreach (KeyValuePair<int, GameDataObject> keyValuePair in this.Objects)
				{
					try
					{
						keyValuePair.Value.Localise(l, this.Substitutions);
					}
					catch (Exception ex)
					{
						Debug.LogWarning(string.Format("Failed to localise {0} to {1}: {2}", keyValuePair.Value.name, l, ex));
						try
						{
							keyValuePair.Value.Localise(Locale.English, this.Substitutions);
						}
						catch (Exception ex2)
						{
							Debug.LogWarning(string.Format("Failed to localise {0} to {1}: {2}", keyValuePair.Value.name, Locale.English, ex2));
						}
					}
				}
			}
			if (this.Fonts != null)
			{
				foreach (FontLookup fontLookup in this.Fonts)
				{
					fontLookup.SetLocale(l);
				}
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004370 File Offset: 0x00002570
		public T Get<T>(int id) where T : GameDataObject
		{
			return (T)((object)this.Objects[id]);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004383 File Offset: 0x00002583
		public ICard GetCard(int id)
		{
			return (ICard)this.Objects[id];
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004396 File Offset: 0x00002596
		public GameDataObject Get(int id)
		{
			return this.Objects[id];
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000043A4 File Offset: 0x000025A4
		public bool Has(int id)
		{
			return this.Objects.ContainsKey(id);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000043B2 File Offset: 0x000025B2
		public bool Has<T>(int id)
		{
			return this.Objects.ContainsKey(id) && this.Objects[id] is T;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000043D8 File Offset: 0x000025D8
		public bool TryGet<T>(int id, out T output, bool warn_if_fail = false)
		{
			GameDataObject gameDataObject;
			if (this.Objects.TryGetValue(id, out gameDataObject) && gameDataObject is T)
			{
				T t = gameDataObject as T;
				output = t;
				return true;
			}
			if (warn_if_fail)
			{
				Debug.LogError(string.Format("Failed to find {0} with ID {1}", typeof(T), id));
			}
			output = default(T);
			return false;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000443C File Offset: 0x0000263C
		public IEnumerable<ICard> GetCards()
		{
			return (from o in this.Objects
				where o.Value is ICard
				select o.Value).Cast<ICard>();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000449C File Offset: 0x0000269C
		public IEnumerable<T> Get<T>() where T : GameDataObject
		{
			return (from o in this.Objects
				where o.Value is T
				select o.Value).Cast<T>();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000044FC File Offset: 0x000026FC
		public ICard GetHeatCard(Dish d, int level)
		{
			if (d.HeatOverride != null)
			{
				ICard card = d.HeatOverride.GetCard(level);
				if (card != null)
				{
					return card;
				}
			}
			if (this.DefaultHeatLevels == null)
			{
				return null;
			}
			ICard card2 = this.DefaultHeatLevels.GetCard(level);
			if (card2 != null)
			{
				return card2;
			}
			return null;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000454C File Offset: 0x0000274C
		public GameObject GetPrefab(int item)
		{
			return this.Prefabs[item];
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000455A File Offset: 0x0000275A
		public bool Equals(GameData other)
		{
			return other != null && (this == other || object.Equals(this.Objects, other.Objects));
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004578 File Offset: 0x00002778
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((GameData)obj)));
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000045A6 File Offset: 0x000027A6
		public override int GetHashCode()
		{
			if (this.Objects == null)
			{
				return 0;
			}
			return this.Objects.GetHashCode();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000045BD File Offset: 0x000027BD
		public static bool operator ==(GameData left, GameData right)
		{
			return object.Equals(left, right);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000045C6 File Offset: 0x000027C6
		public static bool operator !=(GameData left, GameData right)
		{
			return !object.Equals(left, right);
		}

		// Token: 0x04000112 RID: 274
		public static GameData Main;

		// Token: 0x04000113 RID: 275
		public StringSubstitutor Substitutions;

		// Token: 0x04000114 RID: 276
		public GlobalLocalisation GlobalLocalisation;

		// Token: 0x04000115 RID: 277
		public ProcessesView ProcessesView;

		// Token: 0x04000116 RID: 278
		public ItemSetView ItemSetView;

		// Token: 0x04000117 RID: 279
		public DecoratorPrefabView DecoratorPrefabView;

		// Token: 0x04000118 RID: 280
		public bool IsUserGeneratedContentAllowed = PlatformSettings.AllowUGC;

		// Token: 0x04000119 RID: 281
		public GameDifficultySettings Difficulty;

		// Token: 0x0400011A RID: 282
		public Dictionary<int, GameDataObject> Objects;

		// Token: 0x0400011B RID: 283
		public Dictionary<int, GameObject> Prefabs;

		// Token: 0x0400011C RID: 284
		public ReferableObjects ReferableObjects;

		// Token: 0x0400011D RID: 285
		public List<FontLookup> Fonts;

		// Token: 0x0400011E RID: 286
		public AchievementConfiguration AchievementConfiguration;

		// Token: 0x0400011F RID: 287
		public HeatLevels DefaultHeatLevels;
	}
}
