using System;
using System.Collections.Generic;

namespace Kitchen.Layouts
{
	// Token: 0x0200000D RID: 13
	public static class LayoutHelpers
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00002EE8 File Offset: 0x000010E8
		public static bool IsInside(RoomType type, bool allow_garden = false)
		{
			bool flag;
			if (type != RoomType.NoRoom)
			{
				if (type != RoomType.Garden)
				{
					flag = type != RoomType.FrontEntrance;
				}
				else
				{
					flag = allow_garden;
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002F14 File Offset: 0x00001114
		public static bool IsOutsidePlayable(RoomType type)
		{
			return type == RoomType.NoRoom;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002F2B File Offset: 0x0000112B
		public static bool IsInside(Room room)
		{
			return LayoutHelpers.IsInside(room.Type, false);
		}

		// Token: 0x0400002B RID: 43
		public static readonly List<LayoutPosition> Directions = new List<LayoutPosition>
		{
			new LayoutPosition(0, 1),
			new LayoutPosition(0, -1),
			new LayoutPosition(-1, 0),
			new LayoutPosition(1, 0)
		};

		// Token: 0x0400002C RID: 44
		public static readonly List<LayoutPosition> Diagonals = new List<LayoutPosition>
		{
			new LayoutPosition(1, 1),
			new LayoutPosition(-1, 1),
			new LayoutPosition(1, -1),
			new LayoutPosition(-1, -1)
		};

		// Token: 0x0400002D RID: 45
		public static readonly List<LayoutPosition> AllNearby = new List<LayoutPosition>
		{
			new LayoutPosition(1, 0),
			new LayoutPosition(0, 1),
			new LayoutPosition(-1, 0),
			new LayoutPosition(0, -1),
			new LayoutPosition(1, 1),
			new LayoutPosition(-1, 1),
			new LayoutPosition(1, -1),
			new LayoutPosition(-1, -1)
		};

		// Token: 0x0400002E RID: 46
		public static readonly List<LayoutPosition> AllNearbyRange2 = new List<LayoutPosition>
		{
			new LayoutPosition(-2, -2),
			new LayoutPosition(-1, -2),
			new LayoutPosition(0, -2),
			new LayoutPosition(1, -2),
			new LayoutPosition(2, -2),
			new LayoutPosition(-2, -1),
			new LayoutPosition(-1, -1),
			new LayoutPosition(0, -1),
			new LayoutPosition(1, -1),
			new LayoutPosition(2, -1),
			new LayoutPosition(-2, 0),
			new LayoutPosition(-1, 0),
			new LayoutPosition(1, 0),
			new LayoutPosition(2, 0),
			new LayoutPosition(-2, 1),
			new LayoutPosition(-1, 1),
			new LayoutPosition(0, 1),
			new LayoutPosition(1, 1),
			new LayoutPosition(2, 1),
			new LayoutPosition(-2, 2),
			new LayoutPosition(-1, 2),
			new LayoutPosition(0, 2),
			new LayoutPosition(1, 2),
			new LayoutPosition(2, 2)
		};
	}
}
