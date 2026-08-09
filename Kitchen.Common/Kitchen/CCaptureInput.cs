using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000131 RID: 305
	[Serializable]
	public struct CCaptureInput : IComponentData
	{
		// Token: 0x04000327 RID: 807
		public int UserID;

		// Token: 0x04000328 RID: 808
		public bool AllUsers;
	}
}
