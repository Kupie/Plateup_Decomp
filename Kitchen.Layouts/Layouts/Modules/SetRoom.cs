using System;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200002F RID: 47
	[Node.CreateNodeMenuAttribute("Set Room")]
	public class SetRoom : LayoutModule
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x00005096 File Offset: 0x00003296
		public override void ActOn(LayoutBlueprint blueprint)
		{
			blueprint[this.X, this.Y] = new Room(this.Type);
		}

		// Token: 0x0400006A RID: 106
		public int X;

		// Token: 0x0400006B RID: 107
		public int Y;

		// Token: 0x0400006C RID: 108
		public RoomType Type;
	}
}
