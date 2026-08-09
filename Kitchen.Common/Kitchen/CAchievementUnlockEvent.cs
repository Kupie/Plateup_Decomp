using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000F RID: 15
	public struct CAchievementUnlockEvent : IComponentData
	{
		// Token: 0x04000015 RID: 21
		public FixedString32 Name;
	}
}
