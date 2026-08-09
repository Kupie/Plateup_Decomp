using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.DebugDrawing;
using Sirenix.Utilities;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200061E RID: 1566
	public abstract class ViewerElement<TData, TSubElement> : Element where TSubElement : Element
	{
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06001354 RID: 4948 RVA: 0x0004F4B5 File Offset: 0x0004D6B5
		public override Bounds BoundingBox
		{
			get
			{
				return this._Bounds;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x0004F4C0 File Offset: 0x0004D6C0
		public Vector2 CardSize
		{
			get
			{
				if (!this.CardElements.IsNullOrEmpty<TSubElement>())
				{
					return this.CardElements[0].BoundingBox.size * this.CardScale;
				}
				return default(Vector2);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06001356 RID: 4950 RVA: 0x0004F512 File Offset: 0x0004D712
		public Vector2 CardOuterSize
		{
			get
			{
				return this.CardSize * (1f + this.CardPadding);
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x0004F52C File Offset: 0x0004D72C
		public Vector2 TopLeftCard
		{
			get
			{
				return new Vector2(this.BoundingBox.center.x, this.BoundingBox.max.y) - new Vector2(this.CardOuterSize.x * (float)this.CardsPerRow / 2f, 0f) + new Vector2(this.CardOuterSize.x, -this.CardOuterSize.y) / 2f;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06001358 RID: 4952 RVA: 0x0004F5B8 File Offset: 0x0004D7B8
		public int CardsPerRow
		{
			get
			{
				return Mathf.Max(1, Mathf.FloorToInt(this.BoundingBox.size.x / this.CardOuterSize.x));
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x0004F5EF File Offset: 0x0004D7EF
		public int TotalRows
		{
			get
			{
				if (this.CardsPerRow != 0)
				{
					return Mathf.FloorToInt((float)(this.FilteredCards.Count / this.CardsPerRow));
				}
				return 0;
			}
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x0004F614 File Offset: 0x0004D814
		private void Update()
		{
			Vector3 vector = new Vector3(0f, (float)this.SelectionRow * this.CardOuterSize.y, 0.25f);
			this.Container.transform.localPosition = Vector3.Lerp(this.Container.transform.localPosition, vector, Time.unscaledDeltaTime * 10f);
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x0004F678 File Offset: 0x0004D878
		public void Initialise(Bounds bounds, List<TData> cards)
		{
			this._Bounds = bounds;
			this.DeckBounds = this._Bounds;
			foreach (TData tdata in cards)
			{
				TSubElement tsubElement = global::UnityEngine.Object.Instantiate<TSubElement>(this.Card, this.Container.transform, true);
				Transform transform = tsubElement.transform;
				transform.localPosition = Vector3.zero;
				transform.localScale = Vector3.one;
				transform.localRotation = Quaternion.identity;
				this.SetElementData(tsubElement, tdata);
				tsubElement.gameObject.SetActive(true);
				this.CardElements.Add(tsubElement);
			}
			if (this.UseDebugRendering)
			{
				base.transform.DrawBounds(this.BoundingBox, Color.red);
			}
			this.Filter();
		}

		// Token: 0x0600135C RID: 4956
		public abstract void SetElementData(TSubElement element, TData data);

		// Token: 0x0600135D RID: 4957 RVA: 0x000031ED File Offset: 0x000013ED
		public virtual bool ShouldShowCard(TSubElement card)
		{
			return true;
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0004F760 File Offset: 0x0004D960
		public virtual void Filter()
		{
			this.FilteredCards.Clear();
			foreach (TSubElement tsubElement in this.CardElements)
			{
				if (this.ShouldShowCard(tsubElement))
				{
					this.FilteredCards.Add(tsubElement);
				}
			}
			this.Relayout();
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0004F7D4 File Offset: 0x0004D9D4
		public void Relayout()
		{
			foreach (TSubElement tsubElement in this.CardElements)
			{
				tsubElement.gameObject.SetActive(this.FilteredCards.Contains(tsubElement));
			}
			Vector2 cardOuterSize = this.CardOuterSize;
			int cardsPerRow = this.CardsPerRow;
			Vector2 topLeftCard = this.TopLeftCard;
			for (int i = 0; i < this.FilteredCards.Count; i++)
			{
				int num = i % cardsPerRow;
				int num2 = i / cardsPerRow;
				this.FilteredCards[i].Position = topLeftCard + new Vector2((float)num * cardOuterSize.x, (float)num2 * -cardOuterSize.y);
			}
			this.AdvanceSelection(0);
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0004F8B8 File Offset: 0x0004DAB8
		public void AdvanceSelection(int offset)
		{
			this.SelectionRow = Mathf.Clamp(this.SelectionRow + offset, 0, this.TotalRows);
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x0004F8D4 File Offset: 0x0004DAD4
		public override bool HandleInteraction(InputState state)
		{
			if (state.MenuUp == ButtonState.Pressed)
			{
				this.AdvanceSelection(-1);
				return true;
			}
			if (state.MenuDown == ButtonState.Pressed)
			{
				this.AdvanceSelection(1);
				return true;
			}
			return false;
		}

		// Token: 0x0400105A RID: 4186
		private Bounds _Bounds;

		// Token: 0x0400105B RID: 4187
		private Bounds DeckBounds;

		// Token: 0x0400105C RID: 4188
		[Header("Configuration")]
		public float CardScale = 1f;

		// Token: 0x0400105D RID: 4189
		public float CardPadding = 0.1f;

		// Token: 0x0400105E RID: 4190
		public bool UseDebugRendering;

		// Token: 0x0400105F RID: 4191
		public Transform Container;

		// Token: 0x04001060 RID: 4192
		public TSubElement Card;

		// Token: 0x04001061 RID: 4193
		[Header("State")]
		public int SelectionRow;

		// Token: 0x04001062 RID: 4194
		public List<TSubElement> CardElements = new List<TSubElement>();

		// Token: 0x04001063 RID: 4195
		public List<TSubElement> FilteredCards = new List<TSubElement>();
	}
}
