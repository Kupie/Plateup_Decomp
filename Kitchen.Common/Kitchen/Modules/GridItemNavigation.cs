using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200062B RID: 1579
	[Serializable]
	public struct GridItemNavigation : IGridItem
	{
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00002676 File Offset: 0x00000876
		public int SnapshotKey
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x000500D2 File Offset: 0x0004E2D2
		public Texture2D GetSnapshot()
		{
			return this.Config.Icon;
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x000500E0 File Offset: 0x0004E2E0
		public static implicit operator GridItemNavigation(GridMenuConfig config)
		{
			return new GridItemNavigation
			{
				Config = config
			};
		}

		// Token: 0x0400107A RID: 4218
		public GridMenuConfig Config;
	}
}
