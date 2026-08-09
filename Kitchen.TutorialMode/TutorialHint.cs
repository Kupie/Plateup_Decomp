using System;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000030 RID: 48
	public struct TutorialHint
	{
		// Token: 0x06000092 RID: 146 RVA: 0x0000570D File Offset: 0x0000390D
		public TutorialHint(TutorialMessage m, Vector3 v, Button button_prompt, InputPromptAnimation animation = InputPromptAnimation.Attention)
		{
			this.Message = m;
			this.Location = v;
			this.ButtonPrompt = button_prompt;
			this.Animation = animation;
		}

		// Token: 0x04000051 RID: 81
		public TutorialMessage Message;

		// Token: 0x04000052 RID: 82
		public Vector3 Location;

		// Token: 0x04000053 RID: 83
		public Button ButtonPrompt;

		// Token: 0x04000054 RID: 84
		public InputPromptAnimation Animation;
	}
}
