using System;
using KitchenData;
using MessagePack;
using Platforms;
using Sirenix.Utilities;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000345 RID: 837
	[MessagePackObject(false)]
	public struct CRichPresenceData : IComponentData
	{
		// Token: 0x060009E5 RID: 2533 RVA: 0x0002BFB8 File Offset: 0x0002A1B8
		public RichPresenceData Convert()
		{
			RichPresenceData richPresenceData = new RichPresenceData
			{
				IsInGame = this.IsInGame,
				Day = this.Day,
				IsMultiplayer = this.IsMultiplayer,
				Players = this.Players
			};
			Dish dish;
			if (GameInfo.CurrentlyAvailableDishes.Count > 0 && GameData.Main.TryGet<Dish>(GameInfo.CurrentlyAvailableDishes[0].ID, out dish, false))
			{
				richPresenceData.MainDishImageKey = (dish.ImageKey.IsNullOrWhitespace() ? null : dish.ImageKey);
				richPresenceData.MainDishName = dish.Name;
			}
			return richPresenceData;
		}

		// Token: 0x040008E2 RID: 2274
		[Key(0)]
		public bool IsInGame;

		// Token: 0x040008E3 RID: 2275
		[Key(1)]
		public int Day;

		// Token: 0x040008E4 RID: 2276
		[Key(2)]
		public bool IsMultiplayer;

		// Token: 0x040008E5 RID: 2277
		[Key(3)]
		public int Players;
	}
}
