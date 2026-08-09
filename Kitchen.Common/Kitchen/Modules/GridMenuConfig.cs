using System;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000626 RID: 1574
	public abstract class GridMenuConfig : KitchenObject
	{
		// Token: 0x06001383 RID: 4995
		public abstract GridMenu Instantiate(Transform container, int player, bool has_back);

		// Token: 0x04001074 RID: 4212
		public Texture2D Icon;
	}
}
