using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000012 RID: 18
	[Node.CreateNodeMenuAttribute("Conditions/Accessible")]
	public class RequireAccessible : LayoutCondition
	{
		// Token: 0x06000061 RID: 97 RVA: 0x00003604 File Offset: 0x00001804
		protected override bool Test(LayoutBlueprint blueprint)
		{
			RequireAccessible.<>c__DisplayClass1_0 CS$<>8__locals1 = new RequireAccessible.<>c__DisplayClass1_0();
			CS$<>8__locals1.blueprint = blueprint;
			CS$<>8__locals1.<>4__this = this;
			List<Feature> list = CS$<>8__locals1.blueprint.Features.Where((Feature f) => f.Type == FeatureType.FrontDoor && (CS$<>8__locals1.blueprint[f.Tile1].Type == RoomType.NoRoom || CS$<>8__locals1.blueprint[f.Tile2].Type == RoomType.NoRoom)).ToList<Feature>();
			if (!list.Any<Feature>())
			{
				throw new LayoutFailureException("No front door");
			}
			CS$<>8__locals1.accessible_rooms = new HashSet<Room>();
			foreach (Feature feature in list)
			{
				if (CS$<>8__locals1.blueprint[feature.Tile1].Type != RoomType.NoRoom)
				{
					CS$<>8__locals1.<Test>g__process|1(CS$<>8__locals1.blueprint[feature.Tile1]);
				}
				if (CS$<>8__locals1.blueprint[feature.Tile2].Type != RoomType.NoRoom)
				{
					CS$<>8__locals1.<Test>g__process|1(CS$<>8__locals1.blueprint[feature.Tile2]);
				}
			}
			foreach (Room room in CS$<>8__locals1.blueprint.Rooms())
			{
				if (room.Type != RoomType.NoRoom && (this.AllowGardens || room.Type != RoomType.Garden))
				{
					if (!CS$<>8__locals1.accessible_rooms.Contains(room))
					{
						throw new LayoutFailureException(string.Format("Unable to find path to {0} ({1})", room.Type, room.ID));
					}
					if (this.IsDisjoint(CS$<>8__locals1.blueprint.TilesOfRoom(room)))
					{
						throw new LayoutFailureException(string.Format("Room {0} ({1}) is disjoint", room.Type, room.ID));
					}
				}
			}
			return true;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000037D8 File Offset: 0x000019D8
		private bool IsDisjoint(HashSet<LayoutPosition> tiles)
		{
			if (tiles.Count == 0)
			{
				return false;
			}
			HashSet<LayoutPosition> hashSet = new HashSet<LayoutPosition>();
			Stack<LayoutPosition> stack = new Stack<LayoutPosition>();
			stack.Push(tiles.First<LayoutPosition>());
			while (stack.Count != 0)
			{
				LayoutPosition layoutPosition = stack.Pop();
				foreach (LayoutPosition layoutPosition2 in LayoutHelpers.Directions)
				{
					LayoutPosition layoutPosition3 = layoutPosition + layoutPosition2;
					if (tiles.Contains(layoutPosition3) && hashSet.Add(layoutPosition3))
					{
						stack.Push(layoutPosition3);
					}
				}
			}
			return hashSet.Count != tiles.Count;
		}

		// Token: 0x04000037 RID: 55
		public bool AllowGardens;
	}
}
