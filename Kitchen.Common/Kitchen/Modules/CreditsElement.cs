using System;
using System.Collections.Generic;
using Kitchen.Modules.Data;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005F3 RID: 1523
	public class CreditsElement : LabelElement
	{
		// Token: 0x06001274 RID: 4724 RVA: 0x0004BFDC File Offset: 0x0004A1DC
		public override void Initialise()
		{
			base.Initialise();
			float num = (float)this.Credits.Count * this.ZOffset;
			foreach (GameCredit gameCredit in this.Credits)
			{
				UnlockCardElement unlockCardElement = base.Add<UnlockCardElement>();
				this.SetCardDetail(unlockCardElement, gameCredit);
				Transform transform = unlockCardElement.transform;
				transform.parent = this.CardContainer;
				transform.localRotation = Quaternion.Euler(0f, 0f, (float)global::UnityEngine.Random.Range(-5, 5));
				transform.localPosition = new Vector3(0f, 0f, num -= this.ZOffset);
				this.UnlockCards.Add(unlockCardElement);
			}
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x0004C0AC File Offset: 0x0004A2AC
		public void MoveNextCard()
		{
			if (this.CurrentlyMovingCard != null)
			{
				this.CurrentlyMovingCard.transform.parent = this.CardContainer;
			}
			if (this.CreditIndex >= this.UnlockCards.Count)
			{
				this.CreditAnimator.Play("MoveCardReverse", 0, 0f);
				this.CreditAnimator.Update(0.01f);
				return;
			}
			if (this.CreditIndex < 0)
			{
				this.CreditIndex = 0;
			}
			this.CreditAnimator.Play("MoveCard", 0, 0f);
			this.CreditAnimator.Update(0.01f);
			List<UnlockCardElement> unlockCards = this.UnlockCards;
			int creditIndex = this.CreditIndex;
			this.CreditIndex = creditIndex + 1;
			this.CurrentlyMovingCard = unlockCards[creditIndex];
			Transform transform = this.CurrentlyMovingCard.transform;
			transform.parent = this.MovingCardContainer;
			Vector3 localPosition = transform.localPosition;
			localPosition.z = (float)this.Credits.Count * this.ZOffset + (float)this.CreditIndex * this.ZOffset;
			transform.localPosition = localPosition;
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x0004C1BC File Offset: 0x0004A3BC
		public void MoveNextCardReverse()
		{
			if (this.CurrentlyMovingCard != null)
			{
				Transform transform = this.CurrentlyMovingCard.transform;
				transform.parent = this.CardContainer;
				Vector3 localPosition = transform.localPosition;
				localPosition.z = (float)this.Credits.Count * this.ZOffset - (float)this.CreditIndex * this.ZOffset;
				transform.localPosition = localPosition;
			}
			if (this.CreditIndex < 0)
			{
				this.CreditAnimator.Play("MoveCard", 0, 0f);
				this.CreditAnimator.Update(0.01f);
				return;
			}
			if (this.CreditIndex >= this.UnlockCards.Count)
			{
				this.CreditIndex = this.UnlockCards.Count - 1;
			}
			this.CreditAnimator.Play("MoveCardReverse", 0, 0f);
			this.CreditAnimator.Update(0.01f);
			List<UnlockCardElement> unlockCards = this.UnlockCards;
			int creditIndex = this.CreditIndex;
			this.CreditIndex = creditIndex - 1;
			this.CurrentlyMovingCard = unlockCards[creditIndex];
			this.CurrentlyMovingCard.transform.parent = this.MovingCardContainer;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x0004C2D8 File Offset: 0x0004A4D8
		private void SetCardDetail(UnlockCardElement card, GameCredit credit)
		{
			card.SetText("<sprite name=\"" + credit.Icon + "\">", "<align=left>" + credit.FirstName + "\n" + credit.SecondName, "<align=center>" + credit.Title + "</align>", "<align=center>" + credit.Affiliation + "</align>", credit.Colour);
		}

		// Token: 0x04000FA1 RID: 4001
		public List<GameCredit> Credits = new List<GameCredit>();

		// Token: 0x04000FA2 RID: 4002
		public int CreditIndex;

		// Token: 0x04000FA3 RID: 4003
		public float ZOffset = -0.15f;

		// Token: 0x04000FA4 RID: 4004
		public Animator CreditAnimator;

		// Token: 0x04000FA5 RID: 4005
		public Transform CardContainer;

		// Token: 0x04000FA6 RID: 4006
		public Transform MovingCardContainer;

		// Token: 0x04000FA7 RID: 4007
		public UnlockCardElement CurrentlyMovingCard;

		// Token: 0x04000FA8 RID: 4008
		private List<UnlockCardElement> UnlockCards = new List<UnlockCardElement>();
	}
}
