using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002D0 RID: 720
	public class PositionSplittableView : SplittableItemView
	{
		// Token: 0x060008E1 RID: 2273 RVA: 0x00024DFC File Offset: 0x00022FFC
		protected override void UpdateData(SplittableItemView.ViewData data)
		{
			Vector3 vector = this.EmptyPosition + (this.FullPosition - this.EmptyPosition) * (float)data.Remaining / (float)data.Total;
			foreach (GameObject gameObject in this.Objects)
			{
				gameObject.transform.localPosition = vector;
			}
		}

		// Token: 0x0400079E RID: 1950
		[Header("Configuration")]
		[SerializeField]
		private Vector3 EmptyPosition;

		// Token: 0x0400079F RID: 1951
		[SerializeField]
		private Vector3 FullPosition;

		// Token: 0x040007A0 RID: 1952
		[SerializeField]
		[Header("References")]
		private List<GameObject> Objects;
	}
}
