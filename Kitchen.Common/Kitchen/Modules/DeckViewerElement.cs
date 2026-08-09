using System;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005F8 RID: 1528
	public class DeckViewerElement : ViewerElement<ICard, UnlockCardElement>
	{
		// Token: 0x0600127B RID: 4731 RVA: 0x0004C420 File Offset: 0x0004A620
		public override void SetElementData(UnlockCardElement element, ICard data)
		{
			element.SetUnlock(data);
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x0004C42C File Offset: 0x0004A62C
		public override bool ShouldShowCard(UnlockCardElement card)
		{
			if (card == null || card.CurrentCard == null)
			{
				return false;
			}
			if (!this.FilterCardType.Accepts(card.CurrentCard.CardType))
			{
				return false;
			}
			Unlock unlock = card.CurrentCard as Unlock;
			return unlock == null || this.FilterCardGroup.Accepts(unlock.UnlockGroup);
		}

		// Token: 0x04000FBA RID: 4026
		[Header("State")]
		public DeckCardTypeFilter FilterCardType;

		// Token: 0x04000FBB RID: 4027
		public DeckGroupFilter FilterCardGroup;
	}
}
