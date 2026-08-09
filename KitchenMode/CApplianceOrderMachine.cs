using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000062 RID: 98
	public struct CApplianceOrderMachine : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000B1 RID: 177
		public bool IsReorderMachine;
	}
}
