using System;
using Controllers;
using KitchenData;
using Platforms;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000110 RID: 272
	[Serializable]
	public class SwapOutDefaultButtonPrompt : MonoBehaviour
	{
		// Token: 0x060002EB RID: 747 RVA: 0x0000C8D6 File Offset: 0x0000AAD6
		private void Start()
		{
			this.UpdateIcon();
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000C8DE File Offset: 0x0000AADE
		private void Update()
		{
			if (this.RunEachFrame)
			{
				this.UpdateIcon();
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000C8F0 File Offset: 0x0000AAF0
		public void UpdateIcon()
		{
			if (InputSourceIdentifier.DefaultInputSource != null)
			{
				ControllerType currentController = InputSourceIdentifier.DefaultInputSource.GetCurrentController(this.TargetPlayerIndex);
				string bindingName = InputSourceIdentifier.DefaultInputSource.GetBindingName(this.TargetPlayerIndex, this.Button.ToString());
				string text = GameData.Main.GlobalLocalisation.ControllerIcons.GetTMPIcon(currentController, bindingName);
				if (text == "<sprite=\"Joy-Con-Filled\" name=\"?\">")
				{
					text = "<sprite=\"Joy-Con-Filled\" name=\"Shoulder-Left\"> / <sprite=\"Joy-Con-Filled\" name=\"Shoulder-Right\">";
				}
				this.textComponent.text = this.textComponent.text.Replace(this.textToReplace, text);
			}
		}

		// Token: 0x040002B0 RID: 688
		[SerializeField]
		private TMP_Text textComponent;

		// Token: 0x040002B1 RID: 689
		[SerializeField]
		private string textToReplace;

		// Token: 0x040002B2 RID: 690
		[SerializeField]
		public Button Button;

		// Token: 0x040002B3 RID: 691
		[SerializeField]
		private bool RunEachFrame;

		// Token: 0x040002B4 RID: 692
		[SerializeField]
		public int TargetPlayerIndex;
	}
}
