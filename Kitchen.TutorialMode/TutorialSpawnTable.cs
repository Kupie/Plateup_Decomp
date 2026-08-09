using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000021 RID: 33
	public class TutorialSpawnTable : TutorialAction
	{
		// Token: 0x0600007B RID: 123 RVA: 0x000055D9 File Offset: 0x000037D9
		public TutorialSpawnTable(Vector3 pos, Vector3 facing)
		{
			this.Position = pos;
			this.Facing = facing;
		}

		// Token: 0x04000040 RID: 64
		public Vector3 Position;

		// Token: 0x04000041 RID: 65
		public Vector3 Facing;
	}
}
