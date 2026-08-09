using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000097 RID: 151
	public struct CMessDetails : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000111 RID: 273
		public bool IsTopLevel;

		// Token: 0x04000112 RID: 274
		public bool CausesEatingDelay;
	}
}
