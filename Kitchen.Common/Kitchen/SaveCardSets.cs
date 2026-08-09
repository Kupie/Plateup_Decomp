using System;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003A9 RID: 937
	public static class SaveCardSets
	{
		// Token: 0x06000AA6 RID: 2726 RVA: 0x0002E908 File Offset: 0x0002CB08
		public static bool DoesLoadedEntityMatch(EntityManager em, Entity e)
		{
			return em.HasComponent<CFranchiseItem>(e);
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x0002E914 File Offset: 0x0002CB14
		public static bool Recreate(EntityManager save, EntityManager em, Entity e)
		{
			SaveCardSets.V2 v;
			if (save.RequireComponent(e, out v) && save.HasComponent<SaveCardSets.V1Buffer>(e))
			{
				Entity entity = em.CreateEntity(new ComponentType[]
				{
					typeof(CPersistentItem),
					typeof(CFranchiseItem),
					typeof(CFranchiseTier),
					typeof(CPersistThroughSceneChanges)
				});
				em.SetComponentData<CPersistentItem>(entity, new CPersistentItem
				{
					Type = PersistentStorageType.FranchiseCardSet,
					ItemID = AssetReference.FranchiseCardSet
				});
				em.SetComponentData<CFranchiseTier>(entity, new CFranchiseTier
				{
					Tier = v.Tier
				});
				DataObjectList dataObjectList = default(DataObjectList);
				foreach (SaveCardSets.V1Buffer v1Buffer in save.GetBuffer<SaveCardSets.V1Buffer>(e))
				{
					ICard card;
					if (GameData.Main.TryGet<ICard>(v1Buffer.CardID, out card, true))
					{
						dataObjectList.Add(v1Buffer.CardID);
					}
				}
				em.SetComponentData<CFranchiseItem>(entity, new CFranchiseItem
				{
					Name = v.Name,
					Cards = dataObjectList
				});
				return true;
			}
			SaveCardSets.V1 v2;
			if (save.RequireComponent(e, out v2) && save.HasComponent<SaveCardSets.V1Buffer>(e))
			{
				Entity entity2 = em.CreateEntity(new ComponentType[]
				{
					typeof(CPersistentItem),
					typeof(CFranchiseItem),
					typeof(CFranchiseTier),
					typeof(CPersistThroughSceneChanges)
				});
				em.SetComponentData<CPersistentItem>(entity2, new CPersistentItem
				{
					Type = PersistentStorageType.FranchiseCardSet,
					ItemID = AssetReference.FranchiseCardSet
				});
				em.SetComponentData<CFranchiseTier>(entity2, new CFranchiseTier
				{
					Tier = v2.Tier
				});
				if (v2.HasLocation)
				{
					em.AddComponentData<CPosition>(entity2, new CPosition(v2.Location));
				}
				DataObjectList dataObjectList2 = default(DataObjectList);
				foreach (SaveCardSets.V1Buffer v1Buffer2 in save.GetBuffer<SaveCardSets.V1Buffer>(e))
				{
					dataObjectList2.Add(v1Buffer2.CardID);
				}
				em.SetComponentData<CFranchiseItem>(entity2, new CFranchiseItem
				{
					Cards = dataObjectList2
				});
				return true;
			}
			return false;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0002EBE4 File Offset: 0x0002CDE4
		public static bool Save(EntityManager em, Entity e, EntityManager em_out)
		{
			Debug.LogError("Tried to use outdated save mechanism for card sets");
			return false;
		}

		// Token: 0x020003AA RID: 938
		[MessagePackObject(false)]
		[Serializable]
		public struct V1 : IComponentData
		{
			// Token: 0x0400097C RID: 2428
			[Key(0)]
			public bool HasLocation;

			// Token: 0x0400097D RID: 2429
			[Key(1)]
			public int Tier;

			// Token: 0x0400097E RID: 2430
			[Key(2)]
			public Vector3 Location;
		}

		// Token: 0x020003AB RID: 939
		public struct V2 : IComponentData
		{
			// Token: 0x0400097F RID: 2431
			public int Tier;

			// Token: 0x04000980 RID: 2432
			public FixedString64 Name;
		}

		// Token: 0x020003AC RID: 940
		[InternalBufferCapacity(15)]
		public struct V1Buffer : IBufferElementData
		{
			// Token: 0x04000981 RID: 2433
			public int CardID;
		}
	}
}
