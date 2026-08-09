using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002E8 RID: 744
	public class KitchenDecorator : Decorator
	{
		// Token: 0x0600091C RID: 2332 RVA: 0x00026B0C File Offset: 0x00024D0C
		public override bool Decorate(Room room)
		{
			KitchenDecorator.<>c__DisplayClass0_0 CS$<>8__locals1 = new KitchenDecorator.<>c__DisplayClass0_0();
			CS$<>8__locals1.<>4__this = this;
			Queue<GameDataObject> queue = new Queue<GameDataObject>(this.Profile.RequiredAppliances);
			CS$<>8__locals1.used_tiles = new List<Vector3>(this.Decorations.Select((CLayoutAppliancePlacement d) => d.Position));
			CS$<>8__locals1.room_tiles = this.Blueprint.TilesOfRoom(room);
			foreach (LayoutPosition layoutPosition in CS$<>8__locals1.room_tiles)
			{
				if (this.Blueprint.HasFeature(layoutPosition, FeatureType.Hatch))
				{
					this.Decorations.Add(new CLayoutAppliancePlacement
					{
						Appliance = this.Profile.Counter.ID,
						Position = layoutPosition,
						Rotation = this.FindWallRotation(layoutPosition)
					});
					CS$<>8__locals1.used_tiles.Add(layoutPosition);
				}
			}
			LayoutPosition layoutPosition2 = CS$<>8__locals1.<Decorate>g__next_tile|1(CS$<>8__locals1.room_tiles.Where((LayoutPosition x) => !CS$<>8__locals1.used_tiles.Contains(x)).ToList<LayoutPosition>().Random<LayoutPosition>());
			while (queue.Count > 0)
			{
				this.Decorations.Add(new CLayoutAppliancePlacement
				{
					Appliance = queue.Dequeue().ID,
					Position = layoutPosition2,
					Rotation = this.FindWallRotation(layoutPosition2)
				});
				CS$<>8__locals1.used_tiles.Add(layoutPosition2);
				layoutPosition2 = CS$<>8__locals1.<Decorate>g__next_tile|1(layoutPosition2);
			}
			return true;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00026CB8 File Offset: 0x00024EB8
		private Quaternion FindWallRotation(LayoutPosition pos)
		{
			Room room = this.Blueprint[pos];
			foreach (LayoutPosition layoutPosition in LayoutHelpers.Directions)
			{
				LayoutPosition layoutPosition2 = layoutPosition + pos;
				if (this.Blueprint[layoutPosition2].ID != room.ID)
				{
					return Quaternion.LookRotation(new Vector3((float)layoutPosition.x, 0f, (float)layoutPosition.y), Vector3.up);
				}
			}
			return Quaternion.identity;
		}
	}
}
