using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200062A RID: 1578
	public interface IGridItem
	{
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600138B RID: 5003
		int SnapshotKey { get; }

		// Token: 0x0600138C RID: 5004
		Texture2D GetSnapshot();
	}
}
