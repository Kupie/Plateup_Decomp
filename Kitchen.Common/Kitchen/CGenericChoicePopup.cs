using System;
using KitchenData;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000134 RID: 308
	[MessagePackObject(false)]
	[Serializable]
	public struct CGenericChoicePopup : IComponentData
	{
		// Token: 0x0400032A RID: 810
		[Key(0)]
		public GenericChoiceType Type;

		// Token: 0x0400032B RID: 811
		[Key(1)]
		public GenericChoiceDecision Decision;

		// Token: 0x0400032C RID: 812
		[Key(2)]
		public PopupType TextSet;
	}
}
