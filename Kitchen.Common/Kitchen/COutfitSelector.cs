using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200034F RID: 847
	public struct COutfitSelector : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x060009F9 RID: 2553 RVA: 0x0002C498 File Offset: 0x0002A698
		public COutfitSelector Next()
		{
			for (int i = 0; i < COutfitSelector.Outfits.Count; i++)
			{
				if (COutfitSelector.Outfits[i] == this.OutfitID)
				{
					int num = (i + 1) % COutfitSelector.Outfits.Count;
					return new COutfitSelector
					{
						OutfitID = COutfitSelector.Outfits[num]
					};
				}
			}
			return new COutfitSelector
			{
				OutfitID = PlayerOutfit.Chef
			};
		}

		// Token: 0x040008FF RID: 2303
		public static List<PlayerOutfit> Outfits = new List<PlayerOutfit>
		{
			PlayerOutfit.Chef,
			PlayerOutfit.Waiter,
			PlayerOutfit.Apron
		};

		// Token: 0x04000900 RID: 2304
		public PlayerOutfit OutfitID;
	}
}
