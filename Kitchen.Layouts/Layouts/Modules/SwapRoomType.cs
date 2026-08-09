using System;
using System.Collections.Generic;
using System.Linq;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000036 RID: 54
	[Node.CreateNodeMenuAttribute("Swap Room Type")]
	public class SwapRoomType : LayoutModule
	{
		// Token: 0x060000BB RID: 187 RVA: 0x00005A3C File Offset: 0x00003C3C
		public override void ActOn(LayoutBlueprint blueprint)
		{
			Room room = blueprint[this.X, this.Y];
			Room room2 = new Room(this.Type);
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in blueprint.Tiles.ToList<KeyValuePair<LayoutPosition, Room>>())
			{
				if (keyValuePair.Value.ID == room.ID)
				{
					blueprint[keyValuePair.Key] = room2;
				}
			}
		}

		// Token: 0x0400007D RID: 125
		public int X;

		// Token: 0x0400007E RID: 126
		public int Y;

		// Token: 0x0400007F RID: 127
		public RoomType Type;
	}
}
