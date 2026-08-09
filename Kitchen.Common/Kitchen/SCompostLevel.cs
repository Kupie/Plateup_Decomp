using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200043E RID: 1086
	public struct SCompostLevel : IComponentData
	{
		// Token: 0x06000C34 RID: 3124 RVA: 0x000377F5 File Offset: 0x000359F5
		public void Increase(int amount)
		{
			this.Compost = Mathf.CeilToInt((float)Mathf.Clamp(this.Compost + amount, 0, GreenhouseHelpers.MaximumCompost));
		}

		// Token: 0x04000B7A RID: 2938
		public int Compost;
	}
}
