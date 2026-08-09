using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000EA RID: 234
	[CreateAssetMenu(fileName = "Unlock Card", menuName = "Kitchen/Unlock/Card", order = 0)]
	public class UnlockCard : Unlock
	{
		// Token: 0x04000451 RID: 1105
		public List<UnlockEffect> Effects = new List<UnlockEffect>();
	}
}
