using System;
using KitchenData;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200043F RID: 1087
	[MessagePackObject(false)]
	public struct CPlant : IPackSaved, IComponentData
	{
		// Token: 0x04000B7B RID: 2939
		[Key(0)]
		public PlantStrength Strength;
	}
}
