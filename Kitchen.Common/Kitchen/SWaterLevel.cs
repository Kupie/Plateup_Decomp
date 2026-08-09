using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200043D RID: 1085
	public struct SWaterLevel : IComponentData
	{
		// Token: 0x06000C33 RID: 3123 RVA: 0x000377D4 File Offset: 0x000359D4
		public void Increase(int amount)
		{
			this.Water = Mathf.CeilToInt((float)Mathf.Clamp(this.Water + amount, 0, GreenhouseHelpers.MaximumWater));
		}

		// Token: 0x04000B79 RID: 2937
		public int Water;
	}
}
