using System;
using Kitchen.Layouts.Features;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000031 RID: 49
	[Node.CreateNodeMenuAttribute("Source/New From Design")]
	public class NewFromDesign : LayoutModule
	{
		// Token: 0x060000AB RID: 171 RVA: 0x00005324 File Offset: 0x00003524
		public override void ActOn(LayoutBlueprint blueprint)
		{
			blueprint.Features.Clear();
			blueprint.Tiles.Clear();
			for (int i = 0; i < this.Design.Rooms.GetLength(0); i++)
			{
				for (int j = 0; j < this.Design.Rooms.GetLength(1); j++)
				{
					LayoutDesign.DesignRoom designRoom = this.Design.Rooms[i, j];
					LayoutDesign.ColorRoom colorRoom = this.Design.RoomSet[designRoom.Room];
					blueprint[i, j] = colorRoom.Room;
					if (designRoom.HasBottomFeature)
					{
						blueprint.Features.Add(new Feature(new LayoutPosition(i, j), new LayoutPosition(i, j + 1), this.Design.FeatureSet[designRoom.BottomFeature].Feature));
					}
					if (designRoom.HasRightFeature)
					{
						blueprint.Features.Add(new Feature(new LayoutPosition(i, j), new LayoutPosition(i + 1, j), this.Design.FeatureSet[designRoom.RightFeature].Feature));
					}
				}
			}
		}

		// Token: 0x0400006F RID: 111
		public LayoutDesign Design;
	}
}
