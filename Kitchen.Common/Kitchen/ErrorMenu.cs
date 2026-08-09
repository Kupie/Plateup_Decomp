using System;
using Kitchen.Modules;
using UnityEngine;
using WebSocketSharp;

namespace Kitchen
{
	// Token: 0x02000177 RID: 375
	public class ErrorMenu<MenuAction> : Menu<MenuAction>
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x00012B59 File Offset: 0x00010D59
		public ErrorMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00013894 File Offset: 0x00011A94
		public override void Setup(int player_id)
		{
			if (this.MessageToDisplay.IsNullOrEmpty())
			{
				base.RequestMainMenu();
				return;
			}
			this.ModuleList.Clear();
			this.AddInfo(this.MessageToDisplay);
			this.AddButton(base.Localisation["MENU_BACK_SETTINGS"], delegate(int i)
			{
				base.RequestMainMenu();
			}, 0, 1f, 0.2f);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000138FB File Offset: 0x00011AFB
		public void SetError(string message)
		{
			this.MessageToDisplay = message;
		}

		// Token: 0x04000408 RID: 1032
		public string MessageToDisplay;
	}
}
