using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000185 RID: 389
	[RequireComponent(typeof(TextMeshPro))]
	public class AutoGlobalLocal : MonoBehaviour
	{
		// Token: 0x06000510 RID: 1296 RVA: 0x0001514C File Offset: 0x0001334C
		private void Awake()
		{
			if (GameData.Main != null && GameData.Main.GlobalLocalisation != null)
			{
				base.GetComponent<TextMeshPro>().text = GameData.Main.Parse(GameData.Main.GlobalLocalisation[this.Text, this.Variables.Cast<object>().ToArray<object>()]);
			}
		}

		// Token: 0x04000459 RID: 1113
		private const string CONSOLE_JOIN_PROMPT = "PRESS_ANY_BUTTON";

		// Token: 0x0400045A RID: 1114
		private const string NORMAL_JOIN_PROMPT = "JOIN_PROMPT_PRESS";

		// Token: 0x0400045B RID: 1115
		public string Text;

		// Token: 0x0400045C RID: 1116
		public List<string> Variables = new List<string>();
	}
}
