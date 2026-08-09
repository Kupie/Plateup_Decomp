using System;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000029 RID: 41
	[Node.CreateNodeMenuAttribute("Merge Rooms By Type")]
	public class MergeRoomsByType : LayoutModule
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00004934 File Offset: 0x00002B34
		public override void ActOn(LayoutBlueprint blueprint)
		{
			foreach (Room room in blueprint.Rooms())
			{
				foreach (Room room2 in blueprint.AdjacentRooms(room))
				{
					if (room2.Type == room.Type)
					{
						blueprint.SetRoom(room2, room);
					}
				}
			}
		}
	}
}
