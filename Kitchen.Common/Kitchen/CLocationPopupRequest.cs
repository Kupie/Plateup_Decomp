using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000041 RID: 65
	[MessagePackObject(false)]
	public struct CLocationPopupRequest : IManagedPopupData, IComponentData
	{
		// Token: 0x04000047 RID: 71
		[Key(0)]
		public CLocationChoice Location;
	}
}
