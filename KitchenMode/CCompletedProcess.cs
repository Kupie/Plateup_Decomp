using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000049 RID: 73
	public struct CCompletedProcess : IComponentData
	{
		// Token: 0x04000095 RID: 149
		public int Process;

		// Token: 0x04000096 RID: 150
		public int Item;

		// Token: 0x04000097 RID: 151
		public bool IsBad;
	}
}
