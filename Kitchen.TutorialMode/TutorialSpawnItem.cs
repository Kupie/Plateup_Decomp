using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000024 RID: 36
	public class TutorialSpawnItem : TutorialAction
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00005636 File Offset: 0x00003836
		public TutorialSpawnItem(int group, Vector3 position)
		{
			this.ItemGroup = group;
			this.Position = position;
		}

		// Token: 0x04000049 RID: 73
		public int ItemGroup;

		// Token: 0x0400004A RID: 74
		public Vector3 Position;
	}
}
