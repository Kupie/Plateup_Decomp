using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200003E RID: 62
	public struct CRequiresGenericInputIndicator : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000045 RID: 69
		public InputIndicatorMessage Message;
	}
}
