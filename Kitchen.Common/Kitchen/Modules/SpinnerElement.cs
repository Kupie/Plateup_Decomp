using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200061A RID: 1562
	public class SpinnerElement : Element
	{
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x00002676 File Offset: 0x00000876
		public override bool IsSelectable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0004F1D4 File Offset: 0x0004D3D4
		private void OnEnable()
		{
			if (this.Spinner != null)
			{
				this.SpriteRendererTransform = this.Spinner.GetComponent<RectTransform>();
			}
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x0004F1F5 File Offset: 0x0004D3F5
		public SpinnerElement SetSize(float width, float height)
		{
			if (this.SpriteRendererTransform != null)
			{
				this.SpriteRendererTransform.sizeDelta = new Vector2(width, height - 0.05f);
			}
			return this;
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x0004F220 File Offset: 0x0004D420
		public override Bounds BoundingBox
		{
			get
			{
				if (this.SpriteRendererTransform == null)
				{
					return default(Bounds);
				}
				Vector2 sizeDelta = this.SpriteRendererTransform.sizeDelta;
				return new Bounds(base.transform.localPosition, new Vector3(sizeDelta.x, sizeDelta.y, 0f));
			}
		}

		// Token: 0x0400104F RID: 4175
		[Header("Configuration")]
		[SerializeField]
		protected SpriteRenderer Spinner;

		// Token: 0x04001050 RID: 4176
		[Header("State")]
		private RectTransform SpriteRendererTransform;
	}
}
