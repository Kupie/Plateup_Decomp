using System;
using System.Linq;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000018 RID: 24
	[Node.CreateNodeMenuAttribute("Create Room By Joins")]
	public class CreateRoomByJoins : LayoutModule
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00003B1C File Offset: 0x00001D1C
		public override void ActOn(LayoutBlueprint blueprint)
		{
			Room room = blueprint[this.StartX, this.StartY];
			room.Type = this.Type;
			blueprint.SetRoom(room, room);
			int i = 0;
			while (i < this.Joins)
			{
				Room[] array = (from e in blueprint.AdjacentRooms(room)
					where e.Type == RoomType.Unassigned
					select e).ToArray<Room>();
				if (array.Length == 0)
				{
					if (this.Required)
					{
						throw new ModuleException("CreateRoomByJoins: Not enough rooms to join");
					}
					return;
				}
				else
				{
					Room room2 = array[global::UnityEngine.Random.Range(0, array.Length)];
					blueprint.SetRoom(room2, room);
					i++;
				}
			}
		}

		// Token: 0x04000043 RID: 67
		public int StartX;

		// Token: 0x04000044 RID: 68
		public int StartY;

		// Token: 0x04000045 RID: 69
		public int Joins;

		// Token: 0x04000046 RID: 70
		public RoomType Type;

		// Token: 0x04000047 RID: 71
		public bool Required;
	}
}
