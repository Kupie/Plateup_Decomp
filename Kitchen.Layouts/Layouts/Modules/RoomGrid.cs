using System;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000033 RID: 51
	[Node.CreateNodeMenuAttribute("Source/New Room Grid")]
	public class RoomGrid : LayoutModule
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00005588 File Offset: 0x00003788
		protected override LayoutBlueprint Generate()
		{
			LayoutBlueprint @new = LayoutBlueprint.New;
			this.ActOn(@new);
			return @new;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000055A4 File Offset: 0x000037A4
		public override void ActOn(LayoutBlueprint blueprint)
		{
			blueprint.Features.Clear();
			blueprint.Tiles.Clear();
			Room room = default(Room);
			if (this.SetType)
			{
				room = new Room(this.Type);
			}
			for (int i = 0; i < this.Width; i++)
			{
				for (int j = 0; j < this.Height; j++)
				{
					if (this.SetType)
					{
						blueprint[i, j] = room;
					}
					else
					{
						blueprint[i, j] = Room.New;
					}
				}
			}
		}

		// Token: 0x04000072 RID: 114
		public int Width;

		// Token: 0x04000073 RID: 115
		public int Height;

		// Token: 0x04000074 RID: 116
		public RoomType Type;

		// Token: 0x04000075 RID: 117
		public bool SetType;
	}
}
