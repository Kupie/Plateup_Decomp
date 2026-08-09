using System;
using Controllers;
using KitchenData;
using Platforms;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000615 RID: 1557
	public class RemapElement : ButtonElement
	{
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x00010978 File Offset: 0x0000EB78
		private GlobalLocalisation Localisation
		{
			get
			{
				return GameData.Main.GlobalLocalisation;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x0001296C File Offset: 0x00010B6C
		private ControllerIcons Icons
		{
			get
			{
				return GameData.Main.GlobalLocalisation.ControllerIcons;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x0004BC0E File Offset: 0x00049E0E
		private IInputSource InputSource
		{
			get
			{
				return InputSourceIdentifier.DefaultInputSource;
			}
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x0004E8E8 File Offset: 0x0004CAE8
		public override void Initialise()
		{
			base.Initialise();
			InputSourceIdentifier.DefaultInputSource.OnBindingChange += this.HandleBindingChange;
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x0004E906 File Offset: 0x0004CB06
		public override void Destroy()
		{
			base.Destroy();
			InputSourceIdentifier.DefaultInputSource.OnBindingChange -= this.HandleBindingChange;
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0004E924 File Offset: 0x0004CB24
		public RemapElement SetButton(int player, string action)
		{
			this.PlayerID = player;
			this.Action = action;
			this.UpdateBinding();
			return this;
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0004E93B File Offset: 0x0004CB3B
		private void HandleBindingChange(int i, string s)
		{
			if (i == this.PlayerID && (s == this.Action || s == ""))
			{
				this.UpdateBinding();
			}
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0004E968 File Offset: 0x0004CB68
		private void UpdateBinding()
		{
			if (this.PlayerID == 0 || this.Action == null)
			{
				return;
			}
			ControllerType currentController = this.InputSource.GetCurrentController(this.PlayerID);
			string bindingName = this.InputSource.GetBindingName(this.PlayerID, this.Action);
			string tmpicon = this.Icons.GetTMPIcon(currentController, bindingName);
			this.InputPrompt.text = tmpicon;
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0004E9CA File Offset: 0x0004CBCA
		public override ButtonElement SetSize(float width, float height)
		{
			this.BackingBorder.Width = width;
			this.BackingBorder.Height = height;
			this.MouseBackingBorder.Width = width;
			this.MouseBackingBorder.Height = height;
			return this;
		}

		// Token: 0x04001039 RID: 4153
		[Header("Configuration")]
		[SerializeField]
		private TextMeshPro InputPrompt;

		// Token: 0x0400103A RID: 4154
		private int PlayerID;

		// Token: 0x0400103B RID: 4155
		private string Action;
	}
}
