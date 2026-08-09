using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003C3 RID: 963
	public struct CPlayerCosmetics : IComponentData
	{
		// Token: 0x06000AC7 RID: 2759 RVA: 0x0002F4FC File Offset: 0x0002D6FC
		public PlayerCosmetic Get(CosmeticType type)
		{
			foreach (int num in this.Cosmetics)
			{
				PlayerCosmetic playerCosmetic;
				if (GameData.Main.TryGet<PlayerCosmetic>(num, out playerCosmetic, false) && playerCosmetic.CosmeticType == type)
				{
					return playerCosmetic;
				}
			}
			return null;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0002F568 File Offset: 0x0002D768
		public void Set(CosmeticType type, int id)
		{
			this.Cosmetics = CPlayerCosmetics.Set(this.Cosmetics, type, id);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0002F580 File Offset: 0x0002D780
		public static DataObjectList Set(DataObjectList cosmetics, CosmeticType type, int id)
		{
			bool flag = false;
			for (int i = 0; i < cosmetics.Count; i++)
			{
				int num = cosmetics[i];
				PlayerCosmetic playerCosmetic;
				if (GameData.Main.TryGet<PlayerCosmetic>(num, out playerCosmetic, false) && playerCosmetic.CosmeticType == type)
				{
					cosmetics[i] = id;
					flag = true;
				}
			}
			if (!flag)
			{
				cosmetics.Add(id);
			}
			for (int j = cosmetics.Count - 1; j >= 0; j--)
			{
				PlayerCosmetic playerCosmetic2;
				if (cosmetics[j] == 0 || !GameData.Main.TryGet<PlayerCosmetic>(cosmetics[j], out playerCosmetic2, false))
				{
					cosmetics.RemoveAt(j);
				}
			}
			return cosmetics;
		}

		// Token: 0x040009A0 RID: 2464
		public PlayerOutfit OutfitID;

		// Token: 0x040009A1 RID: 2465
		public PlayerShoe Shoe;

		// Token: 0x040009A2 RID: 2466
		public DataObjectList Cosmetics;
	}
}
