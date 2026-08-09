using System;
using KitchenData;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003A8 RID: 936
	[MessagePackObject(false)]
	public struct CModifiers : IPackSaved, IComponentData
	{
		// Token: 0x0400097B RID: 2427
		[Key(0)]
		public DataObjectList Modifiers;
	}
}
