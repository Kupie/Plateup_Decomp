using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000577 RID: 1399
	public struct CPlantInfo : IComponentData
	{
		// Token: 0x04000F3C RID: 3900
		public PlantStrength Strength;

		// Token: 0x04000F3D RID: 3901
		public CModifiers Modifiers;
	}
}
