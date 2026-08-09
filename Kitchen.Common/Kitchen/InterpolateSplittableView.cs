using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002CE RID: 718
	public class InterpolateSplittableView : SplittableItemView
	{
		// Token: 0x060008DD RID: 2269 RVA: 0x00024CF0 File Offset: 0x00022EF0
		protected override void UpdateData(SplittableItemView.ViewData data)
		{
			Vector3 vector = this.EmptyPosition.localPosition + (this.FullPosition.localPosition - this.EmptyPosition.localPosition) * (float)data.Remaining / (float)data.Total;
			Vector3 vector2 = this.EmptyPosition.localScale + (this.FullPosition.localScale - this.EmptyPosition.localScale) * (float)data.Remaining / (float)data.Total;
			this.Transform.localPosition = vector;
			this.Transform.localScale = vector2;
		}

		// Token: 0x0400079A RID: 1946
		[Header("Configuration")]
		[SerializeField]
		private Transform EmptyPosition;

		// Token: 0x0400079B RID: 1947
		[SerializeField]
		private Transform FullPosition;

		// Token: 0x0400079C RID: 1948
		[Header("References")]
		[SerializeField]
		private Transform Transform;
	}
}
