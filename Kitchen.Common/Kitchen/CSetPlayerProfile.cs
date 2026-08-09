using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003F4 RID: 1012
	public struct CSetPlayerProfile : IComponentData
	{
		// Token: 0x04000A45 RID: 2629
		public int PlayerID;

		// Token: 0x04000A46 RID: 2630
		public Color Colour;

		// Token: 0x04000A47 RID: 2631
		public DataObjectList Cosmetics;
	}
}
