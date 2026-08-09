using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000076 RID: 118
	public struct CConveyPushRotatable : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000DB RID: 219
		public Orientation Target;
	}
}
