using System;
using System.Linq;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000013 RID: 19
	[Node.CreateNodeMenuAttribute("Conditions/Door Pair")]
	public class RequireDoorPair : LayoutCondition
	{
		// Token: 0x06000064 RID: 100 RVA: 0x00003898 File Offset: 0x00001A98
		protected override bool Test(LayoutBlueprint blueprint)
		{
			foreach (Room room in blueprint.Rooms())
			{
				if (room.Type == this.Room1 && !blueprint.AdjacentRooms(room).Any((Room r) => r.Type == this.Room2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000038 RID: 56
		public RoomType Room1;

		// Token: 0x04000039 RID: 57
		public RoomType Room2;
	}
}
