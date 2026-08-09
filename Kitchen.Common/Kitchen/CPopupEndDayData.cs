using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000137 RID: 311
	[MessagePackObject(false)]
	[Serializable]
	public struct CPopupEndDayData : IManagedPopupData, IComponentData
	{
		// Token: 0x0400032E RID: 814
		[Key(0)]
		public int Base;

		// Token: 0x0400032F RID: 815
		[Key(1)]
		public int PlayerBonus;
	}
}
