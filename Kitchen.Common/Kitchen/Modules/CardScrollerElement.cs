using System;
using System.Collections.Generic;
using Controllers;
using KitchenData;
using Sirenix.Utilities;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005EB RID: 1515
	public class CardScrollerElement : Element
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x0004B0DF File Offset: 0x000492DF
		public override Bounds BoundingBox
		{
			get
			{
				return this.Card.BoundingBox;
			}
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x0004B0EC File Offset: 0x000492EC
		private void MoveLeft()
		{
			this.SetIndex(this.Index - 1);
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x0004B0FC File Offset: 0x000492FC
		private void MoveRight()
		{
			this.SetIndex(this.Index + 1);
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x0004B10C File Offset: 0x0004930C
		public void SetCardList(List<ICard> cards)
		{
			this.Cards = cards;
			foreach (UnlockCardElement unlockCardElement in this.CardBank)
			{
				unlockCardElement.Destroy();
			}
			Vector3 vector = Vector3.zero;
			foreach (ICard card in cards)
			{
				UnlockCardElement unlockCardElement2 = global::UnityEngine.Object.Instantiate<UnlockCardElement>(this.Card, this.Container.transform, true);
				vector = (unlockCardElement2.transform.localPosition = vector + this.CardViewOffsetChange);
				unlockCardElement2.transform.localScale = Vector3.one;
				unlockCardElement2.transform.localRotation = Quaternion.identity;
				unlockCardElement2.SetUnlock(card);
				this.CardBank.Add(unlockCardElement2);
			}
			this.SetIndex(0);
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x0004B210 File Offset: 0x00049410
		private void SetIndex(int index)
		{
			if (this.Cards.IsNullOrEmpty<ICard>())
			{
				return;
			}
			this.Index = MathsHelpers.Wrap(index, 0, this.Cards.Count - 1);
			this.Card.SetUnlock(this.Cards[this.Index]);
			Vector3 vector = Vector3.zero;
			for (int i = 0; i < this.CardBank.Count; i++)
			{
				this.CardBank[i].transform.localPosition = ((i == this.Index) ? new Vector3(0.5f, 0f, 0f) : Vector3.zero) + (vector += this.CardViewOffsetChange);
			}
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x0004B2CA File Offset: 0x000494CA
		public override bool HandleInteraction(InputState state)
		{
			if (state.MenuDown == ButtonState.Pressed)
			{
				this.SetIndex(this.Index - 1);
				return true;
			}
			if (state.MenuUp == ButtonState.Pressed)
			{
				this.SetIndex(this.Index + 1);
				return true;
			}
			return false;
		}

		// Token: 0x04000F80 RID: 3968
		public UnlockCardElement Card;

		// Token: 0x04000F81 RID: 3969
		public List<UnlockCardElement> CardBank = new List<UnlockCardElement>();

		// Token: 0x04000F82 RID: 3970
		public Vector3 CardViewOffsetChange;

		// Token: 0x04000F83 RID: 3971
		public GameObject Container;

		// Token: 0x04000F84 RID: 3972
		private List<ICard> Cards;

		// Token: 0x04000F85 RID: 3973
		private int Index;
	}
}
