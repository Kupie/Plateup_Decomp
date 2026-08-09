using System;
using System.Collections.Generic;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200002B RID: 43
	[Node.CreateNodeMenuAttribute("Pad With Room")]
	public class PadWithRoom : LayoutModule
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00004B64 File Offset: 0x00002D64
		public override void ActOn(LayoutBlueprint blueprint)
		{
			Dictionary<LayoutPosition, Room> dictionary = new Dictionary<LayoutPosition, Room>();
			Bounds bounds = blueprint.GetBounds();
			bounds.Expand(0.1f);
			Room room = new Room(this.Type);
			for (int i = (int)bounds.min.x - this.Left; i <= (int)bounds.max.x + this.Right; i++)
			{
				for (int j = (int)bounds.min.y - this.Below; j <= (int)bounds.max.y + this.Above; j++)
				{
					if (bounds.Contains(new Vector3((float)i, (float)j, 0f)))
					{
						dictionary[new LayoutPosition(i, j)] = blueprint[i, j];
					}
					else
					{
						dictionary[new LayoutPosition(i, j)] = room;
					}
				}
			}
			blueprint.Tiles = dictionary;
		}

		// Token: 0x0400005E RID: 94
		public RoomType Type;

		// Token: 0x0400005F RID: 95
		public int Above;

		// Token: 0x04000060 RID: 96
		public int Left;

		// Token: 0x04000061 RID: 97
		public int Right;

		// Token: 0x04000062 RID: 98
		public int Below;
	}
}
