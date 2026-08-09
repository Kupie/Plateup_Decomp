using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000C3 RID: 195
	[CreateAssetMenu(fileName = "ModularUnlockPack", menuName = "Kitchen/Unlock/Unlock Pack/Modular", order = 3)]
	public class ModularUnlockPack : UnlockPack
	{
		// Token: 0x06000215 RID: 533 RVA: 0x000097D0 File Offset: 0x000079D0
		public override UnlockOptions GetOptions(HashSet<int> current_cards, UnlockRequest request, int skip_choices = 0)
		{
			List<Unlock> list = this.GetCardSet(request);
			list = list.Where((Unlock c) => !this.ShouldBlockCard(c, current_cards, request)).ToList<Unlock>();
			this.SortCards(ref list, current_cards, request);
			return this.GetOptions(list, current_cards, request, skip_choices);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00009848 File Offset: 0x00007A48
		protected virtual List<Unlock> GetCardSet(UnlockRequest request)
		{
			List<Unlock> list = new List<Unlock>();
			foreach (IUnlockSet unlockSet in this.Sets)
			{
				list.AddRange(unlockSet.GetCardSet(request));
			}
			return list.OrderBy((Unlock u) => u.ID).ToList<Unlock>();
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000098D4 File Offset: 0x00007AD4
		protected virtual bool ShouldBlockCard(Unlock candidate, HashSet<int> current_cards, UnlockRequest request)
		{
			using (List<IUnlockFilter>.Enumerator enumerator = this.Filter.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.ShouldBlockCard(candidate, current_cards, request))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00009930 File Offset: 0x00007B30
		protected virtual void SortCards(ref List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request)
		{
			foreach (IUnlockSorter unlockSorter in this.Sorters)
			{
				unlockSorter.SortCards(ref candidates, current_cards, request);
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00009984 File Offset: 0x00007B84
		protected virtual UnlockOptions GetOptions(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request, int skip_choices)
		{
			foreach (ConditionalOptions conditionalOptions in this.ConditionalOptions)
			{
				if (conditionalOptions.Condition != null && conditionalOptions.Condition.ShouldProvide(candidates, current_cards, request))
				{
					UnlockOptions options = conditionalOptions.Selector.GetOptions(candidates, current_cards, request, skip_choices);
					if (options.Unlock1 != null)
					{
						return options;
					}
				}
			}
			return default(UnlockOptions);
		}

		// Token: 0x040003D4 RID: 980
		public List<IUnlockSet> Sets = new List<IUnlockSet>();

		// Token: 0x040003D5 RID: 981
		public List<IUnlockFilter> Filter = new List<IUnlockFilter>();

		// Token: 0x040003D6 RID: 982
		public List<IUnlockSorter> Sorters = new List<IUnlockSorter>();

		// Token: 0x040003D7 RID: 983
		public List<ConditionalOptions> ConditionalOptions = new List<ConditionalOptions>();
	}
}
