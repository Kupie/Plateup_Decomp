using System;
using KitchenData;
using MessagePack;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003B2 RID: 946
	public static class SaveUpgrades
	{
		// Token: 0x06000AB6 RID: 2742 RVA: 0x0002EF73 File Offset: 0x0002D173
		public static bool DoesLoadedEntityMatch(EntityManager em, Entity e)
		{
			return em.HasComponent<CUpgrade>(e);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0002EF80 File Offset: 0x0002D180
		public static bool Recreate(EntityManager save, EntityManager em, Entity e)
		{
			SaveUpgrades.V1 v;
			if (save.RequireComponent(e, out v))
			{
				if (!GameData.Main.Has(v.ID))
				{
					return false;
				}
				Entity entity = em.CreateEntity(new ComponentType[] { typeof(CPersistThroughSceneChanges) });
				em.AddComponentData<CUpgrade>(entity, new CUpgrade
				{
					ID = v.ID,
					IsFromLevel = true
				});
				if (v.HasLocation)
				{
					em.AddComponentData<CPosition>(entity, new CPosition(v.Location));
				}
				return true;
			}
			else
			{
				SaveUpgrades.V2 v2;
				if (!save.RequireComponent(e, out v2))
				{
					return false;
				}
				if (!GameData.Main.Has(v2.ID))
				{
					return false;
				}
				Entity entity2 = em.CreateEntity(new ComponentType[] { typeof(CPersistThroughSceneChanges) });
				em.AddComponentData<CUpgrade>(entity2, new CUpgrade
				{
					ID = v2.ID,
					IsFromLevel = v2.IsFromLevel
				});
				if (v2.HasLocation)
				{
					em.AddComponentData<CPosition>(entity2, new CPosition(v2.Location));
				}
				return true;
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0002F0AC File Offset: 0x0002D2AC
		public static bool Save(EntityManager em, Entity e, out SaveUpgrades.V2 output)
		{
			CUpgrade cupgrade;
			if (!em.RequireComponent(e, out cupgrade))
			{
				output = default(SaveUpgrades.V2);
				return false;
			}
			CHeldBy cheldBy;
			CPosition cposition;
			if (em.RequireComponent(e, out cheldBy) && em.RequireComponent(cheldBy, out cposition))
			{
				output = new SaveUpgrades.V2
				{
					ID = cupgrade.ID,
					Location = cposition,
					HasLocation = true,
					IsFromLevel = cupgrade.IsFromLevel
				};
				return true;
			}
			CPosition cposition2;
			if (em.RequireComponent(e, out cposition2))
			{
				output = new SaveUpgrades.V2
				{
					ID = cupgrade.ID,
					Location = cposition2,
					HasLocation = true,
					IsFromLevel = cupgrade.IsFromLevel
				};
				return true;
			}
			output = new SaveUpgrades.V2
			{
				ID = cupgrade.ID,
				IsFromLevel = cupgrade.IsFromLevel
			};
			return true;
		}

		// Token: 0x020003B3 RID: 947
		[MessagePackObject(false)]
		[Serializable]
		public struct V1 : IComponentData
		{
			// Token: 0x04000987 RID: 2439
			[Key(0)]
			public int ID;

			// Token: 0x04000988 RID: 2440
			[Key(1)]
			public bool HasLocation;

			// Token: 0x04000989 RID: 2441
			[Key(2)]
			public Vector3 Location;
		}

		// Token: 0x020003B4 RID: 948
		[MessagePackObject(false)]
		[Serializable]
		public struct V2 : IComponentData
		{
			// Token: 0x0400098A RID: 2442
			[Key(0)]
			public int ID;

			// Token: 0x0400098B RID: 2443
			[Key(1)]
			public bool IsFromLevel;

			// Token: 0x0400098C RID: 2444
			[Key(2)]
			public bool HasLocation;

			// Token: 0x0400098D RID: 2445
			[Key(3)]
			public Vector3 Location;
		}
	}
}
