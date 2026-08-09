using System;
using System.Collections.Generic;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000D9 RID: 217
	[CreateAssetMenu(fileName = "AssetDirectory", menuName = "Kitchen/Asset Directory", order = 1)]
	public class AssetDirectory : KitchenObject
	{
		// Token: 0x04000204 RID: 516
		public Dictionary<ViewType, GameObject> ViewPrefabs;

		// Token: 0x04000205 RID: 517
		public LayoutProfile GenericLayoutProfile;
	}
}
