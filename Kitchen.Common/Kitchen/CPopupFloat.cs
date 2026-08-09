using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000136 RID: 310
	[MessagePackObject(false)]
	[Serializable]
	public struct CPopupFloat : IManagedPopupData, IComponentData
	{
		// Token: 0x0400032D RID: 813
		[Key(0)]
		public int Value;
	}
}
