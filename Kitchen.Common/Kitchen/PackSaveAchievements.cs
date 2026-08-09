using System;
using System.Collections.Generic;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000366 RID: 870
	public class PackSaveAchievements
	{
		// Token: 0x02000367 RID: 871
		public class Save : PackSaver<PackSaveAchievements.V1>
		{
			// Token: 0x06000A3C RID: 2620 RVA: 0x0002D4A6 File Offset: 0x0002B6A6
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000368 RID: 872
		public class LoadV1 : PackLoader<PackSaveAchievements.V1>
		{
			// Token: 0x06000A3E RID: 2622 RVA: 0x0002D4B6 File Offset: 0x0002B6B6
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000369 RID: 873
		[MessagePackObject(false)]
		[AutoUnionIndex(9)]
		[Serializable]
		public struct V1 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A3F RID: 2623 RVA: 0x0002D4C0 File Offset: 0x0002B6C0
			public bool Save(EntityManager em, Entity e)
			{
				if (!em.HasComponent<SAchievementMarker>(e))
				{
					return false;
				}
				if (this.UnlockedAchievements == null)
				{
					this.UnlockedAchievements = new HashSet<string>();
					foreach (string text in Achievements.Unlocked)
					{
						this.UnlockedAchievements.Add(text);
					}
				}
				if (this.DishHeats == null)
				{
					this.DishHeats = new Dictionary<int, int>();
					foreach (KeyValuePair<int, int> keyValuePair in Achievements.DishHeats)
					{
						this.DishHeats.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				return true;
			}

			// Token: 0x06000A40 RID: 2624 RVA: 0x0002D5A0 File Offset: 0x0002B7A0
			public void Load(EntityManager em)
			{
				if (this.UnlockedAchievements != null)
				{
					foreach (string text in this.UnlockedAchievements)
					{
						Achievements.Unlock(text, false);
					}
				}
				if (this.DishHeats != null)
				{
					foreach (KeyValuePair<int, int> keyValuePair in this.DishHeats)
					{
						Achievements.SetHeat(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}

			// Token: 0x04000936 RID: 2358
			[Key(0)]
			public HashSet<string> UnlockedAchievements;

			// Token: 0x04000937 RID: 2359
			[Key(1)]
			public Dictionary<int, int> DishHeats;
		}
	}
}
