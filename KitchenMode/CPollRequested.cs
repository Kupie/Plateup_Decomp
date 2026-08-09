using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000580 RID: 1408
	[Serializable]
	public struct CPollRequested : IComponentData
	{
		// Token: 0x04000F4A RID: 3914
		public int Index;

		// Token: 0x04000F4B RID: 3915
		public int Votes;

		// Token: 0x04000F4C RID: 3916
		public bool IsComplete;

		// Token: 0x04000F4D RID: 3917
		public bool IsForced;

		// Token: 0x04000F4E RID: 3918
		public float PollProgress;
	}
}
