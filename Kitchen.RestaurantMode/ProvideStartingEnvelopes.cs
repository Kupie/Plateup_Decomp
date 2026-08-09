using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200012B RID: 299
	[UpdateBefore(typeof(CreateNewKitchen))]
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class ProvideStartingEnvelopes : RestaurantSystem
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x000125DC File Offset: 0x000107DC
		protected override void OnUpdate()
		{
			if (base.HasSingleton<ProvideStartingEnvelopes.SProvided>())
			{
				return;
			}
			if (!base.Has<SLayout>())
			{
				return;
			}
			base.World.Add<ProvideStartingEnvelopes.SProvided>();
			if (base.GetOrCreate<SPlayerLevel>().Level < 1)
			{
				return;
			}
			List<Vector3> postTiles = base.GetPostTiles(false);
			int num = 0;
			Vector3 fallbackTile;
			if (!this.FindTile(ref num, postTiles, out fallbackTile))
			{
				fallbackTile = base.GetFallbackTile();
			}
			if (Preferences.Get<bool>(Pref.ProvideStartingEnvelopesAsParcels))
			{
				PostHelpers.CreateApplianceParcel(base.EntityManager, fallbackTile, AssetReference.BookingDesk);
				return;
			}
			PostHelpers.CreateBlueprintLetter(base.EntityManager, fallbackTile, AssetReference.BookingDesk, 0f, -1, false);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001266C File Offset: 0x0001086C
		public bool FindTile(ref int placed_tile, List<Vector3> floor_tiles, out Vector3 candidate)
		{
			candidate = Vector3.zero;
			bool flag = false;
			while (!flag && placed_tile < floor_tiles.Count)
			{
				int num = placed_tile;
				placed_tile = num + 1;
				candidate = floor_tiles[num];
				if (base.TileManager.GetOccupant(candidate, OccupancyLayer.Default) == default(Entity))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0200012C RID: 300
		private struct SProvided : IComponentData
		{
		}
	}
}
