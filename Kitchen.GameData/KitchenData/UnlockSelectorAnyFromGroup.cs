using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000D0 RID: 208
	[Serializable]
	public class UnlockSelectorAnyFromGroup : UnlockSelector
	{
		// Token: 0x0600022F RID: 559 RVA: 0x00009E90 File Offset: 0x00008090
		public override UnlockOptions GetOptions(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request, int skip_choices)
		{
			if (this._Opts == null)
			{
				this._Opts = new List<Unlock>();
			}
			this._Opts.Clear();
			foreach (Unlock unlock in candidates)
			{
				if (this.Groups.Contains(unlock.UnlockGroup))
				{
					this._Opts.Add(unlock);
				}
			}
			return new UnlockOptions
			{
				Unlock1 = base.GetOffsetChoice(this._Opts, skip_choices * 2),
				Unlock2 = base.GetOffsetChoice(this._Opts, skip_choices * 2 + 1)
			};
		}

		// Token: 0x040003F5 RID: 1013
		public List<UnlockGroup> Groups = new List<UnlockGroup>();

		// Token: 0x040003F6 RID: 1014
		private List<Unlock> _Opts = new List<Unlock>();
	}
}
