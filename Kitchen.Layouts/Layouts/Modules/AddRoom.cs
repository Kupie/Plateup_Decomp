using System;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000017 RID: 23
	[Node.CreateNodeMenuAttribute("Add Room")]
	public class AddRoom : LayoutModule
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00003AB4 File Offset: 0x00001CB4
		public override void ActOn(LayoutBlueprint blueprint)
		{
			Room room = new Room(this.Type);
			for (int i = this.Y; i < this.Y + this.Height; i++)
			{
				for (int j = this.X; j < this.X + this.Width; j++)
				{
					blueprint[j, i] = room;
				}
			}
		}

		// Token: 0x0400003E RID: 62
		public int X;

		// Token: 0x0400003F RID: 63
		public int Y;

		// Token: 0x04000040 RID: 64
		public int Height;

		// Token: 0x04000041 RID: 65
		public int Width;

		// Token: 0x04000042 RID: 66
		public RoomType Type;
	}
}
