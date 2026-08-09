using System;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000035 RID: 53
	public struct CTutorialBubble : IComponentData
	{
		// Token: 0x04000084 RID: 132
		public TutorialMessage Text;

		// Token: 0x04000085 RID: 133
		public Button ButtonPrompt;

		// Token: 0x04000086 RID: 134
		public InputPromptAnimation Animation;
	}
}
