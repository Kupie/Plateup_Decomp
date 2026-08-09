using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Kitchen.Layouts;
using Kitchen.Layouts.Features;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002D8 RID: 728
	public class ConveyorDecorator : Decorator
	{
		// Token: 0x060008F3 RID: 2291 RVA: 0x0002554C File Offset: 0x0002374C
		public override bool Decorate(Room _)
		{
			ConveyorDecorator.DecorationsConfiguration decorationsConfiguration = this.Configuration as ConveyorDecorator.DecorationsConfiguration;
			if (decorationsConfiguration == null)
			{
				return false;
			}
			for (int i = 0; i < this.Blueprint.Features.Count; i++)
			{
				if (this.Blueprint.Features[i].Type == FeatureType.Door)
				{
					this.Blueprint.Features[i].Type = FeatureType.EmployeesOnlyDoor;
				}
			}
			Bounds bounds = this.Blueprint.GetBounds();
			Room room = this.Blueprint[(int)bounds.min.x, 0];
			Room room2 = this.Blueprint[(int)bounds.max.x, 0];
			HashSet<LayoutPosition> hashSet = new HashSet<LayoutPosition>();
			this.ConnectRooms(room, decorationsConfiguration, hashSet);
			bool flag = true;
			this.AddSheds(room, decorationsConfiguration, hashSet, ref flag);
			this.AddSheds(room2, decorationsConfiguration, hashSet, ref flag);
			return true;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00025628 File Offset: 0x00023828
		private void AddSheds(Room outside_room, ConveyorDecorator.DecorationsConfiguration config, HashSet<LayoutPosition> reserved, ref bool is_output)
		{
			List<Feature> featuresBetweenRoomAndType = this.Blueprint.GetFeaturesBetweenRoomAndType(outside_room, RoomType.Kitchen, FeatureType.Hatch);
			featuresBetweenRoomAndType.AddRange(this.Blueprint.GetFeaturesBetweenRoomAndType(outside_room, RoomType.Dining, FeatureType.Hatch));
			foreach (ValueTuple<LayoutPosition, LayoutPosition> valueTuple in from h in featuresBetweenRoomAndType
				where !reserved.Contains(h.Tile1) && !reserved.Contains(h.Tile2)
				select this.Blueprint.GetOrderedTiles(h, outside_room) into r
				orderby global::UnityEngine.Random.value
				select r)
			{
				Orientation relativeOrientation = OrientationHelpers.GetRelativeOrientation(valueTuple.Item2, valueTuple.Item1);
				base.NewPiece(config.Grabber, valueTuple.Item1, is_output ? relativeOrientation.Flip() : relativeOrientation);
				base.NewPiece(is_output ? config.ShedOutputPlaceholder : config.ShedInputPlaceholder, valueTuple.Item1 + relativeOrientation.ToOffset(), relativeOrientation);
				is_output = !is_output;
			}
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00025770 File Offset: 0x00023970
		private void ConnectRooms(Room outside_room, ConveyorDecorator.DecorationsConfiguration config, HashSet<LayoutPosition> reserved)
		{
			Feature feature = this.Blueprint.GetFeaturesBetweenRoomAndType(outside_room, RoomType.Kitchen, FeatureType.Hatch).First<Feature>();
			Feature feature2 = this.Blueprint.GetFeaturesBetweenRoomAndType(outside_room, RoomType.Dining, FeatureType.Hatch).First<Feature>();
			reserved.Add(feature.Tile1);
			reserved.Add(feature.Tile2);
			reserved.Add(feature2.Tile1);
			reserved.Add(feature2.Tile2);
			ValueTuple<LayoutPosition, LayoutPosition> orderedTiles = this.Blueprint.GetOrderedTiles(feature, RoomType.Kitchen);
			ValueTuple<LayoutPosition, LayoutPosition> orderedTiles2 = this.Blueprint.GetOrderedTiles(feature2, RoomType.Dining);
			Orientation relativeOrientation = OrientationHelpers.GetRelativeOrientation(orderedTiles.Item1, orderedTiles.Item2);
			Orientation relativeOrientation2 = OrientationHelpers.GetRelativeOrientation(orderedTiles2.Item1, orderedTiles2.Item2);
			this.CreateCounterClockwiseBeltPath(config, orderedTiles.Item1, relativeOrientation, orderedTiles2.Item1, relativeOrientation2, 3);
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00025848 File Offset: 0x00023A48
		private void CreateCounterClockwiseBeltPath(ConveyorDecorator.DecorationsConfiguration config, LayoutPosition start, Orientation start_orientation, LayoutPosition end, Orientation end_orientation, int detour)
		{
			Bounds bounds = this.Blueprint.GetBounds();
			List<ValueTuple<LayoutPosition, Orientation>> list;
			BuildConveyorPath.BuildExteriorPath(start, start_orientation, end, end_orientation, bounds, detour, out list);
			bool flag = true;
			foreach (ValueTuple<LayoutPosition, Orientation> valueTuple in list)
			{
				base.NewPiece(flag ? config.Grabber : config.Belt, valueTuple.Item1, valueTuple.Item2);
				flag = false;
			}
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x000258D8 File Offset: 0x00023AD8
		private Orientation FindOpenAdjacentTileOrientation(LayoutPosition pos)
		{
			foreach (Orientation orientation in OrientationHelpers.All)
			{
				LayoutPosition layoutPosition = orientation;
				LayoutPosition layoutPosition2 = new LayoutPosition(pos.x + layoutPosition.x, pos.y + layoutPosition.y);
				Room room;
				if (!this.Blueprint.Tiles.TryGetValue(layoutPosition2, out room) || room.Type == RoomType.Garden || room.Type == RoomType.NoRoom)
				{
					return orientation;
				}
			}
			return Orientation.Null;
		}

		// Token: 0x020002D9 RID: 729
		[UsedImplicitly]
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060008F9 RID: 2297 RVA: 0x00025951 File Offset: 0x00023B51
			public IDecorator Decorator
			{
				get
				{
					return new ConveyorDecorator();
				}
			}

			// Token: 0x040007B4 RID: 1972
			public Appliance Grabber;

			// Token: 0x040007B5 RID: 1973
			public Appliance Belt;

			// Token: 0x040007B6 RID: 1974
			public Appliance ShedInputPlaceholder;

			// Token: 0x040007B7 RID: 1975
			public Appliance ShedOutputPlaceholder;
		}
	}
}
