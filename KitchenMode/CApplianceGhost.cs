using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200007D RID: 125
	public struct CApplianceGhost : IComponentData
	{
		// Token: 0x040000EC RID: 236
		public int ID;

		// Token: 0x040000ED RID: 237
		public bool IsHappy;

		// Token: 0x040000EE RID: 238
		public bool IsSale;

		// Token: 0x040000EF RID: 239
		public Entity FromPlayer;
	}
}
