using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000D3 RID: 211
	[Serializable]
	public class UnlockSelectorMenuPhase : UnlockSelector
	{
		// Token: 0x06000237 RID: 567 RVA: 0x0000A18C File Offset: 0x0000838C
		public override UnlockOptions GetOptions(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request, int skip_choices)
		{
			if (this._Opt1s == null)
			{
				this._Opt1s = new List<Unlock>();
			}
			if (this._Opt2s == null)
			{
				this._Opt2s = new List<Unlock>();
			}
			this._Opt1s.Clear();
			this._Opt2s.Clear();
			foreach (Unlock unlock in candidates)
			{
				Dish dish = unlock as Dish;
				if (dish != null)
				{
					if (dish.ProvidesPhase(this.Phase1))
					{
						this._Opt1s.Add(unlock);
					}
					else if (dish.ProvidesPhase(this.Phase2))
					{
						this._Opt2s.Add(unlock);
					}
				}
			}
			return new UnlockOptions
			{
				Unlock1 = base.GetOffsetChoice(this._Opt1s, skip_choices),
				Unlock2 = base.GetOffsetChoice(this._Opt2s, skip_choices)
			};
		}

		// Token: 0x040003FB RID: 1019
		public MenuPhase Phase1;

		// Token: 0x040003FC RID: 1020
		public MenuPhase Phase2;

		// Token: 0x040003FD RID: 1021
		private List<Unlock> _Opt1s = new List<Unlock>();

		// Token: 0x040003FE RID: 1022
		private List<Unlock> _Opt2s = new List<Unlock>();
	}
}
