using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006BB RID: 1723
	public struct STime : IComponentData
	{
		// Token: 0x0400133E RID: 4926
		public float TimeOfDay;

		// Token: 0x0400133F RID: 4927
		public float TimeOfDayUnbounded;

		// Token: 0x04001340 RID: 4928
		public float SecondsSinceDayBegan;

		// Token: 0x04001341 RID: 4929
		public float DayLength;

		// Token: 0x04001342 RID: 4930
		public bool ForcePause;
	}
}
