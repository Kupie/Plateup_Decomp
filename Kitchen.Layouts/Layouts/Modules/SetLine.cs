using System;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200002E RID: 46
	[Node.CreateNodeMenuAttribute("Set Line")]
	public class SetLine : LayoutModule
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00005000 File Offset: 0x00003200
		public override void ActOn(LayoutBlueprint blueprint)
		{
			Bounds bounds = blueprint.GetBounds();
			Room room = new Room(this.Type);
			if (this.IsRow)
			{
				int num = (int)bounds.max.x;
				while ((float)num >= bounds.min.x)
				{
					blueprint[num, this.Position] = room;
					num--;
				}
				return;
			}
			int num2 = (int)bounds.max.y;
			while ((float)num2 >= bounds.min.y)
			{
				blueprint[this.Position, num2] = room;
				num2--;
			}
		}

		// Token: 0x04000067 RID: 103
		public int Position;

		// Token: 0x04000068 RID: 104
		public bool IsRow;

		// Token: 0x04000069 RID: 105
		public RoomType Type;
	}
}
