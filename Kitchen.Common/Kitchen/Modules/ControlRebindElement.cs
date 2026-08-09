using System;
using Controllers;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005F0 RID: 1520
	public class ControlRebindElement : Element
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x00010978 File Offset: 0x0000EB78
		private GlobalLocalisation Localisation
		{
			get
			{
				return GameData.Main.GlobalLocalisation;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x0001296C File Offset: 0x00010B6C
		private ControllerIcons Icons
		{
			get
			{
				return GameData.Main.GlobalLocalisation.ControllerIcons;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x0004BC0E File Offset: 0x00049E0E
		private IInputSource InputSource
		{
			get
			{
				return InputSourceIdentifier.DefaultInputSource;
			}
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x0004BC18 File Offset: 0x00049E18
		public void Setup(int player, bool display_only, bool show_panel = false, ModuleList use_module_list = null)
		{
			if (use_module_list != null)
			{
				if (this.ModuleList != null)
				{
					this.ModuleList.Destroy();
				}
				this.ModuleList = use_module_list;
			}
			else if (this.ModuleList != null)
			{
				this.ModuleList.Clear();
			}
			else
			{
				this.ModuleList = new ModuleList();
			}
			this.PlayerID = player;
			this.IsDisplayOnly = display_only;
			this.AddRebindOption("REBIND_INTERACT1", Controls.Interact1);
			this.AddRebindOption("REBIND_INTERACT2", Controls.Interact2);
			this.AddRebindOption("REBIND_INTERACT3", Controls.Interact3);
			this.AddRebindOption("REBIND_INTERACT4", Controls.Interact4);
			this.AddRebindOption("REBIND_HOLD_POSITION", Controls.StopMoving);
			this.Panel.SetTarget(this.ModuleList);
			this.Panel.gameObject.SetActive(show_panel);
			this.RebindMessage = base.Add<TextElement>();
			this.RebindMessage.gameObject.SetActive(false);
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x0004BD04 File Offset: 0x00049F04
		public void AddRebindOption(string localisation_key, string control)
		{
			RemapElement remapElement = base.Add<RemapElement>();
			remapElement.SetStyle(ElementStyle.RebindPrompt);
			remapElement.SetSize(2f, 0.3f);
			remapElement.SetLabel(this.Localisation[localisation_key]);
			remapElement.SetButton(this.PlayerID, control);
			remapElement.OnActivate += delegate
			{
				this.StartRebind(control);
			};
			this.ModuleList.AddModule(remapElement);
			remapElement.LoseFocus();
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x0004BD90 File Offset: 0x00049F90
		private void StartRebind(string action)
		{
			foreach (ModuleInstance moduleInstance in this.ModuleList.Modules)
			{
				RemapElement remapElement = moduleInstance.Module as RemapElement;
				if (remapElement != null)
				{
					remapElement.gameObject.SetActive(false);
				}
			}
			this.RebindMessage.gameObject.SetActive(true);
			this.RebindMessage.SetLabel(this.Localisation["REBIND_NOW"]);
			if (this.Panel.isActiveAndEnabled)
			{
				this.Panel.SetTarget(this.RebindMessage);
			}
			this.TriggerRebind(action);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x0004BE4C File Offset: 0x0004A04C
		private void EndRebind()
		{
			foreach (ModuleInstance moduleInstance in this.ModuleList.Modules)
			{
				RemapElement remapElement = moduleInstance.Module as RemapElement;
				if (remapElement != null)
				{
					remapElement.gameObject.SetActive(true);
				}
			}
			this.RebindMessage.gameObject.SetActive(false);
			if (this.Panel.isActiveAndEnabled)
			{
				this.Panel.SetTarget(this.ModuleList);
			}
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x0004BEE8 File Offset: 0x0004A0E8
		private void TriggerRebind(string action)
		{
			this.InputSource.RequestRebinding(this.PlayerID, action, delegate(RebindResult result)
			{
				if (result == RebindResult.RejectedInUse)
				{
					this.RebindMessage.SetLabel(this.Localisation["REBIND_IN_USE"]);
					return;
				}
				if (result == RebindResult.Fail)
				{
					this.TriggerRebind(action);
					return;
				}
				if (result == RebindResult.Success)
				{
					ProfileStore.Main.Save();
				}
				this.EndRebind();
			});
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x0004BF2C File Offset: 0x0004A12C
		public override Bounds BoundingBox
		{
			get
			{
				return this.ModuleList.BoundingBox;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x0004BF39 File Offset: 0x0004A139
		public override bool IsSelectable
		{
			get
			{
				return !this.IsDisplayOnly;
			}
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x0004BF44 File Offset: 0x0004A144
		public override bool HandleInteraction(InputState state)
		{
			return this.ModuleList.HandleInteraction(state);
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x0004BF52 File Offset: 0x0004A152
		public override void Destroy()
		{
			this.ModuleList.Destroy();
		}

		// Token: 0x04000F98 RID: 3992
		[Header("References")]
		[SerializeField]
		private PanelElement Panel;

		// Token: 0x04000F99 RID: 3993
		[Header("State")]
		private LabelElement RebindMessage;

		// Token: 0x04000F9A RID: 3994
		private ModuleList ModuleList;

		// Token: 0x04000F9B RID: 3995
		private int PlayerID;

		// Token: 0x04000F9C RID: 3996
		private bool IsDisplayOnly;
	}
}
