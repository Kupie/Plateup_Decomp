using System;
using System.Collections.Generic;
using Controllers;
using KitchenData;
using Platforms;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200060B RID: 1547
	public class InputPromptElement : Element
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x0004D3FC File Offset: 0x0004B5FC
		public override Bounds BoundingBox
		{
			get
			{
				return default(Bounds);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x00010978 File Offset: 0x0000EB78
		private GlobalLocalisation Localisation
		{
			get
			{
				return GameData.Main.GlobalLocalisation;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x0001296C File Offset: 0x00010B6C
		private ControllerIcons Icons
		{
			get
			{
				return GameData.Main.GlobalLocalisation.ControllerIcons;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x0004BC0E File Offset: 0x00049E0E
		private IInputSource InputSource
		{
			get
			{
				return InputSourceIdentifier.DefaultInputSource;
			}
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0004D412 File Offset: 0x0004B612
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00040C5A File Offset: 0x0003EE5A
		public void Show()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0004D420 File Offset: 0x0004B620
		public void SetShown(bool show)
		{
			if (show)
			{
				this.Show();
				return;
			}
			this.Hide();
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0004D434 File Offset: 0x0004B634
		public void Attach(Element element, bool left_attach = true, float pad = 0.25f)
		{
			Bounds boundingBox = element.BoundingBox;
			base.transform.localPosition = (left_attach ? new Vector3(boundingBox.min.x, boundingBox.min.y, 0f) : new Vector3(boundingBox.max.x, boundingBox.min.y, 0f));
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0004D49C File Offset: 0x0004B69C
		public void Animate(InputPromptAnimation animation_id)
		{
			if (this.Animator.gameObject.activeInHierarchy)
			{
				this.Animator.SetInteger(InputPromptElement.Animation, (int)animation_id);
				this.Animator.Play(0);
			}
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x0004D4CD File Offset: 0x0004B6CD
		public void SetButtonForUser(string action, int player_id)
		{
			this.Clear();
			this.AddButton(player_id, action);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0004D4E0 File Offset: 0x0004B6E0
		public void SetButtonForAll(string action)
		{
			this.Clear();
			foreach (PlayerInfo playerInfo in Players.Main.All())
			{
				if (playerInfo.IsLocalUser)
				{
					this.AddButton(playerInfo.ID, action);
				}
			}
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0004D54C File Offset: 0x0004B74C
		private void AddButton(int player, string action)
		{
			ControllerType currentController = this.InputSource.GetCurrentController(player);
			string bindingName = this.InputSource.GetBindingName(player, action);
			string tmpicon = this.Icons.GetTMPIcon(currentController, bindingName);
			this.AddButton(tmpicon);
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0004D58C File Offset: 0x0004B78C
		private void AddButton(string button_text)
		{
			if (this.CurrentIcons.Contains(button_text))
			{
				return;
			}
			this.CurrentIcons.Add(button_text);
			if (this.Label.text != "")
			{
				this.Label.text = this.Label.text + "/" + button_text;
				return;
			}
			this.Label.text = button_text ?? "";
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0004D603 File Offset: 0x0004B803
		private void Clear()
		{
			this.CurrentIcons.Clear();
			this.Label.text = "";
		}

		// Token: 0x04000FFF RID: 4095
		public bool CentreAlign;

		// Token: 0x04001000 RID: 4096
		[SerializeField]
		private GameObject Container;

		// Token: 0x04001001 RID: 4097
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x04001002 RID: 4098
		[SerializeField]
		private HashSet<string> CurrentIcons = new HashSet<string>();

		// Token: 0x04001003 RID: 4099
		public Animator Animator;

		// Token: 0x04001004 RID: 4100
		private static readonly int Animation = Animator.StringToHash("Animation");
	}
}
