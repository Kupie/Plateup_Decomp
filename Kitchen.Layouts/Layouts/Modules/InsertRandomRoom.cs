using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000027 RID: 39
	[Node.CreateNodeMenuAttribute("Insert Random Room")]
	public class InsertRandomRoom : LayoutModule
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000047E8 File Offset: 0x000029E8
		public override void ActOn(LayoutBlueprint blueprint)
		{
			if (blueprint.Tiles.Count == 0)
			{
				return;
			}
			List<LayoutPosition> list = blueprint.Tiles.Keys.OrderBy((LayoutPosition t) => t.x * 1000 + t.y).ToList<LayoutPosition>();
			LayoutPosition layoutPosition = list[global::UnityEngine.Random.Range(0, list.Count)];
			Room @new = Room.New;
			@new.Type = this.Type;
			blueprint[layoutPosition] = @new;
		}

		// Token: 0x0400005A RID: 90
		public RoomType Type;
	}
}
