using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000C1 RID: 193
	[CreateAssetMenu(fileName = "CompositeUnlockPack", menuName = "Kitchen/Unlock/Unlock Pack/Composite", order = 3)]
	public class CompositeUnlockPack : UnlockPack
	{
		// Token: 0x06000213 RID: 531 RVA: 0x00009748 File Offset: 0x00007948
		public override UnlockOptions GetOptions(HashSet<int> current_cards, UnlockRequest request, int skip_choices = 0)
		{
			foreach (UnlockPack unlockPack in this.Packs)
			{
				UnlockOptions options = unlockPack.GetOptions(current_cards, request, skip_choices);
				if (options.Unlock1 != null)
				{
					return options;
				}
			}
			return default(UnlockOptions);
		}

		// Token: 0x040003D1 RID: 977
		public List<UnlockPack> Packs = new List<UnlockPack>();
	}
}
