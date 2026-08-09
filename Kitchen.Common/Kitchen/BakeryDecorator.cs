using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002D2 RID: 722
	public class BakeryDecorator : Decorator
	{
		// Token: 0x060008E4 RID: 2276 RVA: 0x00024E88 File Offset: 0x00023088
		public override bool Decorate(Room _)
		{
			BakeryDecorator.<>c__DisplayClass1_0 CS$<>8__locals1 = new BakeryDecorator.<>c__DisplayClass1_0();
			CS$<>8__locals1.<>4__this = this;
			BakeryDecorator.DecorationsConfiguration decorationsConfiguration = this.Configuration as BakeryDecorator.DecorationsConfiguration;
			if (decorationsConfiguration == null)
			{
				return false;
			}
			Queue<GameDataObject> queue = new Queue<GameDataObject>(decorationsConfiguration.Ingredients);
			CS$<>8__locals1.used_tiles = new List<Vector3>(this.Decorations.Select((CLayoutAppliancePlacement d) => d.Position));
			foreach (Room room in this.Blueprint.Rooms())
			{
				RoomType type = room.Type;
				HashSet<LayoutPosition> hashSet;
				if (type != RoomType.Unassigned)
				{
					if (type != RoomType.Storage)
					{
						continue;
					}
				}
				else
				{
					hashSet = this.Blueprint.TilesOfRoom(room);
					using (HashSet<LayoutPosition>.Enumerator enumerator2 = hashSet.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							LayoutPosition layoutPosition = enumerator2.Current;
							if (this.Blueprint.HasFeature(layoutPosition, FeatureType.Hatch) && !this.Blueprint.HasFeature(layoutPosition, FeatureType.Door))
							{
								this.Decorations.Add(new CLayoutAppliancePlacement
								{
									Appliance = this.Profile.Counter.ID,
									Position = layoutPosition,
									Rotation = this.FindWallRotation(layoutPosition)
								});
							}
						}
						continue;
					}
				}
				hashSet = this.Blueprint.TilesOfRoom(room);
				BakeryDecorator.<>c__DisplayClass1_0 CS$<>8__locals2 = CS$<>8__locals1;
				HashSet<LayoutPosition> hashSet2 = hashSet;
				IEnumerable<LayoutPosition> enumerable = hashSet;
				Func<LayoutPosition, bool> func;
				if ((func = CS$<>8__locals1.<>9__2) == null)
				{
					func = (CS$<>8__locals1.<>9__2 = (LayoutPosition x) => !CS$<>8__locals1.used_tiles.Contains(x));
				}
				LayoutPosition layoutPosition2 = CS$<>8__locals2.<Decorate>g__next_tile|1(hashSet2, enumerable.Where(func).ToList<LayoutPosition>().Random<LayoutPosition>());
				while (queue.Count > 0)
				{
					this.Decorations.Add(new CLayoutAppliancePlacement
					{
						Appliance = queue.Dequeue().ID,
						Position = layoutPosition2,
						Rotation = this.FindWallRotation(layoutPosition2)
					});
					CS$<>8__locals1.used_tiles.Add(layoutPosition2);
					layoutPosition2 = CS$<>8__locals1.<Decorate>g__next_tile|1(hashSet, layoutPosition2);
				}
			}
			return true;
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x000250E0 File Offset: 0x000232E0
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

		// Token: 0x020002D3 RID: 723
		[UsedImplicitly]
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x1700005E RID: 94
			// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00025190 File Offset: 0x00023390
			public IDecorator Decorator
			{
				get
				{
					return new BakeryDecorator();
				}
			}

			// Token: 0x040007A5 RID: 1957
			public List<Appliance> Ingredients = new List<Appliance>();
		}
	}
}
