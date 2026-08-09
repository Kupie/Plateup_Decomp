using System;
using System.Collections.Generic;
using System.Linq;
using Controllers;

namespace KitchenData
{
	// Token: 0x020000D2 RID: 210
	[Serializable]
	public class UnlockSelectorGroupChoice : UnlockSelector
	{
		// Token: 0x06000233 RID: 563 RVA: 0x00009FA8 File Offset: 0x000081A8
		public override UnlockOptions GetOptions(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request, int skip_choices)
		{
			UnlockGroup unlockGroup = this.Group1;
			UnlockGroup unlockGroup2 = this.Group2;
			if (candidates.All((Unlock c) => c.UnlockGroup != this.Group1))
			{
				unlockGroup = this.Group2;
			}
			else if (candidates.All((Unlock c) => c.UnlockGroup != this.Group2))
			{
				unlockGroup2 = this.Group1;
			}
			if (unlockGroup == unlockGroup2)
			{
				ListHelpers.Reset<Unlock>(ref this._Opt1s);
				foreach (Unlock unlock in candidates)
				{
					if (unlock.UnlockGroup == unlockGroup)
					{
						this._Opt1s.Add(unlock);
					}
				}
				return new UnlockOptions
				{
					Unlock1 = base.GetOffsetChoice(this._Opt1s, skip_choices * 2),
					Unlock2 = base.GetOffsetChoice(this._Opt1s, skip_choices * 2 + 1)
				};
			}
			ListHelpers.Reset<Unlock>(ref this._Opt1s);
			ListHelpers.Reset<Unlock>(ref this._Opt2s);
			foreach (Unlock unlock2 in candidates)
			{
				if (unlock2.UnlockGroup == unlockGroup)
				{
					this._Opt1s.Add(unlock2);
				}
				else if (unlock2.UnlockGroup == unlockGroup2)
				{
					this._Opt2s.Add(unlock2);
				}
			}
			return new UnlockOptions
			{
				Unlock1 = base.GetOffsetChoice(this._Opt1s, skip_choices),
				Unlock2 = base.GetOffsetChoice(this._Opt2s, skip_choices)
			};
		}

		// Token: 0x040003F7 RID: 1015
		public UnlockGroup Group1;

		// Token: 0x040003F8 RID: 1016
		public UnlockGroup Group2;

		// Token: 0x040003F9 RID: 1017
		private List<Unlock> _Opt1s = new List<Unlock>();

		// Token: 0x040003FA RID: 1018
		private List<Unlock> _Opt2s = new List<Unlock>();
	}
}
