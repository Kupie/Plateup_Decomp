using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002CF RID: 719
	public class ObjectsSplittableView : SplittableItemView
	{
		// Token: 0x060008DF RID: 2271 RVA: 0x00024DA8 File Offset: 0x00022FA8
		protected override void UpdateData(SplittableItemView.ViewData data)
		{
			if (data.Total == 0)
			{
				data.Remaining = 999;
			}
			for (int i = 0; i < this.Objects.Count; i++)
			{
				this.Objects[i].SetActive(i < data.Remaining);
			}
		}

		// Token: 0x0400079D RID: 1949
		[SerializeField]
		[Header("References")]
		private List<GameObject> Objects;
	}
}
