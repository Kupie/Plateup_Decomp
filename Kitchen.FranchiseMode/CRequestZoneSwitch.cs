using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000049 RID: 73
	public struct CRequestZoneSwitch : IComponentData
	{
		// Token: 0x040000B4 RID: 180
		public FranchiseZone Zone;

		// Token: 0x040000B5 RID: 181
		public Vector3 Source;

		// Token: 0x040000B6 RID: 182
		public bool IgnorePlayersInside;
	}
}
