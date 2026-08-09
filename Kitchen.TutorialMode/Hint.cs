using System;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200002F RID: 47
	public static class Hint
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000056DE File Offset: 0x000038DE
		public static TutorialHint Above(Vector3 v, TutorialMessage m, Button button_prompt = Button.None, InputPromptAnimation animation = InputPromptAnimation.Attention)
		{
			return new TutorialHint(m, v, button_prompt, animation);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000056E9 File Offset: 0x000038E9
		public static TutorialHint Below(Vector3 v, TutorialMessage m, Button button_prompt = Button.None, InputPromptAnimation animation = InputPromptAnimation.Attention)
		{
			return new TutorialHint(m, v + new Vector3(0f, 0f, -3f), button_prompt, animation);
		}
	}
}
