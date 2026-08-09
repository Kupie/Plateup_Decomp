using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200034E RID: 846
	public struct CCosmeticSelector : IApplianceProperty, IAttachableProperty, IComponentData, IPlayerSpecificUISource
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x0002C490 File Offset: 0x0002A690
		Vector3 IPlayerSpecificUISource.DrawLocation
		{
			get
			{
				return this.DrawLocation;
			}
		}

		// Token: 0x040008FC RID: 2300
		public bool AllowNoCosmetic;

		// Token: 0x040008FD RID: 2301
		public CosmeticType Type;

		// Token: 0x040008FE RID: 2302
		public Vector3 DrawLocation;
	}
}
