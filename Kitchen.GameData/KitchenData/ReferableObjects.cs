using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200002C RID: 44
	public struct ReferableObjects
	{
		// Token: 0x04000108 RID: 264
		public int Menu;

		// Token: 0x04000109 RID: 265
		public int DefaultCustomers;

		// Token: 0x0400010A RID: 266
		public LayoutGraph FranchiseLayout;

		// Token: 0x0400010B RID: 267
		public Appliance DefaultProvider;

		// Token: 0x0400010C RID: 268
		public Dictionary<SoundEvent, IAudioAsset> Clips;

		// Token: 0x0400010D RID: 269
		public GameObject CosmeticHatSnapshotPrefab;

		// Token: 0x0400010E RID: 270
		public GameObject CosmeticBodySnapshotPrefab;

		// Token: 0x0400010F RID: 271
		public Texture2D BackIcon;

		// Token: 0x04000110 RID: 272
		public Process ChopProcess;

		// Token: 0x04000111 RID: 273
		public Item OverchopResult;
	}
}
